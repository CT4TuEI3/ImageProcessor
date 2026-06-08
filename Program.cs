using ImageProcessingModule;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

string outDir = "output";
Directory.CreateDirectory(outDir);

Console.WriteLine("Создаём тестовое изображение...");
using var testImage = new Image<Rgba32>(300, 200);
for (int y = 0; y < 200; y++)
    for (int x = 0; x < 300; x++)
        testImage[x, y] = new Rgba32((byte)(x * 255 / 300), (byte)(y * 255 / 200), 128);

string srcPath = Path.Combine(outDir, "source.png");
ImageProcessor.Save(testImage, srcPath);
Console.WriteLine($"  Исходник сохранён: {srcPath}  ({testImage.Width}×{testImage.Height})");

Console.WriteLine("\n[1] Resize 300×200 → 150×100");
using var resized = ImageProcessor.Resize(testImage, 150, 100);
string r1 = Path.Combine(outDir, "1_resize.png");
ImageProcessor.Save(resized, r1);
Console.WriteLine($"  Размер: {resized.Width}×{resized.Height}  ✓  → {r1}");

Console.WriteLine("\n[2] ResizeKeepAspect (maxDimension=120)");
using var resizedAspect = ImageProcessor.ResizeKeepAspect(testImage, 120);
string r2 = Path.Combine(outDir, "2_resize_aspect.png");
ImageProcessor.Save(resizedAspect, r2);
Console.WriteLine($"  Размер: {resizedAspect.Width}×{resizedAspect.Height}  ✓  → {r2}");

Console.WriteLine("\n[3] Rotate 45°");
using var rotated = ImageProcessor.Rotate(testImage, 45);
string r3 = Path.Combine(outDir, "3_rotate45.png");
ImageProcessor.Save(rotated, r3);
Console.WriteLine($"  Размер после поворота: {rotated.Width}×{rotated.Height}  ✓  → {r3}");

Console.WriteLine("\n[4] FlipHorizontal");
using var flipH = ImageProcessor.FlipHorizontal(testImage);
string r4 = Path.Combine(outDir, "4_flip_h.png");
ImageProcessor.Save(flipH, r4);
Console.WriteLine($"  ✓  → {r4}");

Console.WriteLine("\n[5] FlipVertical");
using var flipV = ImageProcessor.FlipVertical(testImage);
string r5 = Path.Combine(outDir, "5_flip_v.png");
ImageProcessor.Save(flipV, r5);
Console.WriteLine($"  ✓  → {r5}");

Console.WriteLine("\n[6] ApplyGrayscale");
using var gray = ImageProcessor.ApplyGrayscale(testImage);
string r6 = Path.Combine(outDir, "6_grayscale.png");
ImageProcessor.Save(gray, r6);
Console.WriteLine($"  ✓  → {r6}");

Console.WriteLine("\n[7] ApplyBlur (radius=5)");
using var blurred = ImageProcessor.ApplyBlur(testImage, 5);
string r7 = Path.Combine(outDir, "7_blur.png");
ImageProcessor.Save(blurred, r7);
Console.WriteLine($"  ✓  → {r7}");

Console.WriteLine("\n[8] ApplySharpen");
using var sharp = ImageProcessor.ApplySharpen(testImage);
string r8 = Path.Combine(outDir, "8_sharpen.png");
ImageProcessor.Save(sharp, r8);
Console.WriteLine($"  ✓  → {r8}");

Console.WriteLine("\n[9] ApplyBrightness (1.5)");
using var bright = ImageProcessor.ApplyBrightness(testImage, 1.5f);
string r9 = Path.Combine(outDir, "9_brightness.png");
ImageProcessor.Save(bright, r9);
Console.WriteLine($"  ✓  → {r9}");

Console.WriteLine("\n[10] ApplyContrast (1.5)");
using var contrast = ImageProcessor.ApplyContrast(testImage, 1.5f);
string r10 = Path.Combine(outDir, "10_contrast.png");
ImageProcessor.Save(contrast, r10);
Console.WriteLine($"  ✓  → {r10}");

Console.WriteLine("\n[11] Save as JPEG (quality=85)");
string r11 = Path.Combine(outDir, "11_jpeg_q85.jpg");
ImageProcessor.Save(testImage, r11, jpegQuality: 85);
Console.WriteLine($"  ✓  → {r11}");

Console.WriteLine("\n══════════════════════════════════════════════");
Console.WriteLine($"Все тесты пройдены! Результаты в папке: {Path.GetFullPath(outDir)}");
Console.WriteLine("Открой папку output/ — там 11 файлов для визуальной проверки.");
