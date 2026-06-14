namespace TheAdventure;

public sealed class Food : Entity
{
    private readonly Random _random = new();

    public Point Position { get; private set; }

    public Food(Point start)
    {
        Position = start;
    }

    public void Respawn(int columns, int rows, Snake snake)
    {
        var freeCells = new List<Point>();
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                var cell = new Point(x, y);
                if (!snake.Contains(cell))
                {
                    freeCells.Add(cell);
                }
            }
        }

        if (freeCells.Count == 0)
        {
            return; 
        }

        Position = freeCells[_random.Next(freeCells.Count)];
    }

    public override void Draw(GameRenderer renderer)
    {
        renderer.FillCell(Position.X, Position.Y, 220, 40, 40);
    }
}
