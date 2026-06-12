using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;

//tipuri de arme
public enum WeaponType
{
    Pistol,
    Shotgun,
    Rifle,
}

//jucator: format din mai multe sprite-uri: body, weapon si aim reticle
public sealed class Player
{
    //viteza: 3 tiles/sec 3 * 24 px = 72px/sec
    public const float MoveSpeed = 72f;

    public const float RunningFrameSeconds = 0.15f;

    public const float IFrameSeconds = 1.5f;

    public const float HitboxHalfSize = 6f;

    public const int StartingLives = 3;

    public const float WeaponPickupDurationSeconds = 10f;
    
    private const float ShotgunPellets = 5;
    private const float ShotgunSpreadDegrees = 50f;
    private const int   RiflePierceCount = 2;

    public float X;
    public float Y;
    public int Lives = StartingLives;

    public WeaponType ActiveWeapon { get; private set; } = WeaponType.Pistol;
    public float WeaponTimeRemaining { get; private set; }

    private bool _isMoving;
    private float _animTimer;
    private int _runFrame;

    private float _shootCooldown;
    private float _iFrames;

    public bool IsAlive => Lives > 0;
    public bool IsInvulnerable => _iFrames > 0;

    public Player(float startX, float startY)
    {
        X = startX;
        Y = startY;
    }

    public void Update(float dt, ReadOnlySpan<byte> keyboard)
    {
        float dx = 0, dy = 0;
        if (keyboard[(int)KeyCode.A] > 0) dx -= 1;
        if (keyboard[(int)KeyCode.D] > 0) dx += 1;
        if (keyboard[(int)KeyCode.W] > 0) dy -= 1;
        if (keyboard[(int)KeyCode.S] > 0) dy += 1;

        _isMoving = dx != 0 || dy != 0;

        if (_isMoving)
        {
            //miscare pe diagonala
            var len = MathF.Sqrt(dx * dx + dy * dy);
            dx /= len;
            dy /= len;
            X += dx * MoveSpeed * dt;
            Y += dy * MoveSpeed * dt;

            //limite mapa
            const float minBound = Map.TileSize + HitboxHalfSize;
            const float maxBoundX = Game.ArenaWidth  - Map.TileSize - HitboxHalfSize;
            const float maxBoundY = Game.ArenaHeight - Map.TileSize - HitboxHalfSize;
            if (X < minBound)  X = minBound;
            if (X > maxBoundX) X = maxBoundX;
            if (Y < minBound)  Y = minBound;
            if (Y > maxBoundY) Y = maxBoundY;

            _animTimer += dt;
            if (_animTimer >= RunningFrameSeconds)
            {
                _animTimer = 0;
                _runFrame = 1 - _runFrame;
            }
        }
        else
        {
            _animTimer = 0;
            _runFrame = 0;
        }

        if (_shootCooldown > 0) _shootCooldown -= dt;
        if (_iFrames > 0) _iFrames -= dt;

        //trecerea timpului cu arma pickup
        if (ActiveWeapon != WeaponType.Pistol)
        {
            WeaponTimeRemaining -= dt;
            if (WeaponTimeRemaining <= 0)
            {
                ActiveWeapon = WeaponType.Pistol;
                WeaponTimeRemaining = 0;
                //resetare shooting cooldown la schbimare la pistol
                _shootCooldown = 0;
            }
        }
    }

    //pickup arma, timerul se reseteaza la pickup de aceeasi arma
    public void EquipPickup(WeaponType type)
    {
        ActiveWeapon = type;
        WeaponTimeRemaining = WeaponPickupDurationSeconds;
        //resetare shoot cooldown la pickup
        _shootCooldown = 0;
    }

    public bool TakeHit()
    {
        if (_iFrames > 0 || Lives <= 0) return false;
        Lives--;
        _iFrames = IFrameSeconds;
        return true;
    }

    public void Reset(float x, float y)
    {
        X = x;
        Y = y;
        Lives = StartingLives;
        _iFrames = 0;
        _shootCooldown = 0;
        _isMoving = false;
        _animTimer = 0;
        _runFrame = 0;
        ActiveWeapon = WeaponType.Pistol;
        WeaponTimeRemaining = 0;
    }

    //incercare shooting: 0 daca este cooldown, 1 pentru pistol/rifle, 5 pt shotgun
    public List<Bullet> TryShoot(int cursorX, int cursorY)
    {
        var result = new List<Bullet>();
        if (_shootCooldown > 0) return result;

        var dx = cursorX - X;
        var dy = cursorY - Y;
        var len = MathF.Sqrt(dx * dx + dy * dy);
        if (len < 0.0001f) return result;
        dx /= len;
        dy /= len;

        // aplicare cooldown per weapon
        _shootCooldown = ActiveWeapon switch
        {
            WeaponType.Pistol  => 0.25f,
            WeaponType.Shotgun => 0.5f,
            WeaponType.Rifle   => 0.125f,
            _ => 0.25f,
        };

        //construire lista bullets pe baza armei curentee
        switch (ActiveWeapon)
        {
            case WeaponType.Pistol:
                result.Add(new Bullet(X, Y, dx, dy, speed: 192f, maxRange: float.MaxValue, pierce: 0));
                break;

            case WeaponType.Rifle:
                result.Add(new Bullet(X, Y, dx, dy, speed: 336f, maxRange: float.MaxValue, pierce: RiflePierceCount));
                break;

            case WeaponType.Shotgun:
            {
                //shotgun: imprastiere gloante intr-un con in directia
                // logica/matematica implementata 100% GenAI
                var baseAngle = MathF.Atan2(dy, dx);
                var spreadRad = ShotgunSpreadDegrees * MathF.PI / 180f;
                var stepRad = spreadRad / (ShotgunPellets - 1);
                var startAngle = baseAngle - spreadRad / 2f;

                for (int i = 0; i < ShotgunPellets; i++)
                {
                    var a = startAngle + i * stepRad;
                    var pdx = MathF.Cos(a);
                    var pdy = MathF.Sin(a);
                    result.Add(new Bullet(X, Y, pdx, pdy, speed: 144f, maxRange: float.MaxValue, pierce: 0));
                }
                break;
            }
        }

        return result;
    }

    public unsafe void Draw(Sdl sdl, Renderer* renderer, Textures textures, int cursorX, int cursorY)
    {
        //corp: in timpul miscarii se alterneaza intre 2 sprite-uri
        var bodyTex = _isMoving && _runFrame == 1
            ? textures.PlayerRunning
            : textures.PlayerStationary;
        bool facingLeft = cursorX < X;
        var bodyDst = new Rectangle<int>((int)X - 12, (int)Y - 12, 24, 24);

        //flash in timpul i-frame-urilor
        bool hidden = _iFrames > 0 && (int)(_iFrames * 12f) % 2 == 0;
        if (!hidden)
        {
            sdl.RenderCopyEx(
                renderer,
                bodyTex.Handle,
                (Rectangle<int>*)null,
                &bodyDst,
                0.0,
                (Point*)null,
                facingLeft ? RendererFlip.Horizontal : RendererFlip.None);
        }


        //arma equipped: sta in fata sprite-ului de player
        //logic/matematica implementata 50% cu ajutorul GenAI
        const float gunForwardOffset = 10f;
        const float gunVerticalOffset = 4f;

        var aimDx = cursorX - X;
        var aimDy = cursorY - Y;
        var aimLen = MathF.Sqrt(aimDx * aimDx + aimDy * aimDy);
        if (aimLen > 0.0001f)
        {
            aimDx /= aimLen;
            aimDy /= aimLen;
        }

        var gunX = X + aimDx * gunForwardOffset;
        var gunY = Y + aimDy * gunForwardOffset + gunVerticalOffset;
        var angleDeg = MathF.Atan2(cursorY - Y, cursorX - X) * (180f / MathF.PI);
        var weaponDst = new Rectangle<int>((int)gunX - 12, (int)gunY - 12, 24, 24);

        var weaponTex = ActiveWeapon switch
        {
            WeaponType.Shotgun => textures.Shotgun,
            WeaponType.Rifle   => textures.Rifle,
            _                  => textures.Pistol,
        };

        sdl.RenderCopyEx(
            renderer,
            weaponTex.Handle,
            (Rectangle<int>*)null,
            &weaponDst,
            angleDeg,
            (Point*)null,
            RendererFlip.None);
    }

    //render pentru sprite jucator mort
    public unsafe void DrawDead(Sdl sdl, Renderer* renderer, Textures textures)
    {
        var dst = new Rectangle<int>((int)X - 12, (int)Y - 12, 24, 24);
        sdl.RenderCopy(renderer, textures.PlayerDead.Handle, (Rectangle<int>*)null, &dst);
    }
}
