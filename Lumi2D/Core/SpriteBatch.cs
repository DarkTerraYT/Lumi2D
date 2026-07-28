using System.Drawing;
using Lumi2D.Core.Enums;
using Lumi2D.Core.Internal.Extensions;
using Lumi2D.Core.Internal.OpenGL.Buffers;
using Lumi2D.Core.Internal.OpenGL.VertexTypes;
using Lumi2D.Core.Math;
using Lumi2D.Core.Resources;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Sampler = Lumi2D.Core.Resources.Sampler;
using Shader = Lumi2D.Core.Resources.Shader;

namespace Lumi2D.Core;

/// <summary>
/// Batches sprites into fewer draw calls.
/// </summary>
public class SpriteBatch : IDisposable
{
    private class Batch<T> : IDisposable
        where T : unmanaged
    {
        public Batch(GraphicsDevice graphicsDevice, VertexLayoutElement[] layout)
        {
            _graphicsDevice = graphicsDevice;
            _vertexBuffer = new VertexBuffer<T>(graphicsDevice, [], true);
            _indexBuffer = new IndexBuffer(graphicsDevice, [], true);
            _vertexArray = new VertexArray<T>(graphicsDevice, layout, _vertexBuffer, _indexBuffer);
        }
        
        private GraphicsDevice _graphicsDevice;
        
        public List<T> Vertices = [];
        public List<uint> Indices = [];
        public uint CurrentIndex = 0;

        private VertexArray<T> _vertexArray;
        private VertexBuffer<T> _vertexBuffer;
        private IndexBuffer _indexBuffer;
        
        public void Draw()
        {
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
        }

        public void Clear()
        {
            Vertices.Clear();
            Indices.Clear();
            CurrentIndex = 0;
        }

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
        new VertexLayoutElement(false, VertexAttribPointerType.Float, 2),
        new VertexLayoutElement(false, VertexAttribPointerType.Float, 4),
    ];
    private static readonly VertexLayoutElement[] TextureVertexElements =
    [
        new VertexLayoutElement(false, VertexAttribPointerType.Float, 2),
        new VertexLayoutElement(false, VertexAttribPointerType.Float, 2),
        new VertexLayoutElement(false, VertexAttribPointerType.Float, 4),
    ];
    
    private const string VertexShaderTextured = @"
#version 330 core

layout(location = 0) in vec2 position;
layout(location = 1) in vec2 vUv;
layout(location = 2) in vec4 vColor;

uniform mat4 projection;
uniform mat4 view;

out vec2 uv;
out vec4 fColor;

void main()
{
    gl_Position = projection * view * vec4(position, 0, 1);
    uv = 1 - vUv;
    fColor = vColor;
}
";

    private const string FragmentShaderTextured = @"
#version 330 core

in vec2 uv;
in vec4 fColor;

uniform sampler2D uTexture;

out vec4 outColor;

void main()
{
    outColor = texture(uTexture, uv) * fColor;
}
";
    private const string VertexShader = @"
#version 330 core

layout(location = 0) in vec2 position;
layout(location = 1) in vec4 vColor;

uniform mat4 projection;
uniform mat4 view;

out vec4 fColor;

void main()
{
    gl_Position = projection * view * vec4(position, 0, 1);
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
    
    private Dictionary<uint, Batch<VertexPositionTexCoordColor>> _batches = [];
    private Queue<Batch<VertexPositionTexCoordColor>> _batchPool = [];
    
    private Dictionary<uint, Texture2D> _textures = [];
        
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
        _colorBatch = new Batch<VertexPositionColor>(_graphicsDevice, ColorVertexElements);
    }

    private Batch<VertexPositionTexCoordColor> GetBatch(uint texId)
    {
        if (!_batches.TryGetValue(texId, out Batch<VertexPositionTexCoordColor>? batch))
        {
            if (_batchPool.Count > 0)
            {
                batch = _batchPool.Dequeue();
                _batches.Add(texId, batch);
            }
            else
            {
                batch = new Batch<VertexPositionTexCoordColor>(_graphicsDevice, TextureVertexElements);
                _batches.Add(texId, batch);
            }
        }
        
        return batch;
    }

    private Batch<VertexPositionColor> _colorBatch;

    private void ClearBatches()
    {
        _colorBatch.Clear();
        foreach (var batch in _batches.Values)
        {
            batch.Clear();
            _batchPool.Enqueue(batch);
        }
    }

    private void PrepareShader(Vector2Int size, Shader shader)
    {
        shader.Use();
        shader.SetUniform("projection", Matrix4X4.CreateOrthographicOffCenter(0, size.X, size.Y, 0, -1.0f, 1.0f));
        shader.SetUniform("view", Camera?.GetMatrix() ?? Matrix4X4<float>.Identity);
    }

    private Sampler _sampler = Sampler.Default;
    
    /// <summary>
    /// Prepares the sprite batch to create new mesh data.
    /// </summary>
    /// <param name="sampler">The texture sampler to use. If null, uses the previously set sampler.</param>
    public void Start(Sampler? sampler = null)
    {
        if (_isStarted) return;   
        _isStarted = true;
        if (sampler != null)
        {
            _sampler = sampler.Value;
        }
        _textures.Clear();
        _batches.Clear();
    }

    private void CheckStateOrThrow()
    {
        if (!_isStarted) throw new InvalidOperationException("Cannot draw with SpriteBatch before calling Start!");
    }
    
    /// <summary>
    /// Draws a rectangle with the position, size, and color provided.
    /// </summary>
    /// <param name="position">The top-left position</param>
    /// <param name="size">The size of the rectangle</param>
    /// <param name="color">The color of the rectangle</param>
    public void DrawRect(Vector2Int position, Vector2Int size, Color color)
    {
        CheckStateOrThrow();
        
        Vector4D<float> colorVector = color.ToVector4();
        
        _colorBatch.Vertices.AddRange(
            new VertexPositionColor(new Vector2D<float>(position.X, position.Y), colorVector),
            new VertexPositionColor(new Vector2D<float>(position.X, position.Y + size.Y), colorVector),
            new  VertexPositionColor(new Vector2D<float>(position.X + size.X, position.Y + size.Y), colorVector),
            new  VertexPositionColor(new Vector2D<float>(position.X + size.X, position.Y), colorVector)
            );

        uint i1 =  _colorBatch.CurrentIndex++; // 0
        uint i2 = _colorBatch.CurrentIndex++; // 1
        uint i3 = _colorBatch.CurrentIndex++; // 2
        uint i4 = _colorBatch.CurrentIndex++; // 3
        
        _colorBatch.Indices.AddRange(
            i1, i2, i3,
            i3, i4, i1);
    }
    /// <summary>
    /// Draws a rectangle using the provided rect and color.
    /// </summary>
    /// <param name="rect">The rect to draw</param>
    /// <param name="color">The color of the rectangle</param>
    public void DrawRect(Rect rect, Color color)
    {
        DrawRect(rect.Position, rect.Size, color);
    }

    /// <summary>
    /// Draws a triangle with 3 points to the screen.
    /// </summary>
    /// <param name="vertex1">Position of the first vertex</param>
    /// <param name="vertex2">Position of the second vertex</param>
    /// <param name="vertex3">Position of the third vertex</param>
    /// <param name="color">The triangle color</param>
    public void DrawTriangle(Vector2Int vertex1, Vector2Int vertex2, Vector2Int vertex3, Color color)
    {
        CheckStateOrThrow();
        _colorBatch.Vertices.AddRange(
            new VertexPositionColor(vertex1.Silk.As<float>(), color.ToVector4()),
            new VertexPositionColor(vertex2.Silk.As<float>(), color.ToVector4()),
            new VertexPositionColor(vertex3.Silk.As<float>(), color.ToVector4())
            );
        _colorBatch.Indices.AddRange(
            _colorBatch.CurrentIndex++,
            _colorBatch.CurrentIndex++,
            _colorBatch.CurrentIndex++
            );
    }

    /// <summary>
    /// Draws a circle to the screen
    /// </summary>
    /// <param name="center">Center position of the circle</param>
    /// <param name="radius">radius in pixels of the circle</param>
    /// <param name="color">The color of the circle</param>
    public void DrawCircle(Vector2 center, float radius, Color color)
    {
        // TODO: Figure out how to use the more efficient technique of rendering circles by discarding fragments while still in the same draw call
        DrawPolygon(center, radius, 256, color);
    }
    
    /// <summary>
    /// Draws a polygon to the screen
    /// </summary>
    /// <param name="center">The center of the polygon</param>
    /// <param name="radius">The radius of the polygon</param>
    /// <param name="sides">The number of sides the polygon has</param>
    /// <param name="color">The polygon color</param>
    public void DrawPolygon(Vector2 center, float radius, int sides, Color color)
    {
        DrawPolygon(center, radius, sides, 0, color);
    }

    /// <summary>
    /// Draws a polygon to the screen
    /// </summary>
    /// <param name="center">The center of the polygon</param>
    /// <param name="radius">The radius of the polygon</param>
    /// <param name="sides">The number of sides the polygon has</param>
    /// <param name="rotation">The rotation of the polygon</param>
    /// <param name="color">The polygon color</param>
    // TODO: Make this better by using sides-2 triangles instead of sides triangles
    public void DrawPolygon(Vector2 center, float radius, int sides, float rotation, Color color)
    {
        if (sides < 3) throw new ArgumentOutOfRangeException(nameof(sides));
        CheckStateOrThrow();

        Vector4D<float> colorVector = color.ToVector4();
        _colorBatch.Vertices.Add(new VertexPositionColor(center.Silk.As<float>(), colorVector));
        
        float angle = float.DegreesToRadians(360.0f / sides);
        float rotationRads = float.DegreesToRadians(rotation);
        
        float currentAngle = 0.0f;
        for (int i = 0; i < sides; i++)
        {
            float x = MathF.Cos(currentAngle) * radius;
            float y = MathF.Sin(currentAngle) * radius;
            
            _colorBatch.Vertices.Add(new VertexPositionColor((new Vector2(x, y).Rotate(rotationRads) + center).Silk, colorVector));
            
            currentAngle += angle;
        }

        uint oldIndex = _colorBatch.CurrentIndex;
        
        for (int i = 0; i < sides; i++)
        {
            uint i1 = ++_colorBatch.CurrentIndex;
            uint i2 = i1 + 1;
            if (i2 > sides) i2 = 1;
            _colorBatch.Indices.AddRange([
                0, i1, i2
            ]);
        }
        
        _colorBatch.CurrentIndex = oldIndex + (uint)sides + 1;
    }

    /// <summary>
    /// Draws a texture to the screen at the provided position.
    /// </summary>
    /// <param name="position">Top-left position of the quad</param>
    /// <param name="texture">The texture on the quad</param>
    public void DrawTexture(Vector2Int position, Texture2D texture)
    {
        DrawTexture(position, texture, Color.White);
    }

    /// <summary>
    /// Draws a texture to the screen at the provided position and tint.
    /// </summary>
    /// <param name="position">Top-left position of the quad</param>
    /// <param name="texture">The texture on the quad</param>
    /// <param name="color">The tint of the texture</param>
    public void DrawTexture(Vector2Int position, Texture2D texture, Color color)
    {
        CheckStateOrThrow();
        
        Vector2Int size = texture.Size;
        Batch<VertexPositionTexCoordColor> batch = GetBatch(texture.TextureId);
        Vector4D<float> colorVector = color.ToVector4();
        
        batch.Vertices.AddRange(
            new VertexPositionTexCoordColor(new Vector2D<float>(position.X, position.Y), Vector2D<float>.UnitY, colorVector),
            new VertexPositionTexCoordColor(new Vector2D<float>(position.X, position.Y + size.Y), Vector2D<float>.Zero, colorVector),
            new  VertexPositionTexCoordColor(new Vector2D<float>(position.X + size.X, position.Y + size.Y), Vector2D<float>.UnitX, colorVector),
            new  VertexPositionTexCoordColor(new Vector2D<float>(position.X + size.X, position.Y), Vector2D<float>.One, colorVector)
        );

        uint i1 = batch.CurrentIndex++; // 0
        uint i2 = batch.CurrentIndex++; // 1
        uint i3 = batch.CurrentIndex++; // 2
        uint i4 = batch.CurrentIndex++; // 3
        
        batch.Indices.AddRange(
            i1, i2, i3,
            i3, i4, i1);
        
        _textures.TryAdd(texture.TextureId, texture);
    }

    /// <summary>
    /// Draws a texture to the screen in the provided quad with the provided tint.
    /// </summary>
    /// <param name="rect">The rect to draw in</param>
    /// <param name="texture">The texture to draw</param>
    /// <param name="color">The tint of the texture</param>
    public void DrawTexture(Rect rect, Texture2D texture, Color color)
    {
        DrawTexture(rect.Position, texture, rect.Size, color);
    }

    /// <summary>
    /// Draws a texture to the screen in the provided quad with the provided tint in the area of the texture specified
    /// </summary>
    /// <param name="rect">The rect to draw in</param>
    /// <param name="texture">The texture to draw</param>
    /// <param name="sample">The section of the texture to draw</param>
    /// <param name="color">The tint of the texture</param>
    public void DrawTexture(Rect rect, Texture2D texture, Rect sample, Color color)
    {
        DrawTexture(rect.Position, texture, rect.Size, sample, color);
    }

    /// <summary>
    /// Draws a texture to the screen in the provided quad with the provided tint in the area of the texture specified
    /// </summary>
    /// <param name="position">The top-left position to draw at</param>
    /// <param name="texture">The texture to draw</param>
    /// <param name="size">The size of the quad to draw on</param>
    /// <param name="color">The tint of the texture</param>
    public void DrawTexture(Vector2Int position, Texture2D texture, Vector2 size, Color color)
    {
        CheckStateOrThrow();
        
        Batch<VertexPositionTexCoordColor> batch = GetBatch(texture.TextureId);
        Vector4D<float> colorVector = color.ToVector4();
        
        batch.Vertices.AddRange(
            new VertexPositionTexCoordColor(new Vector2D<float>(position.X, position.Y), Vector2D<float>.UnitY, colorVector),
            new VertexPositionTexCoordColor(new Vector2D<float>(position.X, position.Y + size.Y), Vector2D<float>.Zero, colorVector),
            new  VertexPositionTexCoordColor(new Vector2D<float>(position.X + size.X, position.Y + size.Y), Vector2D<float>.UnitX, colorVector),
            new  VertexPositionTexCoordColor(new Vector2D<float>(position.X + size.X, position.Y), Vector2D<float>.One, colorVector)
        );

        uint i1 = batch.CurrentIndex++; // 0
        uint i2 = batch.CurrentIndex++; // 1
        uint i3 = batch.CurrentIndex++; // 2
        uint i4 = batch.CurrentIndex++; // 3
        
        batch.Indices.AddRange(
            i1, i2, i3,
            i3, i4, i1);
        
        _textures.TryAdd(texture.TextureId, texture);
    }
    
    /// <summary>
    /// Draws a texture to the screen in the provided quad with the provided tint in the area of the texture specified
    /// </summary>
    /// <param name="position">The top-left position to draw at</param>
    /// <param name="texture">The texture to draw</param>
    /// <param name="size">The size of the quad to draw on</param>
    /// <param name="sample">The section of the texture to draw</param>
    /// <param name="color">The tint of the texture</param>
    public void DrawTexture(Vector2Int position, Texture2D texture, Vector2 size, Rect sample, Color color)
    {
        CheckStateOrThrow();
        
        Batch<VertexPositionTexCoordColor> batch = GetBatch(texture.TextureId);
        Vector4D<float> colorVector = color.ToVector4();

        Vector2 uvMin = new Vector2(sample.Left / texture.Width, sample.Top / texture.Height);
        Vector2 uvMax = new Vector2(sample.Right / texture.Width, sample.Bottom / texture.Height);
        
        batch.Vertices.AddRange(
            new VertexPositionTexCoordColor(new Vector2D<float>(position.X, position.Y), new Vector2D<float>(uvMin.X, uvMax.Y), colorVector),
            new VertexPositionTexCoordColor(new Vector2D<float>(position.X, position.Y + size.Y),uvMin.Silk, colorVector),
            new  VertexPositionTexCoordColor(new Vector2D<float>(position.X + size.X, position.Y + size.Y), new Vector2D<float>(uvMax.X, uvMin.Y), colorVector),
            new  VertexPositionTexCoordColor(new Vector2D<float>(position.X + size.X, position.Y), uvMax.Silk, colorVector)
        );

        uint i1 = batch.CurrentIndex++; // 0
        uint i2 = batch.CurrentIndex++; // 1
        uint i3 = batch.CurrentIndex++; // 2
        uint i4 = batch.CurrentIndex++; // 3
        
        batch.Indices.AddRange(
            i1, i2, i3,
            i3, i4, i1);
        
        _textures.TryAdd(texture.TextureId, texture);
    }
    
    /// <summary>
    /// Stops the sprite batcher and updates mesh data.
    /// </summary>
    /// <param name="draw">Whether to draw to the screen immediately or not.</param>
    public void End(bool draw = false)
    {
        if (!_isStarted)
        {
            if (draw)
                Draw();
            return;
        }
        _isStarted = false;

        _colorBatch.UpdateBuffers();
        
        foreach (var batch in _batches.Values)
        {
            batch.UpdateBuffers();
        }
        
        if (draw)
            Draw();
        
        ClearBatches();
    }

    /// <summary>
    /// Draw the sprite batch to the screen. If <see cref="End"/> has not been called this will use the previous mesh data, or nothing at all if <see cref="End"/> as never been called.
    /// </summary>
    public void Draw()
    {
        PrepareShader(_graphicsDevice.FramebufferSize, _shader);
        _colorBatch.Draw();
        PrepareShader(_graphicsDevice.FramebufferSize, _textureShader);
        _textureShader.SetUniform("uTexture", 0);
        _sampler.Apply(_graphicsDevice);
        foreach ((uint texId, Batch<VertexPositionTexCoordColor> batch) in _batches)
        {
            if (_textures.TryGetValue(texId, out var texture))
            {
                texture.Bind();
                batch.Draw();
            }
        }
    }

    /// <summary>
    /// Dispose of the SpriteBatch. Unnecessary to call this unless you're disposing this while your game is running
    /// </summary>
    public void Dispose()
    {
        _colorBatch.Dispose();
        ClearBatches();
        while (_batchPool.Count > 0)
        {
            _batchPool.Dequeue().Dispose();
        }
        _batches.Clear();
    }
}