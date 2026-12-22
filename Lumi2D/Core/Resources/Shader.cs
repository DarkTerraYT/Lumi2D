using System.Numerics;
using Silk.NET.Maths;
using Silk.NET.OpenGL;

namespace Lumi2D.Core.Resources;

/// <summary>
/// Contains a vertex and fragment shader for use with drawing.<br/>
/// 
/// </summary>
public class Shader
{
    /// <summary>
    /// Creates a shader with the provided vertex and fragment shaders.
    /// </summary>
    /// <param name="graphicsDevice">The graphics device associated with your window.</param>
    /// <param name="vertexShader">The vertex shader source, not file path.</param>
    /// <param name="fragmentShader">The vertex shader source, not file path.</param>
    /// <exception cref="Exception">If linking or compilation fails.</exception>
    public Shader(GraphicsDevice graphicsDevice, string vertexShader, string fragmentShader)
    {
        _graphicsDevice = graphicsDevice;
        uint vertShader = _graphicsDevice.OpenGL.CreateShader(ShaderType.VertexShader);
        _graphicsDevice.OpenGL.ShaderSource(vertShader, vertexShader);
        _graphicsDevice.OpenGL.CompileShader(vertShader);
        
        _graphicsDevice.OpenGL.GetShader(vertShader, ShaderParameterName.CompileStatus, out int status);
        if (status != (int)GLEnum.True)
        {
            throw new Exception("Vertex shader compilation failed! " + _graphicsDevice.OpenGL.GetShaderInfoLog(vertShader));
        }
        
        uint fragShader = _graphicsDevice.OpenGL.CreateShader(ShaderType.FragmentShader);
        _graphicsDevice.OpenGL.ShaderSource(fragShader, fragmentShader);
        _graphicsDevice.OpenGL.CompileShader(fragShader);
        _graphicsDevice.OpenGL.GetShader(fragShader, ShaderParameterName.CompileStatus, out status);
        if (status != (int)GLEnum.True)
        {
            throw new Exception("Fragment shader compilation failed! " + _graphicsDevice.OpenGL.GetShaderInfoLog(fragShader));
        }
        
        _id = _graphicsDevice.OpenGL.CreateProgram();
        _graphicsDevice.OpenGL.AttachShader(_id, vertShader);
        _graphicsDevice.OpenGL.AttachShader(_id, fragShader);
        _graphicsDevice.OpenGL.LinkProgram(_id);

        _graphicsDevice.OpenGL.GetProgram(_id, GLEnum.LinkStatus, out status);
        if (status != (int)GLEnum.True)
        {
            throw new Exception("Shader linking failed! " + _graphicsDevice.OpenGL.GetProgramInfoLog(_id));
        }
        
        _graphicsDevice.OpenGL.DetachShader(_id, vertShader);
        _graphicsDevice.OpenGL.DetachShader(_id, fragShader);
        _graphicsDevice.OpenGL.DeleteShader(vertShader);
        _graphicsDevice.OpenGL.DeleteShader(fragShader);

        _uniforms = [];
    }

    /// <summary>
    /// Creates a Lumi2D mirror of another shader created by OpenGL.
    /// </summary>
    /// <param name="graphicsDevice">The graphics device created by the window.</param>
    /// <param name="original">The original program id</param>
    public Shader(GraphicsDevice graphicsDevice, uint original)
    {
        _graphicsDevice = graphicsDevice;
        _id = original;
    }
    
    private GraphicsDevice _graphicsDevice;
    private uint _id;
    /// <summary>
    /// Advanced: the OpenGL handle of this program (shader)
    /// </summary>
    /// <remarks>This may be removed at any time</remarks>
    public uint NativeHandle => _id;

    private Dictionary<string, int> _uniforms;
    
    public void SetUniform(string name, Matrix4X4<float> matrix)
    {
        Use();
        int uniformLoc = GetUniformLoc(name);
        
        if (uniformLoc == -1) return;

        Matrix4x4 system = matrix.ToSystem();
        
        _graphicsDevice.OpenGL.UniformMatrix4(uniformLoc, 1, false, ref system.M11);
    }
    public void SetUniform(string name, int v)
    {
        Use();
        int uniformLoc = GetUniformLoc(name);
        
        if (uniformLoc == -1) return;

        _graphicsDevice.OpenGL.Uniform1(uniformLoc, v);
    }
    public void SetUniform(string name, float v)
    {
        Use();
        int uniformLoc = GetUniformLoc(name);
        
        if (uniformLoc == -1) return;

        _graphicsDevice.OpenGL.Uniform1(uniformLoc, v);
    }
    public void SetUniform(string name, float x, float y)
    {
        Use();
        int uniformLoc = GetUniformLoc(name);
        
        if (uniformLoc == -1) return;

        _graphicsDevice.OpenGL.Uniform2(uniformLoc, x, y);
    }
    public void SetUniform(string name, float x, float y, float z)
    {
        Use();
        int uniformLoc = GetUniformLoc(name);

        if (uniformLoc == -1) return;

        _graphicsDevice.OpenGL.Uniform3(uniformLoc, x, y, z);
    }
    public void SetUniform(string name, float x, float y, float z, float w)
    {
        Use();
        int uniformLoc = GetUniformLoc(name);

        if (uniformLoc == -1) return;

        _graphicsDevice.OpenGL.Uniform4(uniformLoc, x, y, z, w);
    }
    public void SetUniform(string name, Vector2D<float> v) => SetUniform(name, v.X, v.Y);
    public void SetUniform(string name, Vector2 v) => SetUniform(name, v.X, v.Y);
    public void SetUniform(string name, Vector3D<float> v) => SetUniform(name, v.X, v.Y, v.Z);
    public void SetUniform(string name, Vector4D<float> v) => SetUniform(name, v.X, v.Y, v.Z, v.W);

    internal int GetUniformLoc(string name)
    {
        if (!_uniforms.TryGetValue(name, out int uniformLoc))
        {
            _uniforms.Add(name, uniformLoc = _graphicsDevice.OpenGL.GetUniformLocation(_id, name));
        }
        return uniformLoc;
    }

    public void Use()
    {
        _graphicsDevice.OpenGL.UseProgram(_id);
    }
}