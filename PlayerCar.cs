namespace TheAdventure;

public sealed class PlayerCar : Entity
{
    private readonly int _trackLeft;
    private readonly int _trackRight;
    private readonly int _windowHeight;
    private const float NormalSpeed = 360f;
    private const float AcceleratedSpeed = 440f;
    private const float BrakingSpeed = 240f;

    public PlayerCar(int trackLeft, int trackRight, int windowHeight)
        : base(
            x: (trackLeft + trackRight) / 2f - 18f,
            y: windowHeight - 110f,
            width: 36f,
            height: 62f
        )
    {
        _trackLeft = trackLeft;
        _trackRight = trackRight;
        _windowHeight = windowHeight;
    }
    public int Lives{get; private set; } = 3;
    public int Score{ get;private set;}
    public void HandleInput(InputState input,float deltaSeconds)
    {
        var speed=input switch
        {
            { Accelerate: true } => AcceleratedSpeed,
            { Brake: true } => BrakingSpeed,
            _ => NormalSpeed
        };

        if(input.MoveLeft)
        {
            X -= speed * deltaSeconds;
        }
        if(input.MoveRight)
        {
            X += speed * deltaSeconds;
        }

        X = Math.Clamp(X, _trackLeft, _trackRight - Width);
        Y = _windowHeight - 110f;
    }

    public void AddScore(int points)
    {
        if(points < 0)
        {
            throw new GameException("Score points cannot be negative.");
        }

        Score += points;
    }

    public void Hit()
    {
        Lives = Math.Max(0, Lives - 1);
    }

    public override void Update(float deltaSeconds)
    {
    }
}