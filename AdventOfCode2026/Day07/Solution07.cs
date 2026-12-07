using System.Numerics;

namespace AdventOfCode2026.Day07;

public class Solution07 : BaseSolution<int>
{
    // A is at 10606,13707
    // B is +17,-161 from A
    // C is -91,+60 from D
    // E is at 10379,13888
    // G is +0,-0 from H
    // SHOVEL is between F and C
    // F is at 9960,13817
    // D is between E and B

    private sealed record Location : IAdditionOperators<Location, Location, Location>
    {
        public required int X { get; set; }
        public required int Y { get; set; }

        public static Location operator +(Location left, Location right)
        {
            return new Location
            {
                X = left.X + right.X,
                Y = left.Y + right.Y
            };
        }
    }

    private sealed record Rule
    {
        public string Name  { get; set; }
        public string Text { get; set; }
        public Location? Location { get; set; }

        public Rule(string text)
        {
            var parts = text.Split(' ');
            Name = parts[0];
            Text = text;
        }
    }
    
    private Location SolveFor(Dictionary<string, Rule> rules, string ruleName)
    {
        var rule = rules[ruleName];
        if (rule.Location is not null)
            return rule.Location;

        var parts = rule.Text.Split(' ');
        
        // A is at 10606,13707
        if (rule.Text.Contains(" at "))
        {
            var loc = parts[^1].Split(',').Select(int.Parse).ToList();
            rule.Location = new Location
            {
                X = loc[0],
                Y = loc[1]
            };
        }
        
        // B is +17,-161 from A
        if (rule.Text.Contains(" from "))
        {
            var off = parts[2].Split(',').Select(int.Parse).ToList();
            var offset = new Location
            {
                X = off[0],
                Y = off[1]
            };

            var baseLoc = SolveFor(rules, parts[^1]);

            rule.Location = baseLoc + offset;
        }
        
        //D is between E and B
        if (rule.Text.Contains(" between "))
        {
            var rule1 = SolveFor(rules, parts[3]);
            var rule2 = SolveFor(rules, parts[5]);
            
            rule.Location = new Location
            {
                X = (rule1.X + rule2.X) / 2,
                Y = (rule1.Y + rule2.Y) / 2,
            };

        }
        
        
        return rule.Location!;
    }
    
    [TestCase<int>("Puzzle", 9999)]
    public override async Task<int> SolvePart1Async(string filename)
    {
        var lines = await File.ReadAllLinesAsync(filename);
        var rulesList = lines.Select(line => new Rule(line)).ToList();

        var rules = new Dictionary<string, Rule>();
        foreach (var rule in rulesList)
            rules[rule.Name] = rule;

        var solution = SolveFor(rules, "SHOVEL");
        
        Console.WriteLine($"{solution.X},{solution.Y}");
        
        //17517,15487
        return 1;
    }



    [TestCase<int>("Puzzle", 9999)]
    public override async Task<int> SolvePart2Async(string filename)
    {
        var lines = await File.ReadAllLinesAsync(filename);
        var rulesList = lines.Select(line => new Rule(line)).ToList();

        var rules = new Dictionary<string, Rule>();
        foreach (var rule in rulesList)
            rules[rule.Name] = rule;

        var solution = SolveFor(rules, "X");
        
        Console.WriteLine($"{solution.X},{solution.Y}");
        
        //17517,15487
        return 1;
    }
}
