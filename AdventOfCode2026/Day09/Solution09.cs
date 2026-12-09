namespace AdventOfCode2026.Day09;

public class Solution09 : BaseSolution<long>
{
    [TestCase<long>("Sample2", 50104), TestCase<long>("Sample", 290521), TestCase<long>("Puzzle", 8001818878)]
    public override async Task<long> SolvePart1Async(string filename)
    {
        var grid = (await File.ReadAllLinesAsync(filename)).Select(s => s.ToCharArray()).ToList();
        var width = grid[0].Length;
        var height = grid.Count;

        ApplyEasySolves(width, height, grid);

        var total = ScoreGrid(height, width, grid);
        return total;
    }

    private void ApplyEasySolves(int width, int height, List<char[]> grid)
    {
        var progress = true;
        while (progress)
        {
            // Display(grid);

            progress = false;

            for (var col = 0; col < width; col++)
            {
                for (var row = 0; row < height; row++)
                {
                    var possibleMoves = DeterminePossibleMoves(width, height, grid, row, col);
                    if (possibleMoves.Count == 1)
                    {
                        grid[row][col] = possibleMoves[0];
                        progress = true;
                    }
                }
            }

        }
    }

    private List<char> DeterminePossibleMoves(int width, int height, List<char[]> grid, int row, int col, bool includePossibleMoves=false)
    {
        var possibleMoves = new List<char>();
        if (grid[row][col] == '.')
        {
            var up = Query(grid, width, height, col, row, 0,-1);
            var down = Query(grid, width, height, col, row, 0,1);;
            var left = Query(grid, width, height, col, row, -1, 0);
            var right = Query(grid, width, height, col, row, +1, 0);

            // Can only go down/right => F
            if ((up == CellState.Blocked && left == CellState.Blocked) || (down == CellState.Must && right == CellState.Must))
                possibleMoves.Add('F');

            if (includePossibleMoves && up != CellState.Must && left != CellState.Must && down != CellState.Blocked && right != CellState.Blocked)
                possibleMoves.Add('F');
            
            // Can only go left/down => 7
            if ((up == CellState.Blocked && right == CellState.Blocked) || (down == CellState.Must && left == CellState.Must))
                possibleMoves.Add('7');

            if (includePossibleMoves && up != CellState.Must && right != CellState.Must && down != CellState.Blocked && left != CellState.Blocked)
                possibleMoves.Add('7');
            
            
            // Can only go left/up => J
            if ((down == CellState.Blocked && right == CellState.Blocked) || (up == CellState.Must && left == CellState.Must))
                possibleMoves.Add('J');
            
            if (includePossibleMoves && down != CellState.Must && right != CellState.Must && up != CellState.Blocked && left != CellState.Blocked)
                possibleMoves.Add('J');
                        
            // Can only go right/up => J
            if ((down == CellState.Blocked && left == CellState.Blocked) || (up == CellState.Must && right == CellState.Must))
                possibleMoves.Add('L');

            if (includePossibleMoves && down != CellState.Must && left != CellState.Must && up != CellState.Blocked && right != CellState.Blocked)
                possibleMoves.Add('L');
            
            // Must go left/right => -
            if ((down == CellState.Blocked && up == CellState.Blocked) || (left == CellState.Must && right == CellState.Must))
                possibleMoves.Add('-');
                        
            if (includePossibleMoves && down != CellState.Must && up != CellState.Must && left != CellState.Blocked && right != CellState.Blocked)
                possibleMoves.Add('-');
            
            
            // Must go up/down => -
            if ((left == CellState.Blocked && right == CellState.Blocked) || (up == CellState.Must && down == CellState.Must))
                possibleMoves.Add('|');
            
            if (includePossibleMoves && left != CellState.Must && right != CellState.Must && up != CellState.Blocked && down != CellState.Blocked)
                possibleMoves.Add('|');
                        
        }

        return possibleMoves;
    }

    private static long ScoreGrid(int height, int width, List<char[]> grid)
    {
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
    }


    // What is around currentCol, currentCol
    CellState Query(List<char[]> grid, int width, int height, int currentCol, int currentRow, int xOff, int yOff)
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

    void Display(List<char[]> grid)
    {
        var width = grid[0].Length;
        var height = grid.Count;
        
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
    
    private enum CellState
    {
        Blocked = 0,
        Empty = 1,
        Must = 2,
        Unknown = 999
    }
   
    
    [TestCase<long>("Sample", 662985), TestCase<long>("Puzzle", 9999)]
    public override async Task<long> SolvePart2Async(string filename)
    {
        var grid = (await File.ReadAllLinesAsync(filename)).Select(s => s.ToCharArray()).ToList();
        var width = grid[0].Length;
        var height = grid.Count;

        ApplyEasySolves(width, height, grid);
        Display(grid);

        var gaps = 0;
        for (var col = 0; col < width; col++)
        {
            for (var row = 0; row < height; row++)
            {
                if (grid[row][col] == '.')
                    gaps++;
            }
        }

        var total = TryToSolve(width, height, grid, gaps);
        
        
        return total;
    }

    private long TryToSolve(int width, int height, List<char[]> grid, int gaps)
    {
        if (gaps == 0)
        {
            Display(grid);
            return ScoreGrid(height, width, grid);
        }

        for (var col = 0; col < width; col++)
        {
            for (var row = 0; row < height; row++)
            {
                if (grid[row][col] == '.')
                {
                    var possibleMoves = DeterminePossibleMoves(width, height, grid, row, col, includePossibleMoves: true);
                    foreach (var possibleMove in possibleMoves)
                    {
                        grid[row][col] = possibleMove;
                        if (!SmallLoop(grid,row,col))
                        {
                            var score = TryToSolve(width, height, grid, gaps - 1);
                            if (score != 0) return score;
                        }
                    }
                    grid[row][col] = '.';
                }
            }
        }

        return 0; //No solution from here
    }

    private bool SmallLoop(List<char[]> grid, int row, int col)
    {
        // Starting from row, col can you reach everywhere in the grid before returning to row,col
        var width = grid[0].Length;
        var height = grid.Count;

        var steps = 0;
        var (nextRow, nextCol, prevRow, prevCol) = Step(grid, row, col, -1, -1);
        while (nextRow != row || nextCol != col)
        {
            if (grid[nextRow][nextCol] == '.') return false;
            steps++;
            
            (nextRow, nextCol, prevRow, prevCol) = Step(grid, nextRow, nextCol, prevRow, prevCol);
        }

        Display(grid);
        
        return steps < (width * height);

    }

    private (int nextRow, int nextCol, int prevRow, int prevCol) Step(List<char[]> grid, int currentRow, int currentCol, int prevRow, int prevCol)
    {
        var move = grid[currentRow][currentCol];

        if (move == '|')
        {
            if (currentRow > prevRow)
                return (currentRow + 1, currentCol, currentRow, currentCol);
            else
                return (currentRow - 1, currentCol, currentRow, currentCol);
        }
        
        if (move == '-')
        {
            if (currentCol > prevCol)
                return (currentRow, currentCol+ 1, currentRow, currentCol);
            else
                return (currentRow, currentCol- 1, currentRow, currentCol);
        }
        
        if (move == 'F')
        {
            if (currentCol < prevCol)
                return (currentRow+1, currentCol, currentRow, currentCol);
            else
                return (currentRow, currentCol+ 1, currentRow, currentCol);
        }
    
        if (move == '7')
        {
            if (currentCol > prevCol)
                return (currentRow+1, currentCol, currentRow, currentCol);
            else
                return (currentRow, currentCol- 1, currentRow, currentCol);
        }
        
        if (move == 'L')
        {
            if (currentCol < prevCol)
                return (currentRow-1, currentCol, currentRow, currentCol);
            else
                return (currentRow, currentCol+ 1, currentRow, currentCol);
        }
        
        if (move == 'J')
        {
            if (currentCol > prevCol)
                return (currentRow+1, currentCol, currentRow, currentCol);
            else
                return (currentRow, currentCol- 1, currentRow, currentCol);
        }
        
        return (currentRow, currentCol, currentRow, currentCol);
    }
}
