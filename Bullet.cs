using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;

//Un singur glont in zbor. Owned de joc in List<Bullet>.
//Pozitia este data de coordonatele native ale arenei. Viteza este in px/sec.
public sealed class Bullet
{
    public float X;
    public float Y;
    public float Vx;
    public float Vy;

    //Prin cati inamici mai poate trece glontul
    public int PierceRemaining;

    //distanta maxima ce o poate parcurge glontul
    public float MaxRangeSquared;

    //pozitia de spawn, folosit pentru calcularea distantei parcurse
    private readonly float _spawnX;
    private readonly float _spawnY;

    //ultimul inamic lovit de glont, pentru a nu lovi acelasi inamic de mai multe ori
    public Enemy? LastHitEnemy;
    
    public bool IsAlive = true;

    public Bullet(float x, float y, float dirX, float dirY, float speed, float maxRange, int pierce)
    {
        X = x;
        Y = y;
        Vx = dirX * speed;
        Vy = dirY * speed;
        _spawnX = x;
        _spawnY = y;
        PierceRemaining = pierce;
        MaxRangeSquared = maxRange >= float.MaxValue ? float.MaxValue : maxRange * maxRange;
    }

    public void Update(float dt)
    {
        X += Vx * dt;
        Y += Vy * dt;

        // despawn la marginea arenei
        if (X < 0 || X > Game.ArenaWidth || Y < 0 || Y > Game.ArenaHeight)
        {
            IsAlive = false;
            return;
        }

        //despawn daca trece de range maxim
        var dxFromSpawn = X - _spawnX;
        var dyFromSpawn = Y - _spawnY;
        if (dxFromSpawn * dxFromSpawn + dyFromSpawn * dyFromSpawn >= MaxRangeSquared)
        {
            IsAlive = false;
        }
    }

    public unsafe void Draw(Sdl sdl, Renderer* renderer, Textures textures)
    {
        //rotire glont in functie de unghiu de tragere
        var angleDeg = MathF.Atan2(Vy, Vx) * (180f / MathF.PI);

        var dst = new Rectangle<int>((int)X - 12, (int)Y - 12, 24, 24);

        sdl.RenderCopyEx(
            renderer,
            textures.FlyingBullet.Handle,
            (Rectangle<int>*)null,
            &dst,
            angleDeg,
            (Point*)null,
            RendererFlip.None);
    }
}
