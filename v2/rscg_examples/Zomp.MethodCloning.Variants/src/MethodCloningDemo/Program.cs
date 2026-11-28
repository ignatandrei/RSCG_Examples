using MethodCloningDemo;
using MethodCloningDemo.Formats.Bmp;
using MethodCloningDemo.Formats.Gif;
using MethodCloningDemo.Formats.Png;

var image = new Image();

ImageExtensions.SaveAsBmp(image, new BmpEncoder());
ImageExtensions.SaveAsGif(image, new GifEncoder());
ImageExtensions.SaveAsPng(image, new PngEncoder());
