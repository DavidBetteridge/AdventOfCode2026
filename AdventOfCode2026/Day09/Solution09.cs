namespace AdventOfCode2026.Day09;

public class Solution09 : BaseSolution<long>
{
    [TestCase<long>("Sample2", 50104), TestCase<long>("Sample", 290521), TestCase<long>("Puzzle", 8001818878)]
    public override async Task<long> SolvePart1Async(string filename)
    {

        var grid = (await File.ReadAllLinesAsync(filename)).Select(s => s.ToCharArray()).ToList();
        var width = grid[0].Length;
        var height = grid.Count;

        var progress = true;
        while (progress)
        {
            Display();

            progress = false;

            for (var col = 0; col < width; col++)
            {
                for (var row = 0; row < height; row++)
                {
                    if (grid[row][col] == '.')
                    {
                        var up = Query(col, row, 0,-1);
                        var down = Query(col, row, 0,1);;
                        var left = Query(col, row, -1, 0);
                        var right = Query(col, row, +1, 0);

                        // Can only go down/right => F
                        if ((up == CellState.Blocked && left == CellState.Blocked) || (down == CellState.Must && right == CellState.Must))
                        {
                            grid[row][col] = 'F';
                            progress = true;
                        }

                        // Can only go left/down => 7
                        if ((up == CellState.Blocked && right == CellState.Blocked) || (down == CellState.Must && left == CellState.Must))
                        {
                            grid[row][col] = '7';
                            progress = true;
                        }

                        // Can only go left/up => J
                        if ((down == CellState.Blocked && right == CellState.Blocked) || (up == CellState.Must && left == CellState.Must))
                        {
                            grid[row][col] = 'J';
                            progress = true;
                        }
                        
                        // Can only go right/up => J
                        if ((down == CellState.Blocked && left == CellState.Blocked) || (up == CellState.Must && right == CellState.Must))
                        {
                            grid[row][col] = 'L';
                            progress = true;
                        }

                        // Must go left/right => -
                        if ((down == CellState.Blocked && up == CellState.Blocked) || (left == CellState.Must && right == CellState.Must))
                        {
                            grid[row][col] = '-';
                            progress = true;
                        }
                        
                        // Must go up/down => -
                        if ((left == CellState.Blocked && right == CellState.Blocked) || (up == CellState.Must && down == CellState.Must))
                        {
                            grid[row][col] = '|';
                            progress = true;
                        }
                        
                    }
                }
            }

        }

        var total = 0L;
        for (var row = 0; row < height; row++)
        {
            for (var col = 0; col < width; col++)
            {
                var baseScore = grid[row][col] switch
                {
                    '|' => 2,
                    '-' => 3,
                    'F' => 5,
                    '7' => 7,
                    'L' => 11,
                    'J' => 13,
                    _ => 0
                };
                total += baseScore * ((row + 1) + (col * 1000));
            }
        }
        
        return total;
        
        // What is around currentCol, currentCol
        CellState Query(int currentCol, int currentRow, int xOff, int yOff)
        {
            var col = currentCol + xOff;
            var row = currentRow + yOff;
            
            if (col < 0 || row < 0) return CellState.Blocked;
            if (col >= width || row >= height) return CellState.Blocked;
            if (grid[row][col] == '.') return CellState.Empty;
            if (grid[row][col] == '#') return CellState.Blocked;

            if (xOff == -1)
            {
                //Looking to the left
                if (grid[row][col] is '-' or 'F' or 'L') return CellState.Must;
                if (grid[row][col] is '|' or '7' or 'J') return CellState.Blocked;
            }
            
            if (xOff == 1)
            {
                //Looking to the right
                if (grid[row][col] is '-' or '7' or 'J') return CellState.Must;
                if (grid[row][col] is '|' or 'F' or 'L') return CellState.Blocked;
            }
            
            if (yOff == -1)
            {
                //Looking up
                if (grid[row][col] is '|' or 'F' or '7') return CellState.Must;
                if (grid[row][col] is '-' or 'L' or 'J') return CellState.Blocked;
            }
            
            if (yOff == 1)
            {
                //Looking down
                if (grid[row][col] is '|' or 'L' or 'J') return CellState.Must;
                if (grid[row][col] is '-' or 'F' or '7') return CellState.Blocked;
            }
            
            return CellState.Unknown;
        }

        void Display()
        {
            Console.WriteLine();
            for (var row = 0; row < height; row++)
            {
                for (var col = 0; col < width; col++)
                {
                    Console.Write(grid[row][col]);
                }

                Console.WriteLine();
            }
        }
    }


    private enum CellState
    {
        Blocked = 0,
        Empty = 1,
        Must = 2,
        Unknown = 999
    }
   
    
    [TestCase<long>("Sample2", 9999), TestCase<long>("Puzzle", 9999)]
    public override async Task<long> SolvePart2Async(string filename)
    {
        await Task.Delay(1);
        return 1;
    }
}
