namespace AdventOfCode2026.Day06;

public class Solution06 : BaseSolution<int>
{
    [TestCase<int>("Sample", 6), TestCase<int>("Puzzle", 1538)]
    public override async Task<int> SolvePart1Async(string filename)
    {
        var instructions = await File.ReadAllLinesAsync(filename);
        var rules = new Dictionary<int, List<int>>();
        foreach (var instruction in instructions)
        {
            var parts = instruction.Split('-');
            var from = int.Parse(parts[0]);
            var toList = parts[1].Split(',').Select(int.Parse).ToList();

            if (!rules.TryGetValue(from, out var connections))
            {
                connections = [];
                rules[from] = connections;
            }

            foreach (var to in toList)
            {
                connections.Add(to);

                if (!rules.TryGetValue(to, out var reverseConnections))
                {
                    reverseConnections = [];
                    rules[to] = reverseConnections;
                }
                reverseConnections.Add(from);
                
            }
            
        }
        
        var corners = rules.Where(r => r.Value.Count == 2).Select(v=>v.Key).ToHashSet();
        var edges = rules.Where(r => r.Value.Count == 3).Select(v=>v.Key).ToHashSet();

        var grid = new List<List<int>>();
        var inGrid = new HashSet<int>();

        // First Row
        var topLeft = corners.First();
        grid.Add([topLeft]);
        inGrid.Add(topLeft);
        
        var tail = topLeft;
        var head = rules[topLeft][0];
        while (!corners.Contains(head))
        {
            grid[0].Add(head);
            inGrid.Add(head);
            var options = rules[head];
            var next = options.Single(o => o != tail && (edges.Contains(o) || corners.Contains(o)));
            tail = head;
            head = next;
        }
        grid[0].Add(head);
        inGrid.Add(head);
        
        // First Column
        tail = topLeft;
        head = rules[topLeft][1];
        grid.Add([head]);
        inGrid.Add(head);
        while (!corners.Contains(head))
        {
            var options = rules[head];
            var next = options.Single(o => o != tail && (edges.Contains(o) || corners.Contains(o)));
            tail = head;
            head = next;
            grid.Add([head]);
            inGrid.Add(head);
        }

        var width = grid[0].Count;
        var height = grid.Count;

        for (var row = 1; row < height; row++)
        {
            for (var col = 1; col < width; col++)
            {
                var above = rules[grid[row - 1][col]];
                var left = rules[grid[row][col - 1]];
                var common = above.Intersect(left).Where(c => !inGrid.Contains(c)).ToList();
                grid[row].Add(common.First());
                inGrid.Add(common.First());
            }
        }

        var middle = grid[(int)Math.Ceiling(height / 2.0)-1][(int)Math.Ceiling(width / 2.0)-1];
        
        return middle;
    }

    [TestCase<int>("Sample2", 9999), TestCase<int>("Puzzle", 9999)]
    public override async Task<int> SolvePart2Async(string filename)
    {
        await Task.Delay(1);
        return 1;
    }
}
