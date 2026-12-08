using System.Numerics;
using Microsoft.Z3;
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

        using var ctxX = new Context();
        using var ctxY = new Context();
        using var solverX = ctxX.MkSolver();
        using var solverY = ctxY.MkSolver();
        var trackedConstraints = new Dictionary<string, BoolExpr>();
        var trackedRules = new Dictionary<string, string>();
        
        var variablesX = new Dictionary<string, RealExpr>();
        var variablesY = new Dictionary<string, RealExpr>();
        var middles = new HashSet<string>();
        var consCount = 0;

        foreach (var rule in lines)
        {
            var parts = rule.Split(' ');
            var name = parts[0];
            
            if (!variablesX.ContainsKey(name))
                variablesX[name] = ctxX.MkRealConst(name);
            if (!variablesY.ContainsKey(name))
                variablesY[name] = ctxY.MkRealConst(name);
            
            if (rule.Contains(" at "))
            {
                var loc = parts[^1].Split(',').Select(int.Parse).ToList();
                var location = new Location
                {
                    X = loc[0],
                    Y = loc[1]
                };
                //solverX.Add(ctxX.MkEq(variablesX[name],ctxX.MkInt(location.X)));

                var constraint = ctxX.MkEq(variablesX[name], ctxX.MkInt(location.X));
                var trackingName = $"constraint_{++consCount}";
                var tracker = ctxX.MkBoolConst(trackingName);
                trackedConstraints[trackingName] = constraint;
                trackedRules[trackingName] = rule;
                solverX.AssertAndTrack(constraint, tracker);
                
                
                solverY.Add(ctxY.MkEq(variablesY[name],ctxY.MkInt(location.Y)));
                
            }
            else if (rule.Contains(" from "))
            {
                // B is +17,-161 from A
                var off = parts[2].Split(',').Select(int.Parse).ToList();
                var offset = new Location
                {
                    X = off[0],
                    Y = off[1]
                };
                var rhs = parts[^1];
                
                if (!variablesX.ContainsKey(rhs))
                {
                    variablesX[rhs] = ctxX.MkRealConst(rhs);
                    variablesY[rhs] = ctxY.MkRealConst(rhs);
                }

                var constraint = ctxX.MkEq(ctxX.MkAdd(ctxX.MkInt(offset.X), variablesX[rhs]), variablesX[name]);
                var trackingName = $"constraint_{++consCount}";
                var tracker = ctxX.MkBoolConst(trackingName);
                trackedConstraints[trackingName] = constraint;
                trackedRules[trackingName] = rule;
                solverX.AssertAndTrack(constraint, tracker);
                
                solverY.Add(ctxY.MkEq(ctxY.MkAdd(ctxY.MkInt(offset.Y), variablesY[rhs]), variablesY[name]));
               
                
            }
            else if (rule.Contains(" between "))
            {
                //D is between E and B
                var lhs = parts[3];
                var rhs = parts[5];

                if (!variablesX.ContainsKey(lhs))
                {
                    variablesX[lhs] = ctxX.MkRealConst(lhs);
                    variablesY[lhs] = ctxY.MkRealConst(lhs);
                }

                if (!variablesX.ContainsKey(rhs))
                {
                    variablesX[rhs] = ctxX.MkRealConst(rhs);
                    variablesY[rhs] = ctxY.MkRealConst(rhs);
                }
 
    
                // solverX.Add(
                //     ctxX.MkEq(
                //         ctxX.MkMul(ctxX.MkInt(2), variablesX[name]),
                //         ctxX.MkAdd(variablesX[lhs], variablesX[rhs])
                //     )
                // );
                
                // solverY.Add(
                //     ctxY.MkEq(
                //         ctxY.MkMul(ctxY.MkInt(2), variablesY[name]),
                //         ctxY.MkAdd(variablesY[lhs], variablesY[rhs])
                //     )
                // );

               // solverX.Add(ctxX.MkEq(ctxX.MkMod(variablesX[name], ctxX.MkInt(2)), ctxX.MkInt(0)));
               // solverY.Add(ctxY.MkEq(ctxY.MkMod(variablesY[name], ctxY.MkInt(2)), ctxY.MkInt(0)));
                
                // solverX.Add(ctxX.MkEq( ctxX.MkDiv(ctxX.MkAdd(variablesX[lhs], variablesX[rhs]),ctxX.MkInt(2)), variablesX[name]));
                // solverY.Add(ctxY.MkEq( ctxY.MkDiv(ctxY.MkAdd(variablesY[lhs], variablesY[rhs]),ctxY.MkInt(2)), variablesY[name]));
                
                var constraint = ctxX.MkEq(
                    ctxX.MkMul(ctxX.MkInt(2), variablesX[name]),
                    ctxX.MkAdd(variablesX[lhs], variablesX[rhs])
                );
                var trackingName = $"constraint_{++consCount}";
                var tracker = ctxX.MkBoolConst(trackingName);
                trackedConstraints[trackingName] = constraint;
                trackedRules[trackingName] = rule;
                solverX.AssertAndTrack(constraint, tracker);
                
                solverY.Add(
                    ctxY.MkEq(
                        ctxY.MkMul(ctxY.MkInt(2), variablesY[name]),
                        ctxY.MkAdd(variablesY[lhs], variablesY[rhs])
                    )
                );
                
            //    middles.Add(name);

            }
            else
                throw new Exception(rule);
        }

        
        
        var targetToFind = "X";

        var xStatus = solverX.Check();
        if (Status.SATISFIABLE == xStatus)
        {
            Console.WriteLine($"x = {solverX.Model.Evaluate(variablesX[targetToFind])}");
        }
        else
        {
            Console.WriteLine("No solution found. " + xStatus);
            
            var initialCore = solverX.UnsatCore
                .Select(x => x.ToString())
                .ToList();

            var minimalCore = MinimizeUnsatCore(
                ctxX,
                initialCore,
                trackedConstraints
            );

            Console.WriteLine("Minimal conflicting rules:");

            foreach (var name in minimalCore)
            {
                Console.WriteLine(
                    $"{name}: {trackedRules[name]}"
                );
            }
            
        }
        
        if (solverY.Check() == Status.SATISFIABLE)
        {
            Console.WriteLine($"y = {solverY.Model.Evaluate(variablesY[targetToFind])}");
        }
        else
        {
            Console.WriteLine("No solution found.");
        }
        
        //
        // Console.WriteLine("\nY constraints:");
        // foreach (var assertion in solverY.Assertions)
        //     Console.WriteLine(assertion);
        // Not 15699,13146
        return 1;
    }
    

    private List<string> MinimizeUnsatCore(
        Context ctx,
        IEnumerable<string> initialCore,
        Dictionary<string, BoolExpr> trackedConstraints)
    {
        var core = initialCore.ToList();

        for (int i = 0; i < core.Count;)
        {
            var candidate = core
                .Where((_, index) => index != i)
                .ToList();

            using var testSolver = ctx.MkSolver();

            foreach (var name in candidate)
                testSolver.Assert(trackedConstraints[name]);

            var status = testSolver.Check();

            if (status == Status.UNSATISFIABLE)
            {
                core.RemoveAt(i);
            }
            else
            {
                i++;
            }
        }

        return core;
    }


    private interface IUnsolvedRule
    {
        public string Name { get; set; }
        public List<string> Terms();
        bool Solve(Dictionary<string, Location> facts);
        void Rewrite(string replace, string replacement);
    }
    
    private class FromRule(string name, string rhs, Location offset) : IUnsolvedRule
    {
        public string Name { get; set; } = name;
        public string Rhs { get; private set;} = rhs;

        public List<string> Terms()
        {
            return [Name, Rhs];
        }

        public bool Solve(Dictionary<string, Location> facts)
        {
            var lhsSolved = facts.ContainsKey(Name);
            var rhsSolved = facts.ContainsKey(Rhs);

            if (!lhsSolved && !rhsSolved) return false;
            if (lhsSolved && rhsSolved) return true;

            if (!lhsSolved)
                facts[Name] = facts[Rhs] + offset;
            
            if (!rhsSolved)
                facts[Rhs] = facts[Name] - offset;
  
            return true;
        }

        public void Rewrite(string replace, string replacement)
        {
            if (Name == replace) Name = replacement;
            if (Rhs == replace) Rhs = replacement;
        }

        public override string ToString() => $"{Name} is {offset.X},{offset.Y} from {Rhs}";
        public string Key => $"{offset.X},{offset.Y} from {Rhs}";
        public string InverseKey => $"{Name} is {offset.X},{offset.Y}";

    }

    private class BetweenRule(string name, string lhs, string rhs) : IUnsolvedRule
    {
        public string Name { get; set; } = name;
        public string Lhs { get; private set; } = lhs;
        public string Rhs { get; private set; } = rhs;
        public override string ToString() => $"{Name} is between {Lhs} and {Rhs}";
        
        public string Key => $"Between {Lhs} and {Rhs}";
        public List<string> Terms()
        {
            return [Name, Lhs, Rhs];
        }
        
        
        public bool Solve(Dictionary<string, Location> facts)
        {
            //D is between E and B.   E..D..B
            var middleSolved = facts.ContainsKey(Name);
            var lhsSolved = facts.ContainsKey(Lhs);
            var rhsSolved = facts.ContainsKey(Rhs);

            var unsolved = 0;
            if (!middleSolved) unsolved++;
            if (!lhsSolved) unsolved++;
            if (!rhsSolved) unsolved++;
            if (unsolved > 1) return false;
            if (unsolved == 0) return true;
            
            // Exactly 1 unsolved.
            if (!middleSolved)
                facts[Name] = new Location
                {
                    X = (facts[Lhs].X + facts[Rhs].X) / 2,
                    Y = (facts[Lhs].Y + facts[Rhs].Y) / 2,
                };

            if (!rhsSolved)
                facts[Rhs] = (facts[Name] - facts[Lhs]) + facts[Name];
            
            if (!lhsSolved)
                facts[Lhs] = facts[Name] - (facts[Rhs] - facts[Name]);
            
            return true;
        }
        
        public void Rewrite(string replace, string replacement)
        {
            if (Lhs == replace) Lhs = replacement;
            if (Rhs == replace) Rhs = replacement;
            if (Name == replace) Name = replacement;
        }
    }
    

}
