using System.Text.Json.Serialization;

namespace AndreasReitberger.Parser.Gcode.Slicer
{
    public partial class VoxelizerSingleGcodeInfo
    {
        [JsonPropertyName("info")]
        public VoxelizerInfo[] Info { get; set; } = [];
    }
}
