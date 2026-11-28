namespace MethodCloningDemo.Formats.Bmp
{
    public sealed class BmpEncoder
    {
        public string Name => "BMP encoder";
    }

    public sealed class BmpFormat
    {
        public static BmpFormat Instance { get; } = new();
        public string Name => "BMP";
    }
}

namespace MethodCloningDemo.Formats.Gif
{
    public sealed class GifEncoder
    {
        public string Name => "GIF encoder";
    }

    public sealed class GifFormat
    {
        public static GifFormat Instance { get; } = new();
        public string Name => "GIF";
    }
}

namespace MethodCloningDemo.Formats.Png
{
    public sealed class PngEncoder
    {
        public string Name => "PNG encoder";
    }

    public sealed class PngFormat
    {
        public static PngFormat Instance { get; } = new();
        public string Name => "PNG";
    }
}
