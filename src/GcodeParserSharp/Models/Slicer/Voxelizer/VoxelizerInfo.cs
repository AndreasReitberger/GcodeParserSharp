using System.Text.Json.Serialization;

namespace AndreasReitberger.Parser.Gcode.Slicer
{
    public partial class VoxelizerInfo
    {
        [JsonPropertyName("toolhead")]
        public string Toolhead { get; set; } = string.Empty;

        [JsonPropertyName("workflow")]
        public string Workflow { get; set; } = string.Empty;

        [JsonPropertyName("voxelizer_version")]
        public string VoxelizerVersion { get; set; } = string.Empty;

        [JsonPropertyName("voxel_size")]
        public double? VoxelSize { get; set; }

        [JsonPropertyName("printing_time")]
        public string PrintingTime { get; set; } = string.Empty;

        [JsonPropertyName("printer")]
        public string Printer { get; set; } = string.Empty;

        [JsonPropertyName("filament_usage")]
        public double[] FilamentUsage { get; set; } = [];

        [JsonPropertyName("preset_name_material")]
        public string PresetNameMaterial { get; set; } = string.Empty;

        [JsonPropertyName("preset_name_durability")]
        public string PresetNameDurability { get; set; } = string.Empty;

        [JsonPropertyName("preset_name_support")]
        public string PresetNameSupport { get; set; } = string.Empty;

        [JsonPropertyName("min_path_width")]
        public double? MinPathWidth { get; set; }

        [JsonPropertyName("max_path_width")]
        public double? MaxPathWidth { get; set; }

        [JsonPropertyName("min_layer_height")]
        public double? MinLayerHeight { get; set; }

        [JsonPropertyName("max_layer_height")]
        public double? MaxLayerHeight { get; set; }
    }
}
