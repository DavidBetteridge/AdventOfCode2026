namespace AdventOfCode2026.Day02;

public class Solution02 : BaseSolution<int>
{
    [TestCase<int>("Sample", 16), TestCase<int>("Puzzle", 3585)]
    public override async Task<int> SolvePart1Async(string filename)
    {
        var program = "r" + await File.ReadAllTextAsync(filename);
        var distances = program.Zip(program[1..], Distance);
        var total = distances.Sum();
        return total;
    }

    [TestCase<int>("Sample2", 32), TestCase<int>("Puzzle", 5977)]
    public override async Task<int> SolvePart2Async(string filename)
    {
        var program = await File.ReadAllTextAsync(filename);
        var counts = (program).GroupBy(a => a)
                .Select(grp => new { c=grp.Key, count=grp.Count() })
                .Where(g => g.count>0)
                .ToList();
        
        var baseCount = counts.Sum(g => (g.count - 1) * 6);
        var shortProgram = string.Join("", counts.Select(g => g.c));
        var score = MaxScore(shortProgram, 'r');
        return baseCount+score;
    }

    private int MaxScore(string remainingProgram, char currentPosition)
    {
        var highest = 0;
        foreach (var to in remainingProgram )
        {
            var location = remainingProgram.IndexOf(to);
            var distance = Distance(currentPosition, to);
            var amendedProgram = remainingProgram.Remove(location, 1);
            highest = Math.Max(highest, distance + MaxScore(amendedProgram, to));
        }
        
        return highest;
    }

    private static int Distance(char arg1, char arg2)
    {
        if (arg1 == 'r' && arg2 == 'o') return 1;
        if (arg1 == 'r' && arg2 == 'y') return 2;
        if (arg1 == 'r' && arg2 == 'g') return 3;
        if (arg1 == 'r' && arg2 == 'b') return 4;
        if (arg1 == 'r' && arg2 == 'v') return 5;
        if (arg1 == 'r' && arg2 == 'r') return 6;
        
        if (arg1 == 'o' && arg2 == 'o') return 6;
        if (arg1 == 'o' && arg2 == 'y') return 1;
        if (arg1 == 'o' && arg2 == 'g') return 2;
        if (arg1 == 'o' && arg2 == 'b') return 3;
        if (arg1 == 'o' && arg2 == 'v') return 4;
        if (arg1 == 'o' && arg2 == 'r') return 5;
        
        if (arg1 == 'y' && arg2 == 'o') return 5;
        if (arg1 == 'y' && arg2 == 'y') return 6;
        if (arg1 == 'y' && arg2 == 'g') return 1;
        if (arg1 == 'y' && arg2 == 'b') return 2;
        if (arg1 == 'y' && arg2 == 'v') return 3;
        if (arg1 == 'y' && arg2 == 'r') return 4;
        
        if (arg1 == 'g' && arg2 == 'o') return 4;
        if (arg1 == 'g' && arg2 == 'y') return 5;
        if (arg1 == 'g' && arg2 == 'g') return 6;
        if (arg1 == 'g' && arg2 == 'b') return 1;
        if (arg1 == 'g' && arg2 == 'v') return 2;
        if (arg1 == 'g' && arg2 == 'r') return 3;
        
        if (arg1 == 'b' && arg2 == 'o') return 3;
        if (arg1 == 'b' && arg2 == 'y') return 4;
        if (arg1 == 'b' && arg2 == 'g') return 5;
        if (arg1 == 'b' && arg2 == 'b') return 6;
        if (arg1 == 'b' && arg2 == 'v') return 1;
        if (arg1 == 'b' && arg2 == 'r') return 2;
        
        if (arg2 == 'o') return 2;
        if (arg2 == 'y') return 3;
        if (arg2 == 'g') return 4;
        if (arg2 == 'b') return 5;
        if (arg2 == 'v') return 6; 
        return 1;
    }
}
