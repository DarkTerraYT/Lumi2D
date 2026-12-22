using System.Drawing;
using Lumi2D.Core.Enums;
using Lumi2D.Core.Extensions;
using Lumi2D.Core.OpenGL.Buffers;
using Lumi2D.Core.OpenGL.VertexTypes;
using Lumi2D.Core.Math;
using Lumi2D.Core.Resources;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Shader = Lumi2D.Core.Resources.Shader;

namespace Lumi2D.Core;

/// <summary>
/// Batches sprites into fewer draw calls.
/// </summary>
public class SpriteBatch : IDisposable
{
    private interface IBatch : IDisposable
    {
        void Draw();
        void UpdateBuffers();
        void Clear();
        
        float Depth { get; set; }
        Texture2D? Texture { get; set; }
        Shader? Shader { get; set; }
        bool IsTextured { get; }
    }
    
    private class Batch<T> : IBatch
        where T : unmanaged
    {
        public Batch(GraphicsDevice graphicsDevice, VertexLayoutElement[] layout, Texture2D? texture = null, Shader? shader = null)
        {
            _graphicsDevice = graphicsDevice;
            _vertexBuffer = new VertexBuffer<T>(graphicsDevice, [], true);
            _indexBuffer = new IndexBuffer(graphicsDevice, [], true);
            _vertexArray = new VertexArray<T>(graphicsDevice, layout, _vertexBuffer, _indexBuffer);
            Texture = texture;
            Shader = shader;
            IsTextured = texture != null;
        }
        
        private GraphicsDevice _graphicsDevice;
        
        public List<T> Vertices = [];
        public List<uint> Indices = [];
        public uint CurrentIndex = 0;

        private VertexArray<T> _vertexArray;
        private VertexBuffer<T> _vertexBuffer;
        private IndexBuffer _indexBuffer;

        private bool _empty = true;

        public void Draw()
        {
            if (_empty) return;
            _vertexArray.Bind();
            _indexBuffer.Bind();
            unsafe
            {
                _graphicsDevice.OpenGL.DrawElements(GLEnum.Triangles, _indexBuffer.VertexCount, DrawElementsType.UnsignedInt, (void*)0);
            }
        }
        
        public void UpdateBuffers()
        {
            _vertexBuffer.SetData(Vertices.ToArray());
            _indexBuffer.SetData(Indices.ToArray());
            _empty = CurrentIndex == 0;
        }

        public void Clear()
        {
            Vertices.Clear();
            Indices.Clear();
            CurrentIndex = 0;
        }

        public float Depth { get; set; }
        public Texture2D? Texture { get; set; }
        public Shader? Shader { get; set; }
        public bool IsTextured { get; }

        public void Dispose()
        {
            _vertexArray.Dispose();
            _indexBuffer.Dispose();
            _vertexBuffer.Dispose();
            GC.SuppressFinalize(this);
        }
    }
    
    private static readonly VertexLayoutElement[] ColorVertexElements =
    [
        new VertexLayoutElement(false, VertexAttribPointerType.Float, 3),
        new VertexLayoutElement(false, VertexAttribPointerType.Float, 4),
    ];
    private static readonly VertexLayoutElement[] TextureVertexElements =
    [
        new VertexLayoutElement(false, VertexAttribPointerType.Float, 3),
        new VertexLayoutElement(false, VertexAttribPointerType.Float, 2),
        new VertexLayoutElement(false, VertexAttribPointerType.Float, 4),
    ];
    
    private const string VertexShaderTextured = @"
#version 330 core

layout(location = 0) in vec3 position;
layout(location = 1) in vec2 vUv;
layout(location = 2) in vec4 vColor;

uniform mat4 projection;
uniform mat4 view;

out vec2 uv;
out vec4 fColor;

void main()
{
    gl_Position = projection * view * vec4(position, 1);
    uv = vUv;
    fColor = vColor;
}
";

    private const string FragmentShaderTextured = @"
#version 330 core

in vec2 uv;
in vec4 fColor;

uniform sampler2D texture0;

out vec4 outColor;

void main()
{
    outColor = texture(texture0, uv) * fColor;
}
";
    private const string VertexShader = @"
#version 330 core

layout(location = 0) in vec3 position;
layout(location = 1) in vec4 vColor;

uniform mat4 projection;
uniform mat4 view;

out vec4 fColor;

void main()
{
    gl_Position = projection * view * vec4(position, 1);
    fColor = vColor;
}
";

    private const string FragmentShader = @"
#version 330 core

in vec4 fColor;

out vec4 color;

void main()
{
    color = fColor;
}
";
    private GraphicsDevice _graphicsDevice;
    private Shader _shader;
    private Shader _textureShader;

