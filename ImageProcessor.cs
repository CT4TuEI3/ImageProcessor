using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Bmp;
using SixLabors.ImageSharp.Formats.Gif;

namespace ImageProcessingModule;

public class ImageProcessor {

    public static Image Resize(Image source, int newWidth, int newHeight) {
        if (source == null)   throw new ArgumentNullException(nameof(source));
        if (newWidth <= 0)    throw new ArgumentOutOfRangeException(nameof(newWidth));
        if (newHeight <= 0)   throw new ArgumentOutOfRangeException(nameof(newHeight));

        return source.Clone(ctx =>
            ctx.Resize(new ResizeOptions {
                Size    = new Size(newWidth, newHeight),
                Mode    = ResizeMode.Stretch,
                Sampler = KnownResamplers.Bicubic
            }));
    }

    public static Image ResizeKeepAspect(Image source, int maxDimension) {
        if (source == null)    throw new ArgumentNullException(nameof(source));
        if (maxDimension <= 0) throw new ArgumentOutOfRangeException(nameof(maxDimension));

        double ratio = Math.Min(
            (double)maxDimension / source.Width,
            (double)maxDimension / source.Height);

        int w = (int)Math.Round(source.Width  * ratio);
        int h = (int)Math.Round(source.Height * ratio);
        return Resize(source, w, h);
    }

    public static Image Rotate(Image source, float angleDegrees) {
        if (source == null) throw new ArgumentNullException(nameof(source));
        return source.Clone(ctx => ctx.Rotate(angleDegrees).BackgroundColor(Color.Transparent));
    }

    public static Image FlipHorizontal(Image source) {
        if (source == null) throw new ArgumentNullException(nameof(source));
        return source.Clone(ctx => ctx.Flip(FlipMode.Horizontal));
    }

    public static Image FlipVertical(Image source) {
        if (source == null) throw new ArgumentNullException(nameof(source));
        return source.Clone(ctx => ctx.Flip(FlipMode.Vertical));
    }

    public static Image ApplyGrayscale(Image source) {
        if (source == null) throw new ArgumentNullException(nameof(source));
        return source.Clone(ctx => ctx.Grayscale());
    }

    public static Image ApplyBlur(Image source, int radius = 3) {
        if (source == null) throw new ArgumentNullException(nameof(source));
        if (radius < 1)     throw new ArgumentOutOfRangeException(nameof(radius));
        return source.Clone(ctx => ctx.GaussianBlur(radius));
    }

    public static Image ApplySharpen(Image source, float sigma = 3f) {
        if (source == null) throw new ArgumentNullException(nameof(source));
        return source.Clone(ctx => ctx.GaussianSharpen(sigma));
    }

    /// amount: 0.0 = чёрное, 1.0 = без изменений, 2.0 = вдвое ярче.
    public static Image ApplyBrightness(Image source, float amount) {
        if (source == null) throw new ArgumentNullException(nameof(source));
        if (amount < 0)     throw new ArgumentOutOfRangeException(nameof(amount));
        return source.Clone(ctx => ctx.Brightness(amount));
    }

    /// amount: 0.0 = серое, 1.0 = без изменений, 2.0 = двойной контраст.
    public static Image ApplyContrast(Image source, float amount) {
        if (source == null) throw new ArgumentNullException(nameof(source));
        if (amount < 0)     throw new ArgumentOutOfRangeException(nameof(amount));
        return source.Clone(ctx => ctx.Contrast(amount));
    }

    /// Сохраняет изображение в файл. Поддерживаются: .png, .jpg/.jpeg, .bmp, .gif.
    public static void Save(Image image, string filePath, int jpegQuality = 90) {
        if (image == null)                       throw new ArgumentNullException(nameof(image));
        if (string.IsNullOrWhiteSpace(filePath)) throw new ArgumentException(nameof(filePath));

        string ext = Path.GetExtension(filePath).ToLowerInvariant();
        switch (ext) {
            case ".png":
                image.Save(filePath, new PngEncoder());  break;
            case ".jpg":
            case ".jpeg":
                image.Save(filePath, new JpegEncoder { Quality = jpegQuality }); break;
            case ".bmp":
                image.Save(filePath, new BmpEncoder());  break;
            case ".gif":
                image.Save(filePath, new GifEncoder());  break;
            default:
                throw new NotSupportedException($"Формат '{ext}' не поддерживается.");
        }
    }

    public static Image Load(string filePath) {
        if (string.IsNullOrWhiteSpace(filePath)) throw new ArgumentException(nameof(filePath));
        return Image.Load(filePath);
    }
}
