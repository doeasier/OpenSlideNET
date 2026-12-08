using SkiaSharp;
using System;
using System.IO;

namespace OpenSlideNET
{
    internal static class OpenSlideImageExtensions
    {
        public static SKBitmap ReadBitmap(this OpenSlideImage image, int level, long x, long y, long width, long height)
        {
            var bitmap = CreateBitmap(checked((int)width), checked((int)height));
            try
            {
                image.ReadRegion(level, x, y, width, height, bitmap.GetPixels());
                return bitmap;
            }
            catch
            {
                bitmap.Dispose();
                throw;
            }
        }

        public static SKBitmap ReadAssociatedBitmap(this OpenSlideImage image, string name, long width, long height)
        {
            var bitmap = CreateBitmap(checked((int)width), checked((int)height));
            try
            {
                image.ReadAssociatedImage(name, bitmap.GetPixels());
                return bitmap;
            }
            catch
            {
                bitmap.Dispose();
                throw;
            }
        }

        private static SKBitmap CreateBitmap(int width, int height)
        {
            if (width <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(width));
            }
            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(height));
            }

            // OpenSlide writes tightly packed, premultiplied ARGB32 (BGRA on little-endian systems).
            var info = new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Premul);
            return new SKBitmap(info, checked(width * 4));
        }

        public static SKBitmap ResizeBitmap(this SKBitmap bitmap, int width, int height)
        {
            var info = new SKImageInfo(width, height, bitmap.ColorType, bitmap.AlphaType);
            return bitmap.Resize(info, new SKSamplingOptions(SKCubicResampler.Mitchell))
                ?? throw new InvalidOperationException("SkiaSharp could not resize the OpenSlide image.");
        }

        public static void SaveAsJpeg(this SKBitmap bitmap, Stream stream, int quality)
        {
            if (quality < 1 || quality > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(quality));
            }
            using var pixels = bitmap.PeekPixels();
            var options = new SKJpegEncoderOptions(quality, SKJpegEncoderDownsample.Downsample420, SKJpegEncoderAlphaOption.BlendOnBlack);
            if (!pixels.Encode(stream, options))
            {
                throw new InvalidOperationException("SkiaSharp could not encode the OpenSlide image as JPEG.");
            }
        }

        public static void SaveAsPng(this SKBitmap bitmap, Stream stream)
        {
            if (!bitmap.Encode(stream, SKEncodedImageFormat.Png, 100))
            {
                throw new InvalidOperationException("SkiaSharp could not encode the OpenSlide image as PNG.");
            }
        }
    }
}
