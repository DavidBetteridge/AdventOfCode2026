namespace AdventOfCode2026.Day01;

public class Solution01 : BaseSolution
{
    [TestCase("Part1_Sample", 2), TestCase("Part1", 1)]
    public override async Task<double> SolvePart1Async(string filename)
    {
        var lines = await File.ReadAllLinesAsync(filename);
        
        return lines.Length;
    }

    [TestCase("Part2_Sample", 2), TestCase("Part2", 1)]
    public override async Task<double> SolvePart2Async(string filename)
    {
        var lines = await File.ReadAllLinesAsync(filename);
        
        return lines.Length;
    }
}