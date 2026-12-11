namespace AdventOfCode2026.Day11;

public class Solution11 : BaseSolution<long>
{
    [TestCase<long>("Sample", 3545), TestCase<long>("Puzzle", 27248337)]
    public override async Task<long> SolvePart1Async(string filename)
    {
        var instructions = await File.ReadAllLinesAsync(filename);
        var acc = 2026L;

        foreach (var instruction in instructions)
        {
            // acc = acc + 48 if acc < 460
            //  0  1  2  3  4  5  6  7  8
            var parts = instruction.Split(' ');
            if (parts.Length > 5)
            {
                var compareWith = long.Parse(parts[^1]);
                if (parts[^2] == "<" && acc >= compareWith) continue;
                if (parts[^2] == ">" && acc <= compareWith) continue;
            }

            var op = parts[3];
            if (op == "+")
                acc += long.Parse(parts[4]);
            else
                acc = long.Parse(parts[2]) - acc;

        }
        
        return acc;
    }

    [TestCase<long>("Sample2", 9999), TestCase<long>("Puzzle", 9999)]
    public override async Task<long> SolvePart2Async(string filename)
    {
        await Task.Delay(1);
        return 1;
    }
}
