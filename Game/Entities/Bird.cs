using TheAdventure.Game.Rendering;

namespace TheAdventure.Game.Entities;

public sealed class Bird : GameEntity
{
    private float _velocityY;
    private float _flapAnimT;
    public float Rotation { get; private set; }

    public int Size { get; }

    public Bird(float x, float y, int size)
        : base(x, y)
    {
        Size = size;
    }

    public AabbBox Bounds => new(X - Size / 2f, Y - Size / 2f, Size, Size);

    public void Flap()
    {
        _velocityY = GameConfig.FlapImpulse;
        _flapAnimT = 0f;
    }

    public void ApplyGravityOnly(float deltaSeconds)
    {
        _velocityY += GameConfig.Gravity * deltaSeconds * 0.4f;
        Y += _velocityY * deltaSeconds;
    }

    public void Reset(float x, float y)
    {
        X = x;
        Y = y;
        _velocityY = 0f;
        Rotation = 0f;
        _flapAnimT = 0f;
        IsAlive = true;
    }

    protected override void OnUpdate(float deltaSeconds)
    {
        _velocityY += GameConfig.Gravity * deltaSeconds;
        if (_velocityY > GameConfig.MaxFallSpeed)
        {
            _velocityY = GameConfig.MaxFallSpeed;
        }
        Y += _velocityY * deltaSeconds;

        Rotation = _velocityY switch
        {
            < 0f => -0.4f,
            > 600f => 1.1f,
            _ => Math.Clamp(_velocityY / 600f, -0.4f, 1.1f),
        };

        _flapAnimT += deltaSeconds;
    }

    public bool IsBelowGround(int groundY) => Y + Size / 2f >= groundY;

    public bool IsAboveCeiling() => Y - Size / 2f <= 0f;

    // AI-generated
    protected override void OnRender(Renderer renderer)
    {
        int half = Size / 2;
        int left = (int)X - half;
        int top = (int)Y - half;

        // body
        renderer.FillRect(left + 4, top + 6, Size - 8, Size - 12, RgbColor.BirdBody);
        // belly
        renderer.FillRect(left + 6, top + Size / 2, Size - 12, Size / 2 - 4, RgbColor.BirdBelly);
        // outline
        renderer.DrawRectOutline(left + 4, top + 6, Size - 8, Size - 12, RgbColor.BirdOutline, 2);

        // wing - flaps based on time
        int wingPhase = (int)((_flapAnimT * 12f) % 3f);
        int wingY = wingPhase switch
        {
            0 => top + Size / 2 - 2,
            1 => top + Size / 2,
            _ => top + Size / 2 + 2,
        };
        renderer.FillRect(left + 4, wingY, Size / 2 - 2, 6, RgbColor.BirdBelly);
        renderer.DrawRectOutline(left + 4, wingY, Size / 2 - 2, 6, RgbColor.BirdOutline);

        // eye
        int eyeX = left + Size - 12;
        int eyeY = top + 8;
        renderer.FillRect(eyeX, eyeY, 8, 8, RgbColor.BirdEye);
        renderer.DrawRectOutline(eyeX, eyeY, 8, 8, RgbColor.BirdOutline);
        renderer.FillRect(eyeX + 4, eyeY + 2, 3, 4, RgbColor.BirdPupil);

        // beak
        int beakX = left + Size - 4;
        int beakY = top + Size / 2 - 2;
        renderer.FillRect(beakX, beakY, 8, 6, RgbColor.BirdBeak);
        renderer.DrawRectOutline(beakX, beakY, 8, 6, RgbColor.BirdOutline);
    }
}
//end of AI-generated