using System;
using System.CommandLine;
using System.IO;

namespace SlideExporter
{
    class Program
    {
        static int Main(string[] args)
        {
            var source = new Argument<FileInfo>("source")
            {
                Description = "The whole slide image file.",
                Arity = ArgumentArity.ExactlyOne
            }.AcceptExistingOnly();
            var output = new Option<FileInfo>("--output", "--out", "-o")
            {
                Description = "Output location.",
                Arity = ArgumentArity.ExactlyOne
            };
            var format = new Option<string>("--format")
            {
                Description = "Format. (DeepZoom)",
                Arity = ArgumentArity.ExactlyOne
            };
            var tileSize = new Option<int>("--tile-size")
            {
                Description = "Tile size.",
                DefaultValueFactory = _ => 256,
                Arity = ArgumentArity.ZeroOrOne
            };
            var overlap = new Option<int>("--overlap")
            {
                Description = "Overlap.",
                DefaultValueFactory = _ => 0,
                Arity = ArgumentArity.ZeroOrOne
            };

            var command = new RootCommand("Export whole slide image to other formats.")
            {
                source, output, format, tileSize, overlap
            };
            command.SetAction(result => Run(
                result.GetValue(source),
                result.GetValue(output),
                result.GetValue(format),
                result.GetValue(tileSize),
                result.GetValue(overlap)));

            return command.Parse(args).Invoke();
        }

        private static void Run(FileInfo source, FileInfo output, string format, int tileSize, int overlap)
        {
            if (source is null)
            {
                throw new ArgumentNullException(nameof(source));
            }
            if (output is null)
            {
                Console.WriteLine("Error: Output location is not specified.");
                return;
            }
            if (string.IsNullOrEmpty(format))
            {
                Console.WriteLine("Error: Output format is not specified.");
                return;
            }

            if (!"DeepZoom".Equals(format, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Error: Only DeepZoom format is supported.");
                return;
            }

            DeepZoomExporter.Run(source, output, tileSize, overlap);
        }
    }
}
