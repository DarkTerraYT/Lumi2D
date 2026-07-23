namespace Lumi2D.Core.Exceptions;

public enum OpenGlObjectType
{
    VertexBuffer,
    IndexBuffer,
    VertexArray,
    Texture,
}

public class InvalidObjectException : Exception
{
    public OpenGlObjectType ObjectType { get;}
    
    public InvalidObjectException(OpenGlObjectType type) : base($"OpenGL object {type} is invalid! (id of 0)")
    {
        ObjectType = type;
    }
}