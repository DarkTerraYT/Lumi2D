using System.Drawing;
using System.Text.Json.Nodes;
using Lumi2D.Core;
using Lumi2D.Core.Extensions;
using Lumi2D.Core.Math;
using Lumi2D.Core.Resources;

namespace Lumi2D.Text;

/// <summary>
/// Class to store info about an MSDF font and draw it.
/// </summary>
public class MsdfFont : Font
{
    /// <summary>
    /// The default MSDF vertex shader. provides a vertex color and tex coord to the fragment shader
    /// </summary>
    public const string MsdfVertexShader = @"
#version 330 core

layout(location = 0) in vec3 position;
layout(location = 1) in vec2 vTexCoord;
layout(location = 2) in vec4 vertexColor;

out vec2 texCoord;
out vec4 color;

uniform mat4 view;
uniform mat4 projection;

void main()
{
    gl_Position = projection * view * vec4(position, 1.0);
    texCoord = vec2(vTexCoord.x, 1 - vTexCoord.y);
    color = vertexColor;
}
";

    /// <summary>
    /// The default MSDF fragment shader.
    /// </summary>
    public const string MsdfFragmentShader = @"
#version 330 core

in vec2 texCoord;
in vec4 color;

// msdf texture will be bound to slot 0
uniform sampler2D texture0;
// pixel range and atlas size from class
uniform float pixelRange;
uniform vec2 atlasSize;

out vec4 outColor;

// msdf helper functions
float median(vec3 vec)
{
    return max(min(vec.x, vec.y), min(max(vec.x, vec.y), vec.z));
}

vec2 getUnitRange()
{
    return pixelRange / atlasSize;
}

vec2 getScreenTexSize(vec2 uv)
{
    return 1 / fwidth(uv);
}

float getScreenPixelRange(vec2 uv)
{
    return max(0.5 * dot(getUnitRange(), getScreenTexSize(uv)), 1.0);
}

void main()
{
    vec3 msd = texture(texture0, texCoord).rgb;
    float sd = median(msd);

    float screenPixelRange = getScreenPixelRange(texCoord);
    float alpha = clamp((sd - 0.5) * screenPixelRange + 0.5, 0, 1);
    outColor = vec4(color.rgb, color.a * alpha);
}
";

    /// <summary>
    /// Holds everything needed to draw MSDF fonts. <see href="https://github.com/Chlumsky/msdf-atlas-gen"/> will generate an atlas for you. If you did not use that to create your atlas use the other constructor instead.
    /// </summary>
    /// <param name="graphicsDevice">The graphics device associated with the window</param>
    /// <param name="atlasDataJson">The file contents of the json file <see href="https://github.com/Chlumsky/msdf-atlas-gen"/> generated containing character data and atlas data.</param>
    /// <param name="atlas">The atlas texture</param>
    /// <param name="customShader">The shader used to draw this font (or null for the default)</param>
    public MsdfFont(GraphicsDevice graphicsDevice, string atlasDataJson, Texture2D atlas, Shader? customShader = null) : base(atlasDataJson, atlas, customShader ?? new Shader(graphicsDevice, MsdfVertexShader, MsdfFragmentShader))
    {
        JsonNode? json = JsonNode.Parse(atlasDataJson);
        if (json == null)
        {
            throw new InvalidDataException("Atlas data is invalid");
        }
        
        PixelRange = json["atlas"]!["distanceRange"]!.GetValue<float>();
        AtlasSize = new Vector2(json["atlas"]!["size"]!.GetValue<float>());
    }

    private protected override void PrepareShader()
    {
        Shader?.SetUniform("pixelRange", PixelRange);
        Shader?.SetUniform("atlasSize", AtlasSize.Silk);
    }

    /// <summary>
    /// Holds everything needed to draw MSDF fonts. Use this if you did not use <see href="https://github.com/Chlumsky/msdf-atlas-gen"/>
    /// </summary>
    /// <param name="graphicsDevice">The graphics device associated with the window</param>
    /// <param name="characters">Character data of each character (utf-32)</param>
    /// <param name="pixelRange">The distance range (how far away the colorful parts can go from the center in each direction) </param>
    /// <param name="atlasSize">The font size glyphs were rendered at (pixels)</param>
    /// <param name="lineHeight">The height of one line</param>
    /// <param name="ascender">How high lowercase letters such as d, b and j extend from one x height (the height of the x character)</param>
    /// <param name="descender">How far the bottoms of letters extend down on characters such as g and q.</param>
    /// <param name="atlas">The atlas texture</param>
    /// <param name="customShader">The shader used to draw this font (or null for the default)</param>
    public MsdfFont(GraphicsDevice graphicsDevice, Dictionary<int, CharacterData> characters, float pixelRange, Vector2 atlasSize, float lineHeight, float ascender, float descender, Texture2D atlas, Shader? customShader = null) 
        : base(characters, lineHeight, ascender, descender, atlas, customShader ?? new Shader(graphicsDevice, MsdfVertexShader, MsdfFragmentShader))
    {
        PixelRange = pixelRange;
        AtlasSize = atlasSize;
    }

    /// <summary>
    /// The distance range (how far away the colorful parts can go from the center in each direction)
    /// </summary>
    public readonly float PixelRange;
    /// <summary>
    /// The font size the glyphs were rendered at. (X == Y, this is just a Vector2 for simplicity's sake when sending to shaders)
    /// </summary>
    public readonly Vector2 AtlasSize;

    
}