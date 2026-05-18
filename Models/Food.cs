namespace TheAdventure.Models;

public class Food : GameEntity
{
    private readonly int _textureId;

    public Food(GridPosition position, int textureId)
        : base(position)
    {
        _textureId = textureId;
    }

    public override void Render(GameRenderer renderer, GameBoard board)
    {
        var pixel = board.ToPixel(Position);

        double scale = 1.1;
        int size = (int)(board.CellSize * scale);
        int extraSpace = board.CellSize - size;
        int drawX = pixel.X + extraSpace / 2;
        int drawY = pixel.Y + extraSpace / 2;

        renderer.DrawTexture(_textureId, drawX, drawY, size, size);
    }
}