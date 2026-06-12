using Silk.NET.SDL;

namespace TheAdventure;

//Contine toate PNG necesare la startup. fiecare field = un sprite.
public sealed class Textures : IDisposable
{
    public Texture PlayerStationary { get; }
    public Texture PlayerRunning { get; }
    public Texture PlayerDead { get; }
    public Texture Pistol { get; }
    public Texture Shotgun { get; }
    public Texture Rifle { get; }
    public Texture AimReticle { get; }
    public Texture FlyingBullet { get; }

    // 4 frame-uri de animatie per inamic, indexate 0...3
    public Texture[] SlugFrames { get; }
    public Texture[] FlyFrames { get; }
    public Texture[] BlobFrames { get; }
    public Texture[] BunnyFrames { get; }

    //sprite-uri pt tile-urile mapei
    public Texture[] MapFillings { get; }
    public Texture[] MapSideLefts { get; }
    public Texture[] MapSideRights { get; }

    //sprite-uri din project root
    public unsafe Textures(Sdl sdl, Renderer* renderer)
    {
        string root = Path.Combine(AppContext.BaseDirectory, "assets", "sprites");
        PlayerStationary = new Texture(sdl, renderer, Path.Combine(root, "player", "stationary.png"));
        PlayerRunning    = new Texture(sdl, renderer, Path.Combine(root, "player", "running.png"));
        PlayerDead       = new Texture(sdl, renderer, Path.Combine(root, "player", "dead.png"));
        Pistol           = new Texture(sdl, renderer, Path.Combine(root, "weapons", "pistol.png"));
        Shotgun          = new Texture(sdl, renderer, Path.Combine(root, "weapons", "shotgun.png"));
        Rifle            = new Texture(sdl, renderer, Path.Combine(root, "weapons", "rifle.png"));
        AimReticle       = new Texture(sdl, renderer, Path.Combine(root, "weapons", "aim_reticle.png"));
        FlyingBullet     = new Texture(sdl, renderer, Path.Combine(root, "weapons", "flying_bullet.png"));
        
        SlugFrames  = LoadEnemyFrames(sdl, renderer, root, "enemy1");
        FlyFrames   = LoadEnemyFrames(sdl, renderer, root, "enemy2");
        BlobFrames  = LoadEnemyFrames(sdl, renderer, root, "enemy3");
        BunnyFrames = LoadEnemyFrames(sdl, renderer, root, "enemy4");
        
        var tilesRoot = Path.Combine(root, "tiles");
        MapFillings   = LoadAllPngsInFolder(sdl, renderer, Path.Combine(tilesRoot, "map_filling"));
        MapSideLefts  = LoadPngsByPrefix(sdl, renderer, Path.Combine(tilesRoot, "map_sides"), "side_left");
        MapSideRights = LoadPngsByPrefix(sdl, renderer, Path.Combine(tilesRoot, "map_sides"), "side_right");
    }

    private static unsafe Texture[] LoadAllPngsInFolder(Sdl sdl, Renderer* renderer, string folder)
    {
        return Directory.EnumerateFiles(folder, "*.png")
                        .OrderBy(f => f, StringComparer.Ordinal)
                        .Select(f => new Texture(sdl, renderer, f))
                        .ToArray();
    }

    private static unsafe Texture[] LoadPngsByPrefix(Sdl sdl, Renderer* renderer, string folder, string prefix)
    {
        return Directory.EnumerateFiles(folder, prefix + "*.png")
                        .OrderBy(f => f, StringComparer.Ordinal)
                        .Select(f => new Texture(sdl, renderer, f))
                        .ToArray();
    }


    private static unsafe Texture[] LoadEnemyFrames(Sdl sdl, Renderer* renderer, string spriteRoot, string folder)
    {
        var folderPath = Path.Combine(spriteRoot, "enemies", folder);
        var files = Directory.EnumerateFiles(folderPath, "tile_*.png")
                             .OrderBy(f => f, StringComparer.Ordinal)
                             .ToArray();
        if (files.Length == 0)
        {
            throw new InvalidOperationException($"Error loading sprites from: {folderPath}.");
        }
        return files.Select(f => new Texture(sdl, renderer, f)).ToArray();
    }

    public void Dispose()
    {
        PlayerStationary.Dispose();
        PlayerRunning.Dispose();
        PlayerDead.Dispose();
        Pistol.Dispose();
        Shotgun.Dispose();
        Rifle.Dispose();
        AimReticle.Dispose();
        FlyingBullet.Dispose();
        foreach (var f in SlugFrames)     f.Dispose();
        foreach (var f in FlyFrames)      f.Dispose();
        foreach (var f in BlobFrames)     f.Dispose();
        foreach (var f in BunnyFrames)    f.Dispose();
        foreach (var f in MapFillings)    f.Dispose();
        foreach (var f in MapSideLefts)   f.Dispose();
        foreach (var f in MapSideRights)  f.Dispose();
    }
}
