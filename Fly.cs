namespace TheAdventure;

//Inamic Fly: rapid, pathing in zigzag
public sealed class Fly : Enemy
{
    // Spec §6: 3.5 tiles/sec * 24 px/tile = 84 px/sec.
    //viteza 3.5 tiles/sec * 24 px/tile = 84 px/sec
    public const float FlySpeed = 84f;

    //cat de des schimba directia de mers
    private const float DirectionPickIntervalSeconds = 0.4f;

    // jitter 
    private const float JitterRadians = MathF.PI / 4f;

    private readonly Random _rng;

    private float _dirX;
    private float _dirY;
    private float _pickTimer;

    public Fly(float x, float y, Texture[] frames, Random rng)
        : base(x, y, hp: 1, speed: FlySpeed, frames)
    {
        _rng = rng;
        _pickTimer = DirectionPickIntervalSeconds;
    }

    //ideea mea in legatura cu pathingul de zigzag, dar matematica/logica implementa de GenAI
    //Metoda implementata cu ajutorul GenAI
    protected override void UpdateMovement(float dt, Player player)
    {
        _pickTimer += dt;
        if (_pickTimer >= DirectionPickIntervalSeconds)
        {
            _pickTimer = 0;

            // Base angle = direction from fly to player.
            var baseAngle = MathF.Atan2(player.Y - Y, player.X - X);

            // Add a random offset in [-JitterRadians, +JitterRadians].
            var jitter = ((float)_rng.NextDouble() * 2f - 1f) * JitterRadians;
            var angle = baseAngle + jitter;

            _dirX = MathF.Cos(angle);
            _dirY = MathF.Sin(angle);
        }

        X += _dirX * Speed * dt;
        Y += _dirY * Speed * dt;
    }
}
