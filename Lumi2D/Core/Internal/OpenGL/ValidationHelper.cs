using Silk.NET.OpenGL;

namespace Lumi2D.Core.Internal.OpenGL;

internal static class ValidationHelper
{
    public static bool IsValidTextureUnit(GL gl, int textureUnit, out string reason)
    {
        if (textureUnit < 0)
        {
            reason = "Texture unit must be >= 0.";
            return false;
        }

        int maxTextures = gl.GetInteger(GetPName.MaxTextureImageUnits);
        if (textureUnit >= maxTextures)
        {
            reason = $"Texture unit {textureUnit} is higher than the max supported by this graphics device! Keep in mind that all graphics devices have a limit to the number of texture units they have and that number varies between graphics devices. On this device it is {maxTextures}.";
            return false;
        }

        reason = "";
        return true;
    }
    public static bool IsValidTextureUnit(GL gl, TextureUnit textureUnit, out string reason)
    {
        return IsValidTextureUnit(gl, textureUnit - TextureUnit.Texture0, out reason);
    }

    public static void CheckValidTextureUnitElseThrow(GL gl, TextureUnit textureUnit)
    {
        if (!IsValidTextureUnit(gl, textureUnit, out string reason))
        {
            throw new Exception(reason);
        }
    }
    public static void CheckValidTextureUnitElseThrow(GL gl, int textureUnit)
    {
        if (!IsValidTextureUnit(gl, textureUnit, out string reason))
        {
            throw new Exception(reason);
        }
    }
}