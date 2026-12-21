using AndreasReitberger.Parser.Gcode;
using AndreasReitberger.API.OctoPrint.Models;

namespace GcodeSharpParser.Test;

public class GcodeParserTests
{
    [Fact]
    public async Task FromFileAsync_ParsesWhitespaceAndM103StopsDirectDriveExtrusion()
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.gcode");
        try
        {
            File.WriteAllLines(path, ["M101", "\tG1\tX10\tY10\tF600", "M103", "G1 X20 Y10"]);

            var gcode = await new GcodeParser().FromFileAsync(
                path,
                new RecordingProgress<int>(),
                CancellationToken.None);

            Assert.NotNull(gcode);
            var commands = gcode.Commands.SelectMany(layer => layer).ToArray();
            Assert.Equal(2, commands.Length);
            Assert.True(commands[0].IsExtruding);
            Assert.False(commands[1].IsExtruding);
            Assert.False(gcode.IsWorking);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task FromFileAsync_ReportsAndReturnsNullForMissingFile()
    {
        var parser = new GcodeParser();
        var errorCount = 0;
        parser.Error += (_, _) => errorCount++;

        var result = await parser.FromFileAsync(
            Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.gcode"),
            new RecordingProgress<int>(),
            CancellationToken.None);

        Assert.Null(result);
        Assert.Equal(1, errorCount);
    }

    [Fact]
    public async Task FromGcodeAsync_HandlesEmptyFileAndReturnsProvidedModel()
    {
        var path = Path.GetTempFileName();
        try
        {
            var input = new Gcode(path);

            var result = await new GcodeParser().FromGcodeAsync(
                input,
                new RecordingProgress<int>(),
                CancellationToken.None);

            Assert.Same(input, result);
            Assert.Empty(input.Commands);
            Assert.False(input.IsWorking);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void FromOctoPrintFile_ReturnsInvalidModelWhenAnalysisIsMissing()
    {
        var result = GcodeParser.FromOctoPrintFile(new OctoPrintFile());

        Assert.False(result.IsValid);
        Assert.True(result.IsOctoPrintGcodeAnalysis);
    }

    private sealed class RecordingProgress<T> : IProgress<T>
    {
        public void Report(T value)
        {
        }
    }
}