    private bool _isStarted;
    
    private Queue<IBatch> _batchPool = [];
    private Queue<IBatch> _texturedBatchPool = [];
    private List<IBatch> _batches = [];
        
    /// <summary>
    /// The camera used when drawing. Can be null
    /// </summary>
    public Camera2D? Camera { get; set; }
    
    /// <summary>
    /// Creates a new SpriteBatch.
    /// </summary>
    /// <param name="graphicsDevice">The graphics device associated with the window.</param>
    public SpriteBatch(GraphicsDevice graphicsDevice)
    {
        _graphicsDevice = graphicsDevice;
        _shader = new Shader(graphicsDevice, VertexShader, FragmentShader);
        _textureShader = new Shader(graphicsDevice, VertexShaderTextured, FragmentShaderTextured);
    }

    private IBatch? _currentBatch = null;
    
    private void ClearBatches()
    {
        if (_currentBatch != null)
        {
            _batches.Add(_currentBatch);
            _currentBatch = null;
        }
        foreach (var batch in _batches.OrderBy(b => b.Depth))
        {
            if (!batch.IsTextured)
            {
                _batchPool.Enqueue(batch);
            }
            else
            {
                _texturedBatchPool.Enqueue(batch);
            }
            batch.Clear();
        }
    }

    private void PrepareShader(Vector2 size, Shader shader)
    {
        shader.Use();
        shader.SetUniform("projection", Camera?.GetProjectionMatrix(size.Y, size.X / size.Y) ?? Matrix4X4.CreateOrthographicOffCenter(0, size.X, size.Y, 0, -1.0f, 1.0f));
        shader.SetUniform("view", Camera?.GetViewMatrix() ?? Matrix4X4<float>.Identity);
    }
    
    /// <summary>
    /// Prepares the sprite batch to create new mesh data.
    /// </summary>
    /// <param name="clearDepth">Whether to clear depth buffer and reset depth to 0.</param>
    public void Start(bool clearDepth = true)
    {
        if (_isStarted) return;   
        _isStarted = true;
        _batches.Clear();
        if (clearDepth)
        {
            SetDepth(0);
            _graphicsDevice.OpenGL.Clear(ClearBufferMask.DepthBufferBit);
        }
    }

    private void CheckStateOrThrow()
    {
        if (!_isStarted) throw new InvalidOperationException("Cannot draw with SpriteBatch before calling Start!");
    }

    /// <summary>
    /// The current depth of the sprite. The minimum depth of a sprite is 0 and the maximum is defined by the currently set <see cref="Camera"/> or 1.0 if null.
    /// </summary>
    public float Depth { get; private set; } = 0;

    /// <summary>
    /// The increase of depth after drawing a sprite.
    /// </summary>
    public float DepthPerSprite = 0.0001f;

    /// <summary>
    /// Sets the depth to the provided value. If the new value is less than <see cref="Depth"/> then a new draw call will be used.
    /// </summary>
    /// <param name="depth">the new depth</param>
    public void SetDepth(float depth)
    {
        if (depth < Depth && _currentBatch != null)
        {
            _currentBatch.Depth = Depth;
            _batches.Add(_currentBatch);
            _currentBatch = null;
        }
        Depth = depth;
    }
    
    private void GetBatch(Texture2D? texture, Shader? shader)
    {
        if (_currentBatch != null)
        {
            if (_currentBatch.Texture == texture && _currentBatch.Shader == shader) return;
            _currentBatch.Depth = Depth;
            _batches.Add(_currentBatch);
            _currentBatch = null;
        }

        if (texture != null)
        {
            if (_texturedBatchPool.TryDequeue(out IBatch? batch))
            {
                _currentBatch = batch;
                _currentBatch.Texture = texture;
                _currentBatch.Shader = shader;
            }
            else
            {
                _currentBatch = new Batch<VertexPositionTexCoordColor>(_graphicsDevice, TextureVertexElements, texture, shader);
            }
        }
        else
        {
            if (_batchPool.TryDequeue(out IBatch? batch))
            {
                _currentBatch = batch;
                _currentBatch.Shader = shader;
            }
            else
            {
                _currentBatch = new Batch<VertexPositionColor>(_graphicsDevice, ColorVertexElements, texture, shader);
            }
        }
    }
    
    /// <summary>
    /// Draws a rectangle with the position, size, and color provided.
    /// </summary>
    /// <param name="position">The top-left position</param>
    /// <param name="size">The size of the rectangle</param>
    /// <param name="color">The color of the rectangle</param>
    /// <param name="shader">The custom shader to use for this texture.</param>
    public void DrawRect(Vector2 position, Vector2 size, Color color, Shader? shader = null)
    {
        CheckStateOrThrow();
        GetBatch(null, shader);        

        Batch<VertexPositionColor>? batch = _currentBatch as Batch<VertexPositionColor>;
        if (batch == null)
        {
            throw new Exception("Failed to cast batch!");
        }
        
        Vector4D<float> colorVector = color.ToVector4();
        
        batch.Vertices.AddRange(
            new VertexPositionColor(new Vector3D<float>(position.X, position.Y, Depth), colorVector),
            new VertexPositionColor(new Vector3D<float>(position.X,          position.Y + size.Y, Depth), colorVector),
            new VertexPositionColor(new Vector3D<float>(position.X + size.X, position.Y + size.Y, Depth), colorVector),
            new VertexPositionColor(new Vector3D<float>(position.X + size.X, position.Y, Depth), colorVector)
            );

        uint i1 =  batch.CurrentIndex++; // 0
        uint i2 = batch.CurrentIndex++; // 1
        uint i3 = batch.CurrentIndex++; // 2
        uint i4 = batch.CurrentIndex++; // 3
        
        batch.Indices.AddRange(
            i1, i2, i3,
            i3, i4, i1);
        
        Depth += DepthPerSprite;
    }
    /// <summary>
    /// Draws a rectangle using the provided rect and color.
    /// </summary>
    /// <param name="rect">The rect to draw</param>
    /// <param name="color">The color of the rectangle</param>
    /// <param name="shader">The custom shader to use for this texture.</param>
    public void DrawRect(Rect rect, Color color, Shader? shader = null)
    {
        DrawRect(rect.Position, rect.Size, color, shader);
    }

    /// <summary>
    /// Draws a triangle with 3 points to the screen.
    /// </summary>
    /// <param name="vertex1">Position of the first vertex</param>
    /// <param name="vertex2">Position of the second vertex</param>
    /// <param name="vertex3">Position of the third vertex</param>
    /// <param name="color">The triangle color</param>
    /// <param name="shader">The custom shader to use for this texture.</param>
    public void DrawTriangle(Vector2 vertex1, Vector2 vertex2, Vector2 vertex3, Color color, Shader? shader = null)
    {
        CheckStateOrThrow();
        GetBatch(null, shader);        
        
        Batch<VertexPositionColor>? batch = _currentBatch as Batch<VertexPositionColor>;
        if (batch == null)
        {
            throw new Exception("Failed to cast batch!");
        }
        batch.Vertices.AddRange(
            new VertexPositionColor(new Vector3D<float>(vertex1.Silk.As<float>(), Depth), color.ToVector4()),
            new VertexPositionColor(new Vector3D<float>(vertex2.Silk.As<float>(), Depth), color.ToVector4()),
            new VertexPositionColor(new Vector3D<float>(vertex3.Silk.As<float>(), Depth), color.ToVector4())
            );
        batch.Indices.AddRange(
            batch.CurrentIndex++,
            batch.CurrentIndex++,
            batch.CurrentIndex++
            );
        
        Depth += DepthPerSprite;
    }

    /// <summary>
    /// Draws a circle to the screen
    /// </summary>
    /// <param name="center">Center position of the circle</param>
    /// <param name="radius">radius in pixels of the circle</param>
    /// <param name="color">The color of the circle</param>
    /// <param name="shader">The custom shader to use for this texture.</param>
    public void DrawCircle(Vector2 center, float radius, Color color, Shader? shader = null)
    {
        // TODO: Figure out how to use the more efficient technique of rendering circles by discarding fragments while still in the same draw call
        DrawPolygon(center, radius, 256, color, shader);
    }
    
    /// <summary>
    /// Draws a polygon to the screen
    /// </summary>
    /// <param name="center">The center of the polygon</param>
    /// <param name="radius">The radius of the polygon</param>
    /// <param name="sides">The number of sides the polygon has</param>
    /// <param name="color">The polygon color</param>
    /// <param name="shader">The custom shader to use for this texture.</param>
    public void DrawPolygon(Vector2 center, float radius, int sides, Color color, Shader? shader = null)
    {
        DrawPolygon(center, radius, sides, 0, color, shader);
    }

