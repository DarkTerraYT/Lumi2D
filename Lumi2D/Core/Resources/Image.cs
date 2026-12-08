using Lumi2D.Core.Math;
using Silk.NET.Core;
using StbImageSharp;

namespace Lumi2D.Core.Resources;

/// <summary>
/// Represents a heap allocated CPU-side image.
/// </summary>
public class Image
{
    public readonly byte[] Bytes;
    public readonly int Width;
    public readonly int Height;
    
    public Vector2Int Size => new Vector2Int(Width, Height);
    
    public Image(int width, int height, byte[] bytes)
    {
        Bytes = bytes;
        Width = width;
        Height = height;
    }
    
    internal RawImage ToSilk() => new RawImage(Width, Height, Bytes);

    public static Image FromFile(string filePath)
    {
        StbImage.stbi_set_flip_vertically_on_load(0);
        ImageResult image = ImageResult.FromStream(File.Open(filePath, FileMode.Open));
        return new Image(image.Width, image.Height, image.Data);
    }
}