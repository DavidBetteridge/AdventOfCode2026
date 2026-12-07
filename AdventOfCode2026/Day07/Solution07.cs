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

    private sealed record Location : IAdditionOperators<Location, Location, Location>, ISubtractionOperators<Location,Location,Location>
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

        public static Location operator -(Location left, Location right)
        {
            return new Location
            {
                X = left.X - right.X,
                Y = left.Y - right.Y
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

        var solution = SolveFor(rules, "X");
        
        Console.WriteLine($"{solution.X},{solution.Y}");
        
        //17517,15487
        return 1;
    }
    
    [TestCase<int>("Puzzle", 9999)]
    public override async Task<int> SolvePart2Async(string filename)
    {
        var lines = await File.ReadAllLinesAsync(filename);

        var unsolvedRules = new List<IUnsolvedRule>();
        var facts = new Dictionary<string, Location>();

        foreach (var rule in lines)
        {
            var parts = rule.Split(' ');
            var name = parts[0];
            if (rule.Contains(" at "))
            {
                var loc = parts[^1].Split(',').Select(int.Parse).ToList();
                var location = new Location
                {
                    X = loc[0],
                    Y = loc[1]
                };
                facts.Add(name, location);
            }
            else if (rule.Contains(" from "))
            {
                // B is +17,-161 from A
                var lhs = parts[0];
                var off = parts[2].Split(',').Select(int.Parse).ToList();
                var offset = new Location
                {
                    X = off[0],
                    Y = off[1]
                };
                var rhs = parts[^1];
                unsolvedRules.Add(new FromRule(lhs, rhs, offset));
            }
            else if (rule.Contains(" between "))
            {
                //D is between E and B
                var target = parts[0];
                var lhs = parts[3];
                var rhs = parts[5];
                unsolvedRules.Add(new BetweenRule(target, lhs, rhs));
            }
        }

        var targetToFind = "X";
        while (unsolvedRules.Count > 0 && !facts.ContainsKey(targetToFind))
        {
            var rules = unsolvedRules.ToList();
            foreach (var rule in rules)
            {
                if (rule.Solve(facts))
                {
                    unsolvedRules.Remove(rule);
                }
            }
        }
        
        
        var solution = facts[targetToFind];
        return 1;
    }

    private interface IUnsolvedRule
    {
        bool Solve(Dictionary<string, Location> facts);
    }
    
    private class FromRule(string lhs, string rhs, Location offset) : IUnsolvedRule
    {
        public bool Solve(Dictionary<string, Location> facts)
        {
            var lhsSolved = facts.ContainsKey(lhs);
            var rhsSolved = facts.ContainsKey(rhs);

            if (!lhsSolved && !rhsSolved) return false;
            if (lhsSolved && rhsSolved) return true;

            if (!lhsSolved)
                facts[lhs] = facts[rhs] + offset;
            
            if (!rhsSolved)
                facts[rhs] = facts[lhs] - offset;
  
            return true;
        }
    }

    private class BetweenRule(string middle, string lhs, string rhs) : IUnsolvedRule
    {
        public bool Solve(Dictionary<string, Location> facts)
        {
            //D is between E and B.   E..D..B
            var middleSolved = facts.ContainsKey(middle);
            var lhsSolved = facts.ContainsKey(lhs);
            var rhsSolved = facts.ContainsKey(rhs);

            var unsolved = 0;
            if (!middleSolved) unsolved++;
            if (!lhsSolved) unsolved++;
            if (!rhsSolved) unsolved++;
            if (unsolved > 1) return false;
            if (unsolved == 0) return true;
            
            // Exactly 1 unsolved.
            if (!middleSolved)
                facts[middle] = new Location
                {
                    X = (facts[lhs].X + facts[rhs].X) / 2,
                    Y = (facts[lhs].Y + facts[rhs].Y) / 2,
                };

            if (!rhsSolved)
                facts[rhs] = (facts[middle] - facts[lhs]) + facts[middle];
            
            if (!lhsSolved)
                facts[lhs] = facts[middle] - (facts[rhs] - facts[middle]);
            
            return true;
        }
    }
    

}
