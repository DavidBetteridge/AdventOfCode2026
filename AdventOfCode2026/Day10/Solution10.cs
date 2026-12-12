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


    [TestCase<long>("Sample2", 9999), TestCase<long>("Puzzle", 9999)]
    public override async Task<long> SolvePart2Async(string filename)
    {
        await Task.Delay(1);
        return 1;
    }
}