    /// <summary>
    /// Draws a polygon to the screen
    /// </summary>
    /// <param name="center">The center of the polygon</param>
    /// <param name="radius">The radius of the polygon</param>
    /// <param name="sides">The number of sides the polygon has</param>
    /// <param name="rotation">The rotation of the polygon</param>
    /// <param name="color">The polygon color</param>
    /// <param name="shader">The custom shader to use for this texture.</param>
    // TODO: Make this better by using sides-2 triangles instead of sides triangles
    public void DrawPolygon(Vector2 center, float radius, int sides, float rotation, Color color, Shader? shader = null)
    {
        if (sides < 3) throw new ArgumentOutOfRangeException(nameof(sides));
        CheckStateOrThrow();
        GetBatch(null, shader);
        
        Batch<VertexPositionColor>? batch = _currentBatch as Batch<VertexPositionColor>;
        if (batch == null)
        {
            throw new Exception("Failed to cast batch!");
        }

        Vector4D<float> colorVector = color.ToVector4();
        batch.Vertices.Add(new VertexPositionColor(new Vector3D<float>(center.Silk.As<float>(), Depth), colorVector));
        
        float angle = float.DegreesToRadians(360.0f / sides);
        float rotationRads = float.DegreesToRadians(rotation);
        
        float currentAngle = 0.0f;
        for (int i = 0; i < sides; i++)
        {
            float x = MathF.Cos(currentAngle) * radius;
            float y = MathF.Sin(currentAngle) * radius;
            
            batch.Vertices.Add(new VertexPositionColor(new Vector3D<float>((new Vector2(x, y).Rotate(rotationRads) + center).Silk, Depth), colorVector));
            
            currentAngle += angle;
        }

        uint i0 = batch.CurrentIndex;
        
        for (uint i = 0; i < sides; i++)
        {
            uint i1 = i0 + i + 1;
            uint i2 = i1 + 1;
            if (i2 - i0 > sides) i2 = i0 + 1;
            batch.Indices.AddRange([
                i0, i1, i2
            ]);
        }
        
        batch.CurrentIndex = i0 + (uint)sides + 1;
        Depth += DepthPerSprite;
    }

    /// <summary>
    /// Draws a texture to the screen at the provided position.
    /// </summary>
    /// <param name="position">Top-left position of the quad</param>
    /// <param name="texture">The texture on the quad</param>
    /// <param name="shader">The custom shader to use for this texture.</param>
    public void DrawTexture(Vector2 position, Texture2D texture, Shader? shader = null)
    {
        DrawTexture(position, texture, Color.White, shader);
    }

    /// <summary>
    /// Draws a texture to the screen at the provided position and tint.
    /// </summary>
    /// <param name="position">Top-left position of the quad</param>
    /// <param name="texture">The texture on the quad</param>
    /// <param name="color">The tint of the texture</param>
    /// <param name="shader">The custom shader to use for this texture.</param>
    public void DrawTexture(Vector2 position, Texture2D texture, Color color, Shader? shader = null) =>
        DrawTexture(position, texture, texture.Size, color, shader);

    /// <summary>
    /// Draws a texture to the screen in the provided quad with the provided tint.
    /// </summary>
    /// <param name="rect">The rect to draw in</param>
    /// <param name="texture">The texture to draw</param>
    /// <param name="color">The tint of the texture</param>
    /// <param name="shader">The custom shader to use for this texture.</param>
    public void DrawTexture(Rect rect, Texture2D texture, Color color, Shader? shader = null)
    {
        DrawTexture(rect.Position, texture, rect.Size, color, shader);
    }

    /// <summary>
    /// Draws a texture to the screen in the provided quad with the provided tint in the area of the texture specified
    /// </summary>
    /// <param name="rect">The rect to draw in</param>
    /// <param name="texture">The texture to draw</param>
    /// <param name="sample">The section of the texture to draw</param>
    /// <param name="color">The tint of the texture</param>
    /// <param name="shader">The custom shader to use for this texture.</param>
    public void DrawTexture(Rect rect, Texture2D texture, Rect sample, Color color, Shader? shader = null)
    {
        DrawTexture(rect.Position, texture, rect.Size, sample, color, shader);
    }

    /// <summary>
    /// Draws a texture to the screen in the provided quad with the provided tint in the area of the texture specified
    /// </summary>
    /// <param name="position">The top-left position to draw at</param>
    /// <param name="texture">The texture to draw</param>
    /// <param name="size">The size of the quad to draw on</param>
    /// <param name="color">The tint of the texture</param>
    /// <param name="shader">The custom shader to use for this texture.</param>
    public void DrawTexture(Vector2 position, Texture2D texture, Vector2 size, Color color, Shader? shader = null) => DrawTexture(position, texture, size, new Rect(Vector2.Zero, texture.Size), color, shader);
    
