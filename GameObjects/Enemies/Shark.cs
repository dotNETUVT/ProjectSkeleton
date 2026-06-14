namespace TheAdventure.GameObjects.Enemies;
using TheAdventure.Models;
public sealed class Shark : Enemy
{
    private readonly SpriteSheet _spriteSheet;
    
    public Shark(int x, int y, int width, int height, int speed, SpriteSheet spriteSheet)
    : base(x, y, width, height, speed)
    {
        _spriteSheet = spriteSheet;
        _spriteSheet.ActivateAnimation("Swim");
    }

    public override void Render(GameRenderer renderer)
    {
        _spriteSheet.Render(
            renderer,
            (X + Width / 2, Y + Height / 2),
            Width,
            Height
        );
    }
}