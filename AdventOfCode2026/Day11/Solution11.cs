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

    private void FindSolutions(Instruction[] instructions, int currentInstruction, long target, HashSet<long> solutions, HashSet<string> seen)
    {
        if (!seen.Add($"{currentInstruction}-{target}")) return;
        
        if (currentInstruction < 0)
        {
            solutions.Add(target);
            Console.WriteLine(solutions.Count);
            return;
        }

        var instruction = instructions[currentInstruction];
        var newTarget = instruction.ReverseModifier(target);
        
        if (instruction.Condition is not null)
        {
            if (!instruction.Condition(target))
                FindSolutions(instructions, currentInstruction - 1, target, solutions, seen);
            
            if (instruction.Condition(newTarget))
                FindSolutions(instructions, currentInstruction - 1, newTarget, solutions, seen);            
        }
        else
        {
            FindSolutions(instructions, currentInstruction - 1, newTarget, solutions, seen);    
        }

    }

    private static Instruction Parse(string line)
    {
        var parts = line.Split(' ');
        var op = parts[3];

        var instruction = new Instruction();

        if (op == "+")
            instruction.ReverseModifier = (target) => target - long.Parse(parts[4]);
        else
            instruction.ReverseModifier = (target) => long.Parse(parts[2]) - target;

        if (parts.Length > 5)
        {
            var compareWith = long.Parse(parts[^1]);
            instruction.Condition = target => (parts[^2] == "<" && target < compareWith) ||
                                              (parts[^2] == ">" && target > compareWith);
        }

        return instruction;
    }

    [TestCase<long>("Sample", 40), TestCase<long>("Puzzle", 9999)]
    public override async Task<long> SolvePart2Async(string filename)
    {
        var lines = await File.ReadAllLinesAsync(filename);
        var instructions = lines.Select(Parse).ToArray();
        
        var solutions = new HashSet<long>();
        var seen = new HashSet<string>();
        FindSolutions(instructions, instructions.Length - 1, 2026, solutions, seen);

        return solutions.Count;
    }

    public record Instruction
    {
        public Func<long,long> ReverseModifier { get; set; }
        public Func<long,bool>? Condition { get; set; }
    }
}
