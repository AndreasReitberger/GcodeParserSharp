using AndreasReitberger.Parser.Gcode;
using HelixToolkit.Nex.Graphics;

namespace GcodeSharpParser.Test;

public class GcodeModelBuilderTests
{
    [Fact]
    public async Task BuildGcodeLayerModelListAsync_ProducesNexLinesForExtrusionsOnly()
    {
        var gcode = new Gcode("test.gcode")
        {
            ZHeights = new Dictionary<double, int> { [0.2] = 1 },
            Commands =
            [
                [
                    new GcodeCommandLine
                    {
                        PrevX = 1,
                        PrevY = 2,
                        X = 3,
                        Y = 4,
                        IsExtruding = true,
                    },
                    new GcodeCommandLine
                    {
                        PrevX = 3,
                        PrevY = 4,
                        X = 5,
                        Y = 6,
                        IsExtruding = false,
                    },
                ],
            ],
        };

        var geometries = await new GcodeModelBuilder().BuildGcodeLayerModelListAsync(gcode, null);

        Assert.Single(geometries);
        Assert.Equal(Topology.Line, geometries[0].Topology);
        Assert.Equal(2, geometries[0].Vertices.Count);
        Assert.Same(geometries[0], gcode.Model3d[0]);
        Assert.True(gcode.LayerModelGenerated);
        Assert.False(gcode.IsWorking);
    }

    [Fact]
    public async Task BuildGcodeLayerModelListAsync_HandlesEmptyCommandList()
    {
        var gcode = new Gcode("empty.gcode");
        var progress = new RecordingProgress();

        var geometries = await new GcodeModelBuilder().BuildGcodeLayerModelListAsync(gcode, progress);

        Assert.Empty(geometries);
        Assert.Empty(gcode.Model3d);
        Assert.True(gcode.LayerModelGenerated);
        Assert.False(gcode.IsWorking);
        Assert.Equal(100, Assert.Single(progress.Values));
    }

    [Fact]
    public async Task BuildGcodeLayerModelListAsync_UsesZeroHeightWhenLayerHeightIsMissing()
    {
        var gcode = new Gcode("missing-height.gcode")
        {
            Commands =
            [
                [
                    new GcodeCommandLine
                    {
                        PrevX = 1,
                        PrevY = 2,
                        X = 3,
                        Y = 4,
                        IsExtruding = true,
                    },
                ],
            ],
        };

        var geometries = await new GcodeModelBuilder().BuildGcodeLayerModelListAsync(gcode, null);

        Assert.Single(geometries);
        Assert.Equal(2, geometries[0].Vertices.Count);
    }

    [Fact]
    public void GetGcodeLayerGeometry_ReturnsEmptyGeometryForOutOfRangeLayer()
    {
        var gcode = new Gcode("empty.gcode");

        var geometry = gcode.GetGcodeLayerGeometry(-1);

        Assert.Equal(Topology.Line, geometry.Topology);
        Assert.Empty(geometry.Vertices);
    }

    private sealed class RecordingProgress : IProgress<int>
    {
        public List<int> Values { get; } = [];

        public void Report(int value) => Values.Add(value);
    }
}
