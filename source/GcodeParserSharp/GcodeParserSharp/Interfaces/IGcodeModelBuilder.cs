using HelixToolkit.Nex.Geometries;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AndreasReitberger.Parser.Gcode.Interfaces
{
    public interface IGcodeModelBuilder
    {
        Task<List<Geometry>> BuildGcodeLayerModelListAsync(Gcode gcode, IProgress<int>? progress);
    }
}