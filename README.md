# GcodeParserSharp
A C# library to parse 3D-printer G-code, estimate print time and extruded filament volume, and build per-layer line geometry for viewing with HelixToolkit Nex.
The logic behind the project is based on the gCodeViewer by @hudbrog.

The library targets .NET 9 and uses [HelixToolkit Nex](https://github.com/helix-toolkit/helix-toolkit-nex) for 3D geometry. Nex requires a Vulkan 1.3-compatible GPU and drivers to render; parsing and geometry generation do not initialize a graphics device.

Project: https://github.com/hudbrog/gCodeViewer </br>
License: https://github.com/hudbrog/gCodeViewer/blob/master/LICENSE (https://creativecommons.org/licenses/by/4.0/)

# Nuget
Get the latest version from nuget.org<br>

## .NET 9 and HelixToolkit Nex
[![NuGet](https://img.shields.io/nuget/v/GcodeParserSharp.svg?style=flat-square&label=nuget)](https://www.nuget.org/packages/GcodeParserSharp/)
[![NuGet](https://img.shields.io/nuget/dt/GcodeParserSharp.svg)](https://www.nuget.org/packages/GcodeParserSharp)

## MAUI
[![NuGet](https://img.shields.io/nuget/v/GcodeParserSharp.Maui.svg?style=flat-square&label=nuget)](https://www.nuget.org/packages/GcodeParserSharp.Maui/)
[![NuGet](https://img.shields.io/nuget/dt/GcodeParserSharp.Maui.svg)](https://www.nuget.org/packages/GcodeParserSharp.Maui)

# Usage
You can use the `GcodeParser.Instance` to parse any gcode file.
```csharp

public async Task ParseGcodeAsync()
{
    public string testfile = @"Gcodes\Test.gcode";
    var prog = new Progress<int>(percent =>
    {
        Console.WriteLine($"Parsed: {percent}%");
    });
    if (File.Exists(testfile))
    {
        CancellationTokenSource cts = new CancellationTokenSource();
        var gcode = await GcodeParser.Instance.FromFileAsync(testfile, prog, cts.Token, false);
        if (gcode != null)
        {
            Console.WriteLine($"Gcode parsed in: {gcode.ParsingDuration}");
        }
        else
            Assert.Fail($"Parsed gcoe was null: {testfile}");
    }
    else
        Assert.Fail($"{testfile} not found!");
}
```

After parsing, create one Nex line-list geometry per layer:
```csharp
var layerGeometries = await new GcodeModelBuilder()
    .BuildGcodeLayerModelListAsync(gcode, progress);
```
The resulting `Geometry` objects contain the extruding moves for each layer and can be added to a Nex scene.

## Migration note
The library now targets .NET 9 and returns Nex `Geometry` objects from `IGcodeModelBuilder`; the former WPF/SharpDX `LineBuilder` API is no longer available.

# Dependencies
HelixToolkit Nex: https://github.com/helix-toolkit/helix-toolkit-nex </br>
OctoPrintSharpApi: https://github.com/AndreasReitberger/OctoPrintSharpApi
