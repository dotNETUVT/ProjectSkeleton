namespace TheAdventure;

//Inamic Slug: incet, 1hp
public sealed class Slug : Enemy
{
    //viteza 1.5 tiles/sec * 24px/tile = 36px/sec
    public const float ChaseSpeed = 36f;

    public Slug(float x, float y, Texture[] frames)
        : base(x, y, hp: 1, speed: ChaseSpeed, frames) { }

    protected override void UpdateMovement(float dt, Player player)
    {
        var dx = player.X - X;
        var dy = player.Y - Y;
        var len = MathF.Sqrt(dx * dx + dy * dy);
        if (len < 0.0001f) return;
        dx /= len;
        dy /= len;

        X += dx * Speed * dt;
        Y += dy * Speed * dt;
    }
}
