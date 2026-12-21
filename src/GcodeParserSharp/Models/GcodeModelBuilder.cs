using AndreasReitberger.Parser.Gcode.Interfaces;
using HelixToolkit.Nex.Geometries;
using HelixToolkit.Nex.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;

namespace AndreasReitberger.Parser.Gcode;

public sealed class GcodeModelBuilder : IGcodeModelBuilder
{
    public async Task<List<Geometry>> BuildGcodeLayerModelListAsync(
        Gcode gcode,
        IProgress<int>? progress
    )
    {
        ArgumentNullException.ThrowIfNull(gcode);

        gcode.IsWorking = true;
        try
        {
            var layerHeights = gcode.ZHeights.Keys.OrderBy(z => z).ToArray();
            var geometries = await Task.Run(() =>
            {
                var result = new List<Geometry>(gcode.Commands.Count);
                for (var layerIndex = 0; layerIndex < gcode.Commands.Count; layerIndex++)
                {
                    var layerZ = layerIndex < layerHeights.Length
                        ? layerHeights[layerIndex]
                        : 0;
                    var geometry = new Geometry(Topology.Line, isDynamic: true);
                    AddExtrusionSegments(geometry, gcode.Commands[layerIndex], layerZ);
                    result.Add(geometry);

                    progress?.Report(
                        gcode.Commands.Count == 0
                            ? 100
                            : (layerIndex + 1) * 100 / gcode.Commands.Count
                    );
                }

                if (gcode.Commands.Count == 0)
                {
                    progress?.Report(100);
                }

                return result;
            });

            gcode.Model3d = geometries;
            gcode.LayerModelGenerated = true;
            return geometries;
        }
        finally
        {
            gcode.IsWorking = false;
        }
    }

    private static void AddExtrusionSegments(
        Geometry geometry,
        IReadOnlyList<GcodeCommandLine> commands,
        double layerZ
    )
    {
        var currentX = 0d;
        var currentY = 0d;

        foreach (var command in commands)
        {
            var startX = IsFinite(command.PrevX) ? command.PrevX : currentX;
            var startY = IsFinite(command.PrevY) ? command.PrevY : currentY;
            var endX = IsFinite(command.X) ? command.X : startX;
            var endY = IsFinite(command.Y) ? command.Y : startY;

            if (command.IsExtruding)
            {
                LineGeometryBuilder.AddSegment(
                    geometry,
                    new Vector3((float)startX, (float)startY, (float)layerZ),
                    new Vector3((float)endX, (float)endY, (float)layerZ),
                    Vector4.One
                );
            }

            currentX = endX;
            currentY = endY;
        }
    }

    private static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);
}
