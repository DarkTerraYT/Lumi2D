using System.Drawing;
using System.Reflection;
using System.Text;
using System.Text.Json.Nodes;
using Lumi2D.Core;
using Lumi2D.Core.Extensions;
using Lumi2D.Core.Math;
using Lumi2D.Core.Resources;

namespace Lumi2D.Text;

/// <summary>
/// Stores info about and draws a font from a prerendered atlas. If possible use an SDF font or MSDF font instead.
/// </summary>
public class Font
{
    /// <summary>
    /// Holds everything needed to draw fonts. <see href="https://github.com/Chlumsky/msdf-atlas-gen"/> will generate an atlas for you. If you did not use that to create your atlas use the other constructor instead.
    /// </summary>
    /// <param name="atlasDataJson">The file contents of the json file <see href="https://github.com/Chlumsky/msdf-atlas-gen"/> generated containing character data and atlas data.</param>
    /// <param name="atlas">The atlas texture</param>
    /// <param name="customShader">The shader used to draw this font (or null for the default)</param>
    public Font(string atlasDataJson, Texture2D atlas, Shader? customShader = null)
    {
        Atlas = atlas;
        Shader = customShader;

        JsonNode? json = JsonNode.Parse(atlasDataJson);
        if (json == null)
        {
            throw new InvalidDataException("Atlas data is invalid");
        }
        LineHeight = json["metrics"]!["lineHeight"]!.GetValue<float>();
        Ascender = json["metrics"]!["ascender"]!.GetValue<float>();
        Descender = json["metrics"]!["descender"]!.GetValue<float>();

        JsonArray glyphs = json["glyphs"]!.AsArray();
        foreach (JsonNode glyph in glyphs)
        {
            CharacterData data = default;
            data.Kerning = [];
            data.Advance = glyph!["advance"]!.GetValue<float>();

            int unicode = glyph["unicode"]!.GetValue<int>();
            
            if (glyph.TryGetValue("atlasBounds", out JsonNode? ab) && glyph.TryGetValue("planeBounds", out JsonNode? pb))
            {
                data.Uv.Top    = ab["top"]!.GetValue<float>();
                data.Uv.Bottom = ab["bottom"]!.GetValue<float>();
                data.Uv.Left   = ab["left"]!.GetValue<float>();
                data.Uv.Right  = ab["right"]!.GetValue<float>();

                data.Plane.Top    = -pb["top"]!.GetValue<float>();
                data.Plane.Bottom = -pb["bottom"]!.GetValue<float>();
                data.Plane.Left   = pb["left"]!.GetValue<float>();
                data.Plane.Right  = pb["right"]!.GetValue<float>();

                data.HasQuad = true;
            }

            _characters[unicode] = data;
        }
        JsonArray? kerning = json["kerning"]?.AsArray();
        if (kerning == null)
        {
            return;
        }
        foreach (JsonNode glyph in kerning)
        {
            int self = glyph!["unicode1"]!.GetValue<int>();
            CharacterData data = _characters[self];
            int other = glyph["unicode2"]!.GetValue<int>();
            float advance =  glyph["advance"]!.GetValue<float>();
            data.Kerning[other] = advance;
            _characters[self] = data;
        }
    }

    /// <summary>
    /// Holds everything needed to draw fonts. Use this if you did not use <see href="https://github.com/Chlumsky/msdf-atlas-gen"/>
    /// </summary>
    /// <param name="characters">Character data of each character (utf-32)</param>
    /// <param name="lineHeight">The height of one line</param>
    /// <param name="ascender">How high lowercase letters such as d, b and j extend from one x height (the height of the x character)</param>
    /// <param name="descender">How far the bottoms of letters extend down on characters such as g and q.</param>
    /// <param name="atlas">The atlas texture</param>
    /// <param name="customShader">The shader used to draw this font (or null for the default)</param>
    public Font(Dictionary<int, CharacterData> characters, float lineHeight, float ascender, float descender, Texture2D atlas,
        Shader? customShader = null)
    {
        Shader = customShader;
        Atlas = atlas;
        _characters = characters;

        LineHeight = lineHeight;
        Ascender = ascender;
        Descender = descender;
    }
    
    /// <summary>
    /// The shader this font uses. Null if it uses the default sprite batch shader.
    /// </summary>
    public Shader? Shader { 
        get;
        set;
    }

    /// <summary>
    /// The MSDF texture atlas of this font
    /// </summary>
    public readonly Texture2D Atlas;
    
    /// <summary>
    /// The height of one line
    /// </summary>
    public readonly float LineHeight;
    /// <summary>
    /// How high lowercase letters such as d, b and j extend from one x height (the height of the x character)
    /// </summary>
    public readonly float Ascender;
    /// <summary>
    /// How far the bottoms of letters extend down on characters such as g and q.
    /// </summary>
    public readonly float Descender;

    private readonly Dictionary<int, CharacterData> _characters = [];

    /// <summary>
    /// The character data of this font. Note: utf-32 character codes are used and not all characters may be defined, use <see cref="GetCharacterDataOrDefault"/> to get a specific character.
    /// </summary>
    public IReadOnlyDictionary<int, CharacterData> Character => _characters;

    private const int FallbackUnicode = '�';
    
    /// <summary>
    /// Gets a character from the <see cref="Character"/> dictionary or a default if it does not exist (� [0xFFFD] by default), further falling back to ? [0x003F], and finally nothing (default). Characters are ints to use their utf-32 character codes.
    /// </summary>
    /// <param name="character">The character to search for (utf-32)</param>
    /// <param name="fallback">The fallback character (utf-32), by default this is � [FFFD]</param>
    /// <returns></returns>
    public CharacterData GetCharacterDataOrDefault(int character, int fallback = FallbackUnicode)
    {
        if (Character.TryGetValue(character, out var c)) return c;
        if (Character.TryGetValue(fallback, out c)) return c;
        if (Character.TryGetValue('?', out c)) return c;
        return default; // HasQuad = false AND advance = 0 meaning the character gets skipped
    }

    /// <summary>
    /// Returns the size of this font in units (em * fontSize, e.g. font size = 3 em length = 4 {12, 4} )
    /// </summary>
    /// <param name="text"></param>
    /// <param name="fontSize"></param>
    /// <returns></returns>
    public Vector2 MeasureText(string text, float fontSize)
    {
        // change all line endings to unix (\n).
        string newText = text
            .Replace("\r\n", "\n") // windows
            .Replace("\r", "\n"); // macos

        float x = 0;
        float y = Ascender;
        float maxX = 0;

        int[] codepoints = newText.EnumerateRunes().Select(t => t.Value).ToArray(); // Rune.Value is the UTF-32 codepoint of the character. (we use UTF-32 for maximum support here)

        for (int i = 0; i < codepoints.Length; i++)
        {
            int codepoint = codepoints[i];
            if (codepoint == '\n')
            {
                x = 0;
                y += LineHeight;
                continue;
            }

            CharacterData data = GetCharacterDataOrDefault(codepoint); 
            x += data.Advance;

            if (i + 1 < codepoints.Length)
            {
                int next = codepoints[i + 1];
                if (data.Kerning.TryGetValue(next, out float kerning))
                {
                    x += kerning;
                }
            }

            if (x > maxX)
            {
                maxX = x;
            }
        }

        return new Vector2(maxX, y - Descender) * fontSize;
    }
    
    /// <summary>
    /// Override this method to set required shader properties for your font type.
    /// </summary>
    private protected virtual void PrepareShader()
    {
        
    }
    
    /// <summary>
    /// Draws the text to the sprite batch.
    /// </summary>
    /// <param name="batch">The sprite batch to use</param>
    /// <param name="text">The text to be drawn</param>
    /// <param name="position">Where to draw the text</param>
    /// <param name="fontSize">The text's font size in world units</param>
    /// <param name="pivot">where the origin lies on the final size of the text. (0,0) = top left, (1,1) = bottom right</param>
    /// <param name="color">The text color</param>
    /// <param name="pivotOnFirstLine">Whether the pivot is based off of the size of the first line (true) or the entire body</param>
    /// <param name="scale">The scale of the text</param>
    public void DrawText(SpriteBatch batch, string text, Vector2 position, float fontSize, Vector2 pivot, Color color, bool pivotOnFirstLine = false, Vector2? scale = null)
    {
        float depthPerSprite = batch.DepthPerSprite;
        batch.DepthPerSprite = 0; // do not change depth while we are drawing characters.
        // change all line endings to unix (\n).
        string newText = text
            .Replace("\r\n", "\n") // windows
            .Replace("\r", "\n");  // macos

        scale ??= Vector2.One;
        
        float fontSizeX = scale.Value.X * fontSize;
        float fontSizeY = scale.Value.Y * fontSize;
        
        float x = 0;
        float y = Ascender;
        int[] codepoints = newText.EnumerateRunes().Select(t => t.Value).ToArray(); // rune.Value is the UTF-32 codepoint of the character. (we use UTF-32 for maximum support here)

        Vector2 size = MeasureText(pivotOnFirstLine ? newText.Split('\n')[0] : newText, fontSize) * scale.Value;
        
        PrepareShader();
        
        for (int i = 0; i < codepoints.Length; i++)
        {
            int codepoint = codepoints[i];
            if (codepoint == '\n')
            {
                x = 0;
                y += LineHeight; // +y is down
                continue;
            }

            CharacterData data = GetCharacterDataOrDefault(codepoint);

            if (data.HasQuad)
            {
                var rect = new Rect(
                    position.X + (x + data.Plane.Left)      * fontSizeX - size.X * pivot.X,
                    position.X + (x + data.Plane.Right)    * fontSizeX - size.X * pivot.X,
                    position.Y + (y + data.Plane.Top)       * fontSizeY - size.Y * pivot.Y,
                    position.Y + (y + data.Plane.Bottom) * fontSizeY - size.Y * pivot.Y
                    );
                batch.DrawTexture(rect, Atlas, data.Uv, color, Shader);
            }
            
            x += data.Advance;
                
            if (i + 1 < codepoints.Length)
            {
                int next = codepoints[i + 1];
                if (data.Kerning.TryGetValue(next, out float kerning))
                {
                    x += kerning;
                }
            }
        }
        
        batch.DepthPerSprite = depthPerSprite;
        batch.SetDepth(batch.Depth + batch.DepthPerSprite);
    }

    /// <summary>
    /// Gets the default font as SDF (Inter Sans).
    /// </summary>
    public static Font Default(GraphicsDevice graphicsDevice)
    {
        var asm = Assembly.GetExecutingAssembly();
        using Stream? texture = asm.GetManifestResourceStream("Lumi2D.Assets.inter_sans.atlassdf.png");
        using Stream? json = asm.GetManifestResourceStream("Lumi2D.Assets.inter_sans.atlassdf.json");
        
        if (texture == null || json == null)
        {
            throw new InvalidOperationException("Failed to get inter sans font data from embedded resources.");
        }

        Texture2D altas = new Texture2D(graphicsDevice, texture);
        byte[] jsonBytes = new byte[json.Length];
        json.ReadExactly(jsonBytes, 0, jsonBytes.Length);
        string data = Encoding.UTF8.GetString(jsonBytes, 0, jsonBytes.Length);

        return new SdfFont(graphicsDevice, data, altas);
    }
    /// <summary>
    /// Gets the default font as MSDF (Inter Sans).
    /// </summary>
    public static Font DefaultMSDF(GraphicsDevice graphicsDevice)
    {
        var asm = Assembly.GetExecutingAssembly();
        using Stream? texture = asm.GetManifestResourceStream("Lumi2D.Assets.inter_sans.atlas.png");
        using Stream? json = asm.GetManifestResourceStream("Lumi2D.Assets.inter_sans.atlas.json");
        
        if (texture == null || json == null)
        {
            throw new InvalidOperationException("Failed to get inter sans font data from embedded resources.");
        }

        Texture2D altas = new Texture2D(graphicsDevice, texture);
        byte[] jsonBytes = new byte[json.Length];
        json.ReadExactly(jsonBytes, 0, jsonBytes.Length);
        string data = Encoding.UTF8.GetString(jsonBytes, 0, jsonBytes.Length);

        return new MsdfFont(graphicsDevice, data, altas);
    }
}