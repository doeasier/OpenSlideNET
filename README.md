# Jaine.OpenSlideNET

Jaine.OpenSlideNET provides .NET bindings for [OpenSlide](https://openslide.org/). The project is distributed under the MIT license.

- Source repository for the Jaine packages [doeasier/OpenSlideNET](https://github.com/doeasier/OpenSlideNET)
- Original project by YiGolden [yigolden/OpenSlideNET](https://github.com/yigolden/OpenSlideNET)

The [Jaine.OpenSlideNET.Interop](https://www.nuget.org/packages/Jaine.OpenSlideNET.Interop) package provides low-level P/Invoke bindings for Windows, Linux, and macOS. It requires a separate installation of native OpenSlide.

# Requirements
The following package are needed if you want to only use this library.
* [OpenSlide](https://openslide.org/download/) >= 4.0.1

The following applications are needed if you want to build and use this library.
* [.NET Core SDK](https://www.microsoft.com/net/learn/get-started/windows)
* [nuget.exe](https://www.nuget.org/downloads)

On Windows, extract the official OpenSlide Windows x64 binary package and place `libopenslide-1.dll` next to the application or on `PATH`.
On Linux and macOS, install a build that provides `libopenslide.so.1` or `libopenslide.1.dylib`, respectively, on the system library search path.

# How to Use

Install [Jaine.OpenSlideNET](https://www.nuget.org/packages/Jaine.OpenSlideNET) for the core bindings or [Jaine.OpenSlideNET.ImageExtensions](https://www.nuget.org/packages/Jaine.OpenSlideNET.ImageExtensions) for image encoding and Deep Zoom. The image extensions package brings in the core package as a dependency. Add the following using statement to your source file.
```csharp
using OpenSlideNET;
```

## Print OpenSlide library version
```csharp
Console.WriteLine(OpenSlideImage.LibraryVersion);
```

## Detect whether a virtual slide file can be opened
```csharp
string format = OpenSlideImage.DetectFormat(fileName);
Console.WriteLine(
        format == null ? 
        "File format not supported.":
        $"File format ({format}) supported.");
```

## Open a virtual slide file
```csharp
using (OpenSlideImage image = OpenSlideImage.Open(fileName))
{
    Console.WriteLine($"Width: {image.Width} Height: {image.Height}");
    Console.WriteLine($"Level count: {image.LevelCount}");
}
```

## Generate DeepZoom
```csharp
using (OpenSlideImage image = OpenSlideImage.Open(fileName))
{
    var dz = new DeepZoomGenerator(image, tileSize: 254, overlap: 1);
    // Generate dzi file.
    string dziFileContent = dz.GetDzi(format: "jpeg");
    // Get raw tile data.
    DeepZoomGenerator.TileInfo tileInfo;
    byte[] rawTileData = dz.GetTile(level: 0, locationX: 0, locationY: 0, out tileInfo);
    // rawTileData contains BGRA data for every pixel. rawTileData.Length == 4 * tileInfo.Width * tileInfo.Height
    if (tileInfo.ResizeNeeded)
    {
        // Code here to resize image from (tileInfo.Width, tileInfo.Height) to (tileInfo.TileWidth, tileInfo.TileHeight)
    }
    // Alternatively, use GetTileAsJpeg to directly get JPEG encoded data.
    byte[] someTile = dz.GetTileAsJpeg(level: 0, locationX: 0, locationY: 0, out tileInfo);
    // if you are using GetTileAsJpeg and friends, you do NOT need to manually resize image to (tileInfo.TileWidth, tileInfo.TileHeight) as GetTileAsJpeg does this for you.
}
```

# How to Build

If you want to build this library yourself, you should install [.NET Core SDK](https://www.microsoft.com/net/learn/get-started/windows), as well as put the directory contating nuget.exe on the PATH environmental variable.

Build Interop first so the rest of the solution can restore it from a local feed. Run these PowerShell commands from the project root.
```powershell
$feed = Join-Path (Get-Location) 'artifacts/nuget'
dotnet build interop/src/OpenSlideNET.Interop/OpenSlideNET.Interop.csproj -c Release "-p:PackageOutputPath=$feed"
dotnet build OpenSlideNET.sln -c Release --source $feed --source https://api.nuget.org/v3/index.json
```

If the build is successful, NuGet packages for OpenSlideNET and OpenSlideNET.ImageExtensions will be dropped in src\OpenSlideNET\bin\Release and src\OpenSlideNET.ImageExtensions\bin\Release. Use the following command to publish these packages to your local NuGet repository. (Replace C:\Data\NugetReops with your local repository path.)
```
nuget add src\OpenSlideNET\bin\Release\OpenSlideNET.<version>.nupkg -Source C:\Data\NugetReops
nuget add src\OpenSlideNET.ImageExtensions\bin\Release\OpenSlideNET.ImageExtensions.<version>.nupkg -Source C:\Data\NugetReops
```

To use your build in a .NET Core project, run the follow command in your project root.
```
dotnet add package OpenSlideNET --version <version> --source C:\Data\NugetReops
dotnet add package OpenSlideNET.ImageExtensions --version <version> --source C:\Data\NugetReops
```

# Future work
* Documentation
* Tests