    /// <summary>
    /// Draws a texture to the screen in the provided quad with the provided tint in the area of the texture specified
    /// </summary>
    /// <param name="position">The top-left position to draw at</param>
    /// <param name="texture">The texture to draw</param>
    /// <param name="size">The size of the quad to draw on</param>
    /// <param name="sample">The section of the texture to draw</param>
    /// <param name="color">The tint of the texture</param>
    /// <param name="shader">The custom shader to use for this texture.</param>
    public void DrawTexture(Vector2 position, Texture2D texture, Vector2 size, Rect sample, Color color, Shader? shader = null)
    {
        CheckStateOrThrow();

        GetBatch(texture, shader);
        
        Batch<VertexPositionTexCoordColor>? batch = _currentBatch as Batch<VertexPositionTexCoordColor>;
        if (batch == null)
        {
            throw new Exception("Failed to cast batch!");
        }
        
        Vector4D<float> colorVector = color.ToVector4();

        Vector2 uvMax = new Vector2(sample.Right / texture.Width, sample.Top / texture.Height);
        Vector2 uvMin = new Vector2(sample.Left / texture.Width, sample.Bottom / texture.Height);
        
        batch.Vertices.AddRange( 
            new VertexPositionTexCoordColor(new Vector3D<float>(new Vector2D<float>(position.X, position.Y), Depth), new Vector2D<float>(uvMin.X, uvMax.Y), colorVector),
            new VertexPositionTexCoordColor(new Vector3D<float>(new Vector2D<float>(position.X, position.Y + size.Y), Depth), uvMin.Silk, colorVector),
            new VertexPositionTexCoordColor(new Vector3D<float>(new Vector2D<float>(position.X + size.X, position.Y + size.Y), Depth), new Vector2D<float>(uvMax.X, uvMin.Y), colorVector),
            new VertexPositionTexCoordColor(new Vector3D<float>(new Vector2D<float>(position.X + size.X, position.Y), Depth), uvMax.Silk, colorVector)
        );

        uint i1 = batch.CurrentIndex++; // 0
        uint i2 = batch.CurrentIndex++; // 1
        uint i3 = batch.CurrentIndex++; // 2
        uint i4 = batch.CurrentIndex++; // 3
        
        batch.Indices.AddRange(
            i1, i2, i3,
            i3, i4, i1);
        
        Depth += DepthPerSprite;
    }
    
    /// <summary>
    /// Stops the sprite batcher and updates mesh data.
    /// </summary>
    /// <param name="draw">Whether to draw to the screen immediately or not. This will use the default shaders to draw.</param>
    public void End(bool draw = false)
    {
        if (!_isStarted)
        {
            if (draw)
                Draw();
            return;
        }
        _isStarted = false;

        if (_currentBatch != null)
        {
            _currentBatch.Depth = Depth;
            _batches.Add(_currentBatch);
            _currentBatch = null;
        }

        foreach (var batch in _batches)
        {
            batch.UpdateBuffers();
        }
        ClearBatches();
        
        if (draw)
            Draw();
    }

    /// <summary>
    /// Draw the sprite batch to the screen. If <see cref="End"/> has not been called this will use the previous mesh data, or nothing at all if <see cref="End"/> has never been called.
    /// </summary>
    /// <param name="defaultColorShader">The default shader to use with non-textured quads (no textures will be bound). If null then the default shader from the batch will be used.</param>
    /// <param name="defaultTextureShader">The default shader to use with textured quads (textures will be bound to texture0). If null then the default shader from the batch will be used</param>
    public void Draw(Shader? defaultColorShader = null, Shader? defaultTextureShader = null)
    {
        Shader defaultColor =  defaultColorShader ?? _shader;
        Shader defaultTexture =  defaultTextureShader ?? _textureShader;
        
        foreach (var batch in _batches.OrderBy(b => b.Depth))
        {
            if (!batch.IsTextured)
            {
                Shader shader = batch.Shader ?? defaultColor;
                PrepareShader(_graphicsDevice.FramebufferSize, shader);
                shader.Use();
            }
            else
            {
                Shader shader = batch.Shader ?? defaultTexture;
                PrepareShader(_graphicsDevice.FramebufferSize, shader);
                shader.SetUniform("texture0", 0);
                shader.Use();
                batch.Texture?.Bind();
            }
            batch.Draw();
        }
        _batches.Clear();
    }

    /// <summary>
    /// Dispose of the SpriteBatch. Unnecessary to call this unless you're disposing this while your game is running
    /// </summary>
    public void Dispose()
    {
        foreach (var batch in _batchPool)
        {
            batch.Dispose();
        }
        foreach (var batch in _texturedBatchPool)
        {
            batch.Dispose();
        }
    }
}