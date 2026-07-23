using Lumi2D.Core.Enums;
using Silk.NET.OpenGL;

namespace Lumi2D.Core.Resources;

public struct Sampler(TextureFilter filter, TextureWrap wrap)
{
    public TextureFilter Filter = filter;
    public TextureWrap Wrap = wrap;
    
    public static Sampler Default => new Sampler(TextureFilter.MinLinearMagNearest, TextureWrap.Wrap);

    internal void Apply(GraphicsDevice graphicsDevice)
    {
        switch (Filter)
        {
            case TextureFilter.Linear:
                graphicsDevice.OpenGL.TexParameterI(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
                graphicsDevice.OpenGL.TexParameterI(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
                break;
            case TextureFilter.Nearest:
                graphicsDevice.OpenGL.TexParameterI(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
                graphicsDevice.OpenGL.TexParameterI(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);
                break;
            case TextureFilter.MinLinearMagNearest:
                graphicsDevice.OpenGL.TexParameterI(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
                graphicsDevice.OpenGL.TexParameterI(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);
                break;
            case TextureFilter.MinNearestMagLinear:
                graphicsDevice.OpenGL.TexParameterI(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
                graphicsDevice.OpenGL.TexParameterI(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
                break;
        }

        switch (Wrap)
        {
            case TextureWrap.Clamp:
                graphicsDevice.OpenGL.TexParameterI(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.ClampToBorder);
                graphicsDevice.OpenGL.TexParameterI(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.ClampToBorder);
                break;
            case TextureWrap.Wrap:
                graphicsDevice.OpenGL.TexParameterI(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
                graphicsDevice.OpenGL.TexParameterI(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);
                break;
            case TextureWrap.ClampHWrapV:
                graphicsDevice.OpenGL.TexParameterI(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.ClampToBorder);
                graphicsDevice.OpenGL.TexParameterI(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);
                break;
            case TextureWrap.WrapHClampV:
                graphicsDevice.OpenGL.TexParameterI(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
                graphicsDevice.OpenGL.TexParameterI(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.ClampToBorder);
                break;
        }
    }
}