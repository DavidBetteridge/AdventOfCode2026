using System.Diagnostics;

namespace AdventOfCode2026.Day10;

public class Solution10 : BaseSolution<long>
{
    [TestCase<long>("Sample", 48384), TestCase<long>("Puzzle", 69670379520)]
    public override async Task<long> SolvePart1Async(string filename)
    {
        var lines = await File.ReadAllLinesAsync(filename);
        var minimumInstructions = new List<long>();
        var gridStart = 0;
        var lineNumber = 0;
        foreach (var line in lines)
        {
            if (line == "")
            {
                var grid = lines[gridStart..lineNumber];
                minimumInstructions.Add(SolveGrid(grid));
                gridStart = lineNumber + 1;
            }

            lineNumber++;
        }
        
        var finalGrid = lines[gridStart..lineNumber];
        minimumInstructions.Add(SolveGrid(finalGrid));
        
        return minimumInstructions.Aggregate(1L, (current, val) => current * val);
    }

    private long SolveGrid(string[] grid)
    {
        // Find all the robots @
        var totalMoves = 0L;
        foreach (var (rowNumber, line) in grid.Index())
        {
            foreach (var (colNumber, cell) in line.Index())
            {
                if (cell == '@')
                {
                    totalMoves += FindShortestPath(grid, colNumber, rowNumber);
                }
            }
        }

        return totalMoves;
    }

    private long FindShortestPath(string[] grid, int colNumber, int rowNumber)
    {
        var height = grid.Length;
        var width = grid[0].Length;
        
        var distances = new Dictionary<int, long>();
        for (var i = 0; i < height*width; i++)
            distances[i] = int.MaxValue;

        distances[(rowNumber*width)+colNumber] = 0;

        var pq = new PriorityQueue<int, long>();
        pq.Enqueue((rowNumber*width)+colNumber, 0);
        
        while (pq.Count > 0)
        {
            var current = pq.Dequeue();

            var x = current % width;
            var y = (current - x) / width;
            var availableMoves = FindAvailableMoves(grid, x, y, width, height);
            foreach (var neighbor in availableMoves)
            {
                var newDistance = distances[current] + 1;

                if (newDistance < distances[neighbor])
                {
                    distances[neighbor] = newDistance;
                    pq.Enqueue(neighbor, newDistance);
                }
            }
        }

        
        var shortestMove = long.MaxValue;
        foreach (var (r, line) in grid.Index())
        {
            foreach (var (c, cell) in line.Index())
            {
                if (cell == 'S')
                {
                    shortestMove = Math.Min(shortestMove, distances[(r * width) + c]);
                }
            }
        }
        
        return shortestMove;
    }

    private IEnumerable<int> FindAvailableMoves(string[] grid, int x, int y, int width, int height)
    {
        if (y >= 0 && grid[y - 1][x] != '#') yield return ((y - 1) * width) + x;
        if (x >= 0 && grid[y][x-1] != '#') yield return (y * width) + (x-1);
        if (y < (height - 1) && grid[y + 1][x] != '#') yield return ((y + 1) * width) + x;
        if (x < (width - 1) && grid[y][x+1] != '#') yield return (y * width) + (x+1);
    }


    [TestCase<long>("Sample2", 21), TestCase<long>("Sample3", 16), TestCase<long>("Sample4", 34), TestCase<long>("Puzzle", 9999)]
    public override async Task<long> SolvePart2Async(string filename)
    {
        var lines = await File.ReadAllLinesAsync(filename);
        var minimumInstructions = new List<long>();
        var gridStart = 0;
        var lineNumber = 0;
        foreach (var line in lines)
        {
            if (line == "")
            {
                var grid = lines[gridStart..lineNumber];
                minimumInstructions.Add(SolveGridPart2(grid));
                gridStart = lineNumber + 1;
            }

            lineNumber++;
        }
        
        var finalGrid = lines[gridStart..lineNumber];
        minimumInstructions.Add(SolveGridPart2(finalGrid));
        
        return minimumInstructions.Aggregate(1L, (current, val) => current * val);
        
        // 51186401280 is too high
    }
    
    private long SolveGridPart2(string[] grid)
    {
        long height = grid.Length;
        long width = grid[0].Length;

        
        // Find all the robots @
        var startLocations = new List<long>();
        foreach (var (rowNumber, line) in grid.Index())
        {
            foreach (var (colNumber, cell) in line.Index())
            {
                if (cell == '@')
                    startLocations.Add((rowNumber * width) + colNumber);
            }
        }

        var seen = new HashSet<string>();
        var q = new Queue<State>();
        q.Enqueue(new State { NumberOfSteps = 0, Robots = startLocations});
        seen.Add(string.Join('-', startLocations));
        
        while (q.Count > 0)
        {
            var currentState = q.Dequeue();

            foreach (var (xOff, yOff) in new [] {(-1,0),(1,0),(0,-1),(0,1)})
            {
                var newRobots = currentState.Robots.Select(robot =>
                {
                    var x = (int) (robot % width);
                    var y = (int) ((robot - x) / width);

                    var newX = x + yOff;
                    var newY = y + xOff;

                    if (grid[newY][newX] != '#')
                        return (newY * width) + newX;
                    else
                        return robot;
                }).ToList();
                
                var stateKey = string.Join('$', newRobots);

                if (seen.Add(stateKey))
                {
                    // Are all the robots home?
                    if (newRobots.All(robot =>
                        {
                            var x = (int)(robot % width);
                            var y = (robot - x) / width;

                            return grid[y][x] == 'S';
                        }))
                    {
                        Console.WriteLine("");
                        Console.WriteLine(currentState.NumberOfSteps + 1);
                        return currentState.NumberOfSteps + 1;
                    }

                    q.Enqueue(new State { NumberOfSteps = currentState.NumberOfSteps + 1, Robots = newRobots });
                }
            }
        }
        
        
        return 0;
    }

    private record struct State
    {
        public required long NumberOfSteps { get; set; }
        public required List<long> Robots { get; set; }
    }
    
}
