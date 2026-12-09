using System;
using System.IO;
using System.Threading.Tasks;
using SkiaSharp;
using Xunit;

namespace OpenSlideNET.Tests
{
    public class ImageEncodingTests
    {
        [Fact]
        public void PngTilePreservesPixelChannels()
        {
            using var slide = OpenSlideImage.Open(Path.Combine(AppContext.BaseDirectory, "Assets", "boxes.tiff"));
            var deepZoom = new DeepZoomGenerator(slide, 512, 0);
            byte[] raw = deepZoom.GetTile(9, 0, 0, out var info);
            byte[] encoded = deepZoom.GetTileAsPng(9, 0, 0, out _);

            using var bitmap = SKBitmap.Decode(encoded);
            Assert.Equal(SKEncodedImageFormat.Png, GetFormat(encoded));
            Assert.Equal((info.TileWidth, info.TileHeight), (bitmap.Width, bitmap.Height));
            bool hasOpaquePixel = false;
            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    int offset = (y * bitmap.Width + x) * 4;
                    SKColor pixel = bitmap.GetPixel(x, y);
                    byte alpha = raw[offset + 3];
                    Assert.Equal(alpha, pixel.Alpha);
                    if (alpha == 255)
                    {
                        Assert.Equal(new SKColor(raw[offset + 2], raw[offset + 1], raw[offset]), pixel);
                        hasOpaquePixel = true;
                    }
                }
            }
            Assert.True(hasOpaquePixel);
        }

        [Fact]
        public async Task ResizeAndEncodeImagesToStreams()
        {
            using var slide = OpenSlideImage.Open(Path.Combine(AppContext.BaseDirectory, "Assets", "boxes.tiff"));
            var deepZoom = new DeepZoomGenerator(slide, 254, 1);
            using var tile = new MemoryStream();
            using var thumbnail = new MemoryStream();

            var info = deepZoom.GetTileInfo(6, 0, 0);
            Assert.NotEqual((info.Width, info.Height), ((long)info.TileWidth, (long)info.TileHeight));
            await deepZoom.GetTileAsPngToStreamAsync(6, 0, 0, tile);
            slide.GetThumbnailAsJpegToStream(60, (Stream)thumbnail);

            AssertImage(tile.ToArray(), SKEncodedImageFormat.Png, info.TileWidth, info.TileHeight);
            AssertImage(thumbnail.ToArray(), SKEncodedImageFormat.Jpeg, 60, 50);
        }

        [Fact]
        public void EncodeAssociatedImage()
        {
            using var slide = OpenSlideImage.Open(Path.Combine(AppContext.BaseDirectory, "Assets", "small.svs"));
            using var stream = new MemoryStream();
            slide.GetAssociatedImageAsJpegToStream("thumbnail", stream);

            AssertImage(stream.ToArray(), SKEncodedImageFormat.Jpeg, 16, 16);
        }

        private static void AssertImage(byte[] encoded, SKEncodedImageFormat format, int width, int height)
        {
            Assert.Equal(format, GetFormat(encoded));
            using var bitmap = SKBitmap.Decode(encoded);
            Assert.Equal((width, height), (bitmap.Width, bitmap.Height));
        }

        private static SKEncodedImageFormat GetFormat(byte[] encoded)
        {
            using var stream = new MemoryStream(encoded);
            using var codec = SKCodec.Create(stream);
            return codec.EncodedFormat;
        }
    }
}
