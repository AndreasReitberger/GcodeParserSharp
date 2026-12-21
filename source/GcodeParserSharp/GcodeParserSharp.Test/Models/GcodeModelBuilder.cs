using AndreasReitberger.Parser.Gcode;
using AndreasReitberger.Parser.Gcode.Interfaces;
using HelixToolkit.Nex.Geometries;

namespace GcodeParserSharp.Test.Models;

public sealed class GcodeModelBuilder : IGcodeModelBuilder
{
    private readonly AndreasReitberger.Parser.Gcode.GcodeModelBuilder _builder = new();

    public Task<List<Geometry>> BuildGcodeLayerModelListAsync(
        Gcode gcode,
        IProgress<int>? progress
    ) => _builder.BuildGcodeLayerModelListAsync(gcode, progress);
}
