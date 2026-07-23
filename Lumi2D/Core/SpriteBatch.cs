using System.Drawing;
using Lumi2D.Core.Enums;
using Lumi2D.Core.Extensions;
using Lumi2D.Core.Internal.OpenGL.Buffers;
using Lumi2D.Core.Internal.OpenGL.VertexTypes;
using Lumi2D.Core.Resources;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Sampler = Lumi2D.Core.Resources.Sampler;
using Shader = Lumi2D.Core.Resources.Shader;

namespace Lumi2D.Core;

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

        public VertexArray<T> _vertexArray;
        public VertexBuffer<T> _vertexBuffer;
        public IndexBuffer _indexBuffer;
        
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

    private uint _currentIndex = 0;

    private Vector2D<float> _framebufferSize;
    
    private Dictionary<uint, Batch<VertexPositionTexCoordColor>> _batches = [];
    private Queue<Batch<VertexPositionTexCoordColor>> _batchPool = [];
    
    private Dictionary<uint, Texture2D> _textures = [];
    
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

    private void PrepareShader(Vector2D<int> size, Shader shader)
    {
        shader.Use();
        shader.SetUniform("projection", Matrix4X4.CreateOrthographicOffCenter(0, size.X, size.Y, 0, -1.0f, 1.0f));
        shader.SetUniform("view", Matrix4X4<float>.Identity);
    }

    private Sampler _sampler = Sampler.Default;
    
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
    
    public void DrawRect(Vector2D<int> position, Vector2D<int> size, Color color)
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

    public void DrawTexture(Vector2D<int> position, Texture2D texture)
    {
        DrawTexture(position, texture, Color.White);
    }
    public void DrawTexture(Vector2D<int> position, Texture2D texture, Color color)
    {
        CheckStateOrThrow();
        
        Vector2D<int> size = texture.Size;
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
                var active = _graphicsDevice.OpenGL.GetInteger(GetPName.ActiveTexture);
                var bound = _graphicsDevice.OpenGL.GetInteger(GetPName.TextureBinding2D);
                batch.Draw();
            }
        }
    }

    public void Dispose()
    {
        _colorBatch.Dispose();
        ClearBatches();
        while (_batchPool.Count > 0)
        {
            _batchPool.Dequeue().Dispose();
        }
    }
}