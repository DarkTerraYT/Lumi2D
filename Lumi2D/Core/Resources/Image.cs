using Lumi2D.Core.Math;
using Silk.NET.Core;
using StbImageSharp;
using StbImageWriteSharp;
using ColorComponents = StbImageWriteSharp.ColorComponents;

namespace Lumi2D.Core.Resources;

/// <summary>
/// Represents a heap allocated CPU-side RGBA image.
/// </summary>
public class Image
{
    /// <summary>
    /// The RGBA data of the image
    /// </summary>
    public readonly byte[] Bytes;
    /// <summary>
    /// The image's width
    /// </summary>
    public readonly int Width;
    /// <summary>
    /// The image's height
    /// </summary>
    public readonly int Height;
    
    /// <summary>
    /// The dimensions of the image.
    /// </summary>
    public Vector2Int Size => new Vector2Int(Width, Height);
    
    /// <summary>
    /// Creates an image with the provided width, height and RGBA (0-255) data.
    /// </summary>
    /// <param name="width">The image width</param>
    /// <param name="height">The image height</param>
    /// <param name="bytes">The raw RGBA data</param>
    public Image(int width, int height, byte[] bytes)
    {
        Bytes = bytes;
        Width = width;
        Height = height;
    }

    /// <summary>
    /// Creates an image from the Silk.NET <see cref="RawImage"/>. Note: pixel data should be in RGBA and stored pixel array is separate from the passed in RawImage.
    /// </summary>
    /// <param name="image">The image to clone</param>
    public Image(in RawImage image) : this(image.Width, image.Height, image.Pixels.ToArray()) { }

    /// <summary>
    /// Creates a Texture2D from this image's data for use on the GPU. Note: even if this image is deallocated on the CPU it will remain on the GPU until it is either disposed or the application is closed.
    /// </summary>
    /// <param name="graphicsDevice">The window's graphics device</param>
    public Texture2D CopyToGpu(GraphicsDevice graphicsDevice)
    {
        return new Texture2D(graphicsDevice, Width, Height, Bytes);
    }

    /// <summary>
    /// Saves this image. Supported file types: .bmp, .jpg/jpeg, .png, .tga. Note: only PNGs and TGAs support transparency, .bmp files can technically store it but most programs ignore it.
    /// </summary>
    /// <param name="filePath">The file path to save the image to.</param>
    /// <param name="quality">Image quality (0-100). Only used with jpeg images.</param>
    public void Save(string filePath, int quality = 100)
    {
        string? dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
        ImageWriter writer = new ImageWriter();
        using FileStream stream = File.Create(filePath);

        string fileExtension = Path.GetExtension(filePath);
        switch (fileExtension)
        {
            case ".png":
                writer.WritePng(Bytes, Width, Height, ColorComponents.RedGreenBlueAlpha, stream);
                break;
            case ".jpg":
                case ".jpeg":
                writer.WriteJpg(Bytes, Width, Height, ColorComponents.RedGreenBlueAlpha, stream, quality);
                break;
            case ".bmp":
                writer.WriteBmp(Bytes, Width, Height, ColorComponents.RedGreenBlueAlpha, stream);
                break;
            case ".tga":
                writer.WriteTga(Bytes, Width, Height, ColorComponents.RedGreenBlueAlpha, stream);
                break;
        }
    }
    
    /// <summary>
    /// Converts this to a Silk.NET raw image. Note: the stored pixel array is separate from the in the returned RawImage.
    /// </summary>
    public RawImage ToSilk() => new RawImage(Width, Height, Bytes);

    /// <summary>
    /// Loads an RGBA image from a file.
    /// </summary>
    /// <param name="filePath">The file path to load.</param>
    public static Image FromFile(string filePath)
    {
        StbImage.stbi_set_flip_vertically_on_load(0);
        using var stream = File.Open(filePath, FileMode.Open);
        ImageResult image = ImageResult.FromStream(stream, StbImageSharp.ColorComponents.RedGreenBlueAlpha);
        return new Image(image.Width, image.Height, image.Data);
    }
}