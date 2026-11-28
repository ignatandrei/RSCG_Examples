using MethodCloningDemo.Formats.Bmp;
using Zomp.MethodCloning;

namespace MethodCloningDemo;

public class Image
{
}

public static partial class ImageExtensions
{
    /// <summary>Saves the image in the Bmp format.</summary>
    [CloneVariants("Bmp", "Gif", "Png")]
    public static void SaveAsBmp(Image image, BmpEncoder encoder)
    {
        Console.WriteLine($"Saving {BmpFormat.Instance.Name}: {encoder.Name}");
    }
}
