namespace Lumi2D.Core.Exceptions;

/// <summary>
/// Exception for an invalid OpenGL object. Used internally, but you are free to use this too.
/// </summary>
public class InvalidObjectException : Exception
{
    /// <summary>
    /// The type of object that is invalid.
    /// </summary>
    public string ObjectType { get; }
    /// <summary>
    /// Create an InvalidObjectException with the object type.
    /// </summary>
    public InvalidObjectException(string type) : base($"OpenGL object {type} is invalid! (id of 0)")
    {
        ObjectType = type;
    }
}