namespace TheAdventure;

// Inamic Blob: viteza medie, 2hp
public sealed class Blob : Enemy
{
    //viteza: 2.5 tiles/sec * 24 px/tile = 60px/sec
    public const float BlobSpeed = 60f;

    public Blob(float x, float y, Texture[] frames)
        : base(x, y, hp: 2, speed: BlobSpeed, frames) { }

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
