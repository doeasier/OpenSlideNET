using PooledGrowableBufferHelper;
using SkiaSharp;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace OpenSlideNET
{
    public static class OpenSlideImageAssociatedImageExtensions
    {
        private static SKBitmap ReadImage(OpenSlideImage image, string name)
        {
            if (!image.TryGetAssociatedImageDimensions(name, out var dims))
            {
                throw new KeyNotFoundException();
            }
            return image.ReadAssociatedBitmap(name, dims.Width, dims.Height);
        }

        public static byte[] GetAssociatedImageAsJpeg(this OpenSlideImage image, string name, int quality = 75)
        {
            using var buffer = ReadImage(image, name);
            using var ms = PooledMemoryStreamManager.Shared.GetStream();
            buffer.SaveAsJpeg(ms, quality);
            return ms.ToArray();
        }

        public static void GetAssociatedImageAsJpegToStream(this OpenSlideImage image, string name, Stream stream, int quality = 75)
        {
            using var buffer = ReadImage(image, name);
            using var ms = PooledMemoryStreamManager.Shared.GetStream();
            buffer.SaveAsJpeg(ms, quality);
            ms.Seek(0, SeekOrigin.Begin);
            ms.CopyTo(stream);
        }

        public static void GetAssociatedImageAsJpegToStream(this OpenSlideImage image, string name, MemoryStream stream, int quality = 75)
        {
            using var buffer = ReadImage(image, name);
            using var ms = PooledMemoryStreamManager.Shared.GetStream();
            buffer.SaveAsJpeg(stream, quality);
        }

        public static async Task GetAssociatedImageAsJpegToStreamAsync(this OpenSlideImage image, string name, Stream stream, int quality = 75, CancellationToken cancellationToken = default)
        {
            using var buffer = ReadImage(image, name);
            using var ms = PooledMemoryStreamManager.Shared.GetStream();
            buffer.SaveAsJpeg(ms, quality);
            ms.Seek(0, SeekOrigin.Begin);
            await ms.CopyToAsync(stream, 4096, cancellationToken).ConfigureAwait(false);
        }
    }
}
