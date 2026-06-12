namespace TheAdventure;

//Inamic Bunny: 3hp, tank
public sealed class Bunny : Enemy
{
    //viteza: 1,5 tiles/sec * 24 px/tile = 36px/sec
    public const float BunnySpeed = 36f;

    public Bunny(float x, float y, Texture[] frames)
        : base(x, y, hp: 3, speed: BunnySpeed, frames) { }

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
