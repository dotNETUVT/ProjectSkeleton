using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;


// Arma picata de la inamici, asteapta 5 sec si se despawneaza
public sealed class Pickup
{
    public const float LifetimeSeconds = 5.0f;
    public const float FlashThresholdSeconds = 1.5f;
    public const int HitboxHalfSize = 10;

    public float X;
    public float Y;
    public WeaponType Type;
    public bool IsAlive = true;

    private float _timeLeft = LifetimeSeconds;

    public Pickup(float x, float y, WeaponType type)
    {
        X = x;
        Y = y;
        Type = type;
    }

    public void Update(float dt)
    {
        _timeLeft -= dt;
        if (_timeLeft <= 0)
        {
            IsAlive = false;
        }
    }

    //folosit la pickup, true daca hitboxul jucatorului e peste armei
    public bool OverlapsPlayer(Player player)
    {
        return MathF.Abs(player.X - X) <= HitboxHalfSize + Player.HitboxHalfSize
            && MathF.Abs(player.Y - Y) <= HitboxHalfSize + Player.HitboxHalfSize;
    }

    public unsafe void Draw(Sdl sdl, Renderer* renderer, Textures textures)
    {
        //flash pentru 1.5 secunde inainte sa se despawneze
        if (_timeLeft < FlashThresholdSeconds)
        {
            bool hidden = (int)(_timeLeft * 12f) % 2 == 0;
            if (hidden) return;
        }

        var tex = Type switch
        {
            WeaponType.Shotgun => textures.Shotgun,
            WeaponType.Rifle   => textures.Rifle,
            _                  => textures.Pistol,
        };

        var dst = new Rectangle<int>((int)X - 12, (int)Y - 12, 24, 24);
        sdl.RenderCopy(renderer, tex.Handle, (Rectangle<int>*)null, &dst);
    }
}
