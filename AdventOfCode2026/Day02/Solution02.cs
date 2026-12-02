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
        var symbols = new[] { 'o', 'y', 'g', 'b', 'v', 'r' };
        var score = ScoreTransitions(program, 'r',symbols);
        return score;
    }
    
    private int ScoreTransitions(string remainingProgram, char currentPosition, char[] symbols)
    {
        if (remainingProgram == "") return 0;

        var highest = 0;
        var toRemove = ' ';
        foreach (var to in symbols)
        {
            if (remainingProgram.IndexOf(to) >= 0)
            {
                var distance = Distance(currentPosition, to);
                if (distance > highest)
                {
                    highest = distance;
                    toRemove = to;
                }
            }
        }
        remainingProgram = remainingProgram.Remove(remainingProgram.IndexOf(toRemove), 1);
        return highest + ScoreTransitions(remainingProgram, toRemove, symbols);
    }

    private static int Distance(char arg1, char arg2)
    {
        if (arg1 == arg2) return 6;
        
        if (arg1 == 'r' && arg2 == 'o') return 1;
        if (arg1 == 'r' && arg2 == 'y') return 2;
        if (arg1 == 'r' && arg2 == 'g') return 3;
        if (arg1 == 'r' && arg2 == 'b') return 4;
        if (arg1 == 'r' && arg2 == 'v') return 5;
        
        if (arg1 == 'o' && arg2 == 'y') return 1;
        if (arg1 == 'o' && arg2 == 'g') return 2;
        if (arg1 == 'o' && arg2 == 'b') return 3;
        if (arg1 == 'o' && arg2 == 'v') return 4;
        if (arg1 == 'o' && arg2 == 'r') return 5;
        
        if (arg1 == 'y' && arg2 == 'o') return 5;
        if (arg1 == 'y' && arg2 == 'g') return 1;
        if (arg1 == 'y' && arg2 == 'b') return 2;
        if (arg1 == 'y' && arg2 == 'v') return 3;
        if (arg1 == 'y' && arg2 == 'r') return 4;
        
        if (arg1 == 'g' && arg2 == 'o') return 4;
        if (arg1 == 'g' && arg2 == 'y') return 5;
        if (arg1 == 'g' && arg2 == 'b') return 1;
        if (arg1 == 'g' && arg2 == 'v') return 2;
        if (arg1 == 'g' && arg2 == 'r') return 3;
        
        if (arg1 == 'b' && arg2 == 'o') return 3;
        if (arg1 == 'b' && arg2 == 'y') return 4;
        if (arg1 == 'b' && arg2 == 'g') return 5;
        if (arg1 == 'b' && arg2 == 'v') return 1;
        if (arg1 == 'b' && arg2 == 'r') return 2;
        
        if (arg2 == 'o') return 2;
        if (arg2 == 'y') return 3;
        if (arg2 == 'g') return 4;
        if (arg2 == 'b') return 5;
        return 1;
    }
}
