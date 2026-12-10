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
            var states = new Dictionary<Direction, CellState>
            {
                [Direction.Up] = Query(grid, width, height, col, row, Direction.Up),
                [Direction.Down] = Query(grid, width, height, col, row, Direction.Down),
                [Direction.Left] = Query(grid, width, height, col, row, Direction.Left),
                [Direction.Right] = Query(grid, width, height, col, row, Direction.Right)
            };

            foreach (var piece in new[] { 'F','|','-','L','J','7' })
            {
                var musts = DirectionsForPiece(piece);
                var blocks = BlocksForPiece(piece);

                // If all musts are true
                if (musts.All(direction => states[direction] == CellState.Must) &&
                    blocks.All(direction => states[direction] != CellState.Must))
                    possibleMoves.Add(piece);

                // If all blocks are block
                else if (musts.All(direction => states[direction] != CellState.Blocked) &&
                         blocks.All(direction => states[direction] == CellState.Blocked))
                    possibleMoves.Add(piece);

                // Musts are possible and others are blocked
                else if (includePossibleMoves &&
                         musts.All(direction => states[direction] != CellState.Blocked) &&
                         blocks.All(direction => states[direction] != CellState.Must))
                    possibleMoves.Add(piece);
            }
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
    private CellState Query(List<char[]> grid, int width, int height, int currentCol, int currentRow, Direction direction)
    {
        var (col, row) = MoveInDirection(direction, currentCol, currentRow);
        
        if (col < 0 || row < 0 || col >= width || row >= height) return CellState.Blocked;
        if (grid[row][col] == '.') return CellState.Empty;
        if (grid[row][col] == '#') return CellState.Blocked;

        if (DirectionsForPiece(grid[row][col]).Contains(InverseDirection(direction))) return CellState.Must;
        if (BlocksForPiece(grid[row][col]).Contains(InverseDirection(direction))) return CellState.Blocked;
            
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

    private enum Direction
    {
        Up,
        Down,
        Left,
        Right,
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
        if (gaps <= 1 && IsPossibleSolution(grid,0,0))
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
                        if (IsPossibleSolution(grid,row,col))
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

    private bool IsPossibleSolution(List<char[]> grid, int row, int col)
    {
        // Starting from row, col can you reach everywhere in the grid before returning to row,col
        var width = grid[0].Length;
        var height = grid.Count;

        var seen = new HashSet<long>();
        seen.Add(col + (row * 1000));
        
        var directions = DirectionsForPiece(grid[row][col]);
        var currentDirection = directions.First();
        var (nextCol, nextRow) = MoveInDirection(currentDirection, col, row);
        
        while (nextRow != row || nextCol != col)
        {
            if (grid[nextRow][nextCol] == '.') return true;  // Not yet complete so could be ok
            
            if (!seen.Add(nextCol + (nextRow * 1000))) return false; //Gone into a loop so cannot be valid
            
            directions = DirectionsForPiece(grid[nextRow][nextCol]);
            currentDirection = directions.First(d => d != InverseDirection(currentDirection));
            (nextCol, nextRow) = MoveInDirection(currentDirection, nextCol, nextRow);
        }

        if (seen.Count == width * height)
        {
            Display(grid);
            Console.ReadKey(false);
        }


        return seen.Count == (width * height); // Loop size is correct

    }

    private static List<Direction> DirectionsForPiece(char piece)
    {
        return piece switch
        {
            '|' => [Direction.Up, Direction.Down],
            '-' => [Direction.Left, Direction.Right],
            'F' => [Direction.Down, Direction.Right],
            '7' => [Direction.Down, Direction.Left],
            'L' => [Direction.Up, Direction.Right],
            'J' => [Direction.Up, Direction.Left],
            _ => []
        };
    }

    private static List<Direction> BlocksForPiece(char piece)
    {
        return piece switch
        {
            '|' => [Direction.Left, Direction.Right],
            '-' => [Direction.Down, Direction.Up],
            'F' => [Direction.Up, Direction.Left],
            '7' => [Direction.Up, Direction.Right],
            'L' => [Direction.Down, Direction.Left],
            'J' => [Direction.Down, Direction.Right],
            _ => []
        };
    }
    
    private static (int column, int row) MoveInDirection(Direction direction, int column, int row)
    {
        return direction switch
        {
            Direction.Down => (column, row + 1),
            Direction.Up => (column, row - 1),
            Direction.Left => (column -1, row),
            Direction.Right => (column + 1, row),
            _ => (column, row)
        };
    }
    
    private static Direction InverseDirection(Direction direction)
    {
        return direction switch
        {
            Direction.Down => Direction.Up,
            Direction.Up => Direction.Down,
            Direction.Left => Direction.Right,
            Direction.Right => Direction.Left,
            _ => direction
        };
    }
    
}
