namespace SnakeGame;
using System.Linq;

class Game
{
    public const int grid_size =25; //board delimitations 30x30 cells, 800px with 40px per cell

    public const int cell_pixels = 40;
    private readonly LinkedList<Cell> _snake = new(); //snake body can add-head remove-tail each move
    private Direction _direction = Direction.Right;
    public IEnumerable<Cell> Snake => _snake; //used IEnumerable so we can loop without addig and removing
    public Direction current_direction => _direction;
    public Game() //starting with one cell snake in the middle of the board, spawn food, and saves highscore
    {
        int mid = grid_size / 2;
        _snake.AddFirst(new Cell(mid, mid));
        place_food();

        try
        {
            high_score = _scores.Load();
        }
        catch (high_score_exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    private Cell next_cell(Cell head) => current_direction switch //work out the cell the head moves into
    {
        Direction.Up => new Cell(head.X, head.Y - 1), //Y grow downward
        Direction.Down => new Cell(head.X, head.Y + 1),
        Direction.Left => new Cell(head.X - 1, head.Y),
        Direction.Right => new Cell(head.X + 1, head.Y),
        _ => head
    };
    public void update() //move one step and add a new head, drop the tail, and checks for death
    {
        if (game_over) return;
        Cell head = _snake.First!.Value;
        Cell next = next_cell(head);
        if(hits_self(next) || hits_wall(next))
        {
            end_game();
            return;
        }
        _snake.AddFirst(next);
        if(next == food)
        {
            score++;
            place_food();
        }
        else
        {
            _snake.RemoveLast();
        }
    }
    public void change_direction(Direction newDirection)
    { //here we ignore reversals because the snake can't do a 180
        if (newDirection == opposite(current_direction)) return;
        _direction = newDirection;
    }
    private static Direction opposite(Direction d) => d switch
    {//it is used to block instant reversals
        Direction.Up => Direction.Down,
        Direction.Down => Direction.Up,
        Direction.Left => Direction.Right,
        Direction.Right => Direction.Left,
        _ => d
    };
    public bool game_over {get; private set;}
    private const int border = 1; //making the border 1 cell less so it maches with the background
    private static bool hits_wall(Cell c) => c.X < border || c.X >= grid_size - border || c.Y < border || c.Y >= grid_size - border;
    private bool hits_self(Cell c) => _snake.Any(segment => segment == c);
    private Cell food;
    private readonly Random _random = new();
    public int score{get; private set;}
    public Cell Food => food;
    private void place_food()//puts the food on a random cell and if u cannot put more the player wins
    {
        var free_cells = (
            from x in Enumerable.Range(border, grid_size - 2 * border)
            from y in Enumerable.Range(border, grid_size - 2 * border)
            let cell = new Cell(x, y)
            where !_snake.Contains(cell) select cell).ToList();
        if (free_cells.Count == 0)
        {
            end_game(); //if the board is full you win
            return;
        }
        food = free_cells[_random.Next(free_cells.Count)];
    }
    private readonly high_score_store _scores = new("highscore.txt");
    public int high_score{get; private set;}
    private void end_game()//ends the game saves the score
    {
        game_over = true;
        if (score > high_score)
        {
            high_score = score;
            try
            {
                _scores.save(high_score);
            }
            catch (high_score_exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        Console.WriteLine($"game over!!! score: {score}  high score: {high_score}");
    }
}