# ImageProcessor

Кросс-платформенный модуль обработки изображений на C# (.NET 10).  
Зависимость: [SixLabors.ImageSharp](https://github.com/SixLabors/ImageSharp) >= 3.0.

## Возможности

| Метод | Описание |
|---|---|
| `Resize(source, width, height)` | Изменение размера |
| `ResizeKeepAspect(source, maxDimension)` | Масштабирование с сохранением пропорций |
| `Rotate(source, angleDegrees)` | Поворот на произвольный угол |
| `FlipHorizontal(source)` | Горизонтальное отражение |
| `FlipVertical(source)` | Вертикальное отражение |
| `ApplyGrayscale(source)` | Перевод в оттенки серого |
| `ApplyBlur(source, radius)` | Размытие по Гауссу |
| `ApplySharpen(source, sigma)` | Повышение резкости |
| `ApplyBrightness(source, amount)` | Яркость |
| `ApplyContrast(source, amount)` | Контраст |
| `Save(image, filePath, jpegQuality)` | Сохранение в PNG / JPEG / BMP / GIF |
| `Load(filePath)` | Загрузка из файла |

## Запуск

```bash
dotnet run
```

Результаты сохраняются в папку `output/`.
