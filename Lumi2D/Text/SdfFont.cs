using System.Text.Json.Nodes;
using Lumi2D.Core.Math;
using Lumi2D.Core.Resources;

namespace Lumi2D.Text;

/// <summary>
/// Stores info about and draws an SDF font
/// </summary>
public class SdfFont : Font
{
    /// <summary>
    /// The default SDF vertex shader. provides a vertex color and tex coord to the fragment shader
    /// </summary>
    public const string SdfVertexShader = @"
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
    /// The default SDF fragment shader.
    /// </summary>
    public const string SdfFragmentShader = @"
#version 330 core

in vec2 texCoord;
in vec4 color;

// sdf texture will be bound to slot 0
uniform sampler2D texture0;
// pixel range and atlas size from class
uniform float pixelRange;
uniform vec2 atlasSize;

out vec4 outColor;

// sdf helper functions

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
    float sd = texture(texture0, texCoord).r;

    float screenPixelRange = getScreenPixelRange(texCoord);
    float alpha = clamp((sd - 0.5) * screenPixelRange + 0.5, 0, 1);
    outColor = vec4(color.rgb, color.a * alpha);
}
";
    
    /// <inheritdoc/>
    /// <param name="graphicsDevice">The graphics device associated with the window</param>
    public SdfFont(GraphicsDevice graphicsDevice, string atlasDataJson, Texture2D atlas, Shader? customShader = null) : base(atlasDataJson, atlas, customShader ?? new Shader(graphicsDevice, SdfVertexShader, SdfFragmentShader))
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

    /// <inheritdoc/>
    /// <param name="graphicsDevice">The graphics device associated with the window</param>
    /// <param name="pixelRange">The distance range (how far away the colorful parts can go from the center in each direction) </param>
    /// <param name="atlasSize">The font size glyphs were rendered at (pixels)</param>
    public SdfFont(GraphicsDevice graphicsDevice, Dictionary<int, CharacterData> characters, Vector2 atlasSize, float pixelRange, float lineHeight, float ascender, float descender, Texture2D atlas, Shader? customShader = null) 
        : base(characters, lineHeight, ascender, descender, atlas, customShader ?? new Shader(graphicsDevice, SdfVertexShader, SdfFragmentShader))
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