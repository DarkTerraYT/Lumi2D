using Lumi2D.Core.Math;

namespace Lumi2D.Text;

/// <summary>
/// Stores data related to a font character.
/// </summary>
public struct CharacterData
{
    /// <summary>
    /// The UV of the character in pixels
    /// </summary>
    public Rect Uv;
    /// <summary>
    /// the size and position of the character's quad. Measured in em
    /// </summary>
    public Rect Plane;
    /// <summary>
    /// Whether this character has a quad
    /// </summary>
    public bool HasQuad;
    /// <summary>
    /// How far to move the pen. Measured in em, i.e 
    /// </summary>
    public float Advance;
    /// <summary>
    /// The kerning this character compared to others. Characters are in utf-32 codes. If the kerning is equal to zero for a certain character it does not need to be added.
    /// </summary>
    public Dictionary<int, float> Kerning;
}