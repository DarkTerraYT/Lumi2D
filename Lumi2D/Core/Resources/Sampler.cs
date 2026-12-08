using Lumi2D.Core.Enums;
using Silk.NET.OpenGL;

namespace Lumi2D.Core.Resources;

/// <summary>
/// Used to describe how textures should be sampled.
/// </summary>
/// <param name="filter"></param>
/// <param name="wrap"></param>
public struct Sampler(TextureFilter filter, TextureWrap wrap)
{
    /// <summary>
    /// How to filter the texture while up/downscaling
    /// </summary>
    public TextureFilter Filter = filter;
    /// <summary>
    /// How to handle UVs outside the range of 0-1
    /// </summary>
    public TextureWrap Wrap = wrap;
    
    /// <summary>
    /// The default sampler. Linear scaling without texture wrapping.
    /// </summary>
    public static Sampler Default => new Sampler(TextureFilter.Linear, TextureWrap.Clamp);
    /// <summary>
    /// The default sampler. Nearest scaling to preserve sharpness of pixels and no texture wrapping.
    /// </summary>
    public static Sampler PixelDefault => new Sampler(TextureFilter.Nearest, TextureWrap.Clamp);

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