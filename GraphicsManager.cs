using System;
using Silk.NET.Maths;
using Silk.NET.SDL;

namespace NutriQuest;

public class GraphicsManager : IDisposable
{
    private readonly Sdl _sdl;
    private IntPtr _window;
    private IntPtr _renderer;

    public AssetManager Assets { get; private set; } = null!;
    public UIManager UI { get; private set; }

    public GraphicsManager()
    {
        _sdl = new Sdl(new SdlContext());
        UI = new UIManager();
    }

    public unsafe bool Initialize()
    {
        if (_sdl.Init(Sdl.InitVideo | Sdl.InitEvents) < 0) return false;

        _window = (IntPtr)_sdl.CreateWindow(
            "NutriQuest", Sdl.WindowposUndefined, Sdl.WindowposUndefined, GameSettings.ScreenWidth, GameSettings.ScreenHeight,
            (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi
        );
        if (_window == IntPtr.Zero) return false;

        _renderer = (IntPtr)_sdl.CreateRenderer((Window*)_window, -1, (uint)RendererFlags.Accelerated);
        _sdl.RenderSetVSync((Renderer*)_renderer, 1);

        Assets = new AssetManager(_sdl, _renderer);

        return true;
    }

    public void LoadAssets()
    {
        Assets.LoadAssets();
    }

    public unsafe void Render(GameWorld world)
    {
        var r = (Renderer*)_renderer;
        _sdl.SetWindowTitle((Window*)_window, "NutriQuest");

        if (world.State == GameState.MainMenu)
        {
            UI.DrawMainMenu(r, _sdl);
            _sdl.RenderPresent(r);
            return;
        }

        if (world.State == GameState.GameOver || world.State == GameState.GameWon)
        {
            UI.DrawEndScreens(r, _sdl, world.State, world.Score);
            _sdl.RenderPresent(r);
            return;
        }
        
        // Background
        if (Assets.FloorTexture != IntPtr.Zero)
        {
            uint format; int access, w, h;
            _sdl.QueryTexture((Texture*)Assets.FloorTexture, &format, &access, &w, &h);
            
            if (w > 0 && h > 0)
            {
                for (int x = 0; x < GameSettings.ScreenWidth; x += w)
                {
                    for (int y = 0; y < GameSettings.ScreenHeight; y += h)
                    {
                        Rectangle<int> dest = new Rectangle<int>(x, y, w, h);
                        _sdl.RenderCopy(r, (Texture*)Assets.FloorTexture, null, ref dest);
                    }
                }
            }
        }
        else
        {
            _sdl.SetRenderDrawColor(r, 30, 30, 35, 255);
            _sdl.RenderClear(r);
        }

        if (world.CurrentRoom < world.MaxRooms)
        {
            if (world.Score >= world.CurrentRoom * 500)
                _sdl.SetRenderDrawColor(r, 0, 255, 100, 255);
            else
                _sdl.SetRenderDrawColor(r, 100, 0, 0, 255);
                
            Rectangle<int> rightDoorRect = new Rectangle<int>(770, 350, 30, 100);
            _sdl.RenderFillRect(r, ref rightDoorRect);
        }

        if (world.CurrentRoom > 1)
        {
            _sdl.SetRenderDrawColor(r, 0, 255, 100, 255); 
            Rectangle<int> leftDoorRect = new Rectangle<int>(0, 350, 30, 100);
            _sdl.RenderFillRect(r, ref leftDoorRect);
        }

        // Objects
        foreach (var gf in world.GoodFoods) RenderCollectible(r, gf);
        foreach (var bf in world.BadFoods) RenderEnemy(r, bf);
        foreach (var proj in world.Projectiles) RenderProjectile(r, proj);

        // Player
        if (Assets.PlayerTexture != IntPtr.Zero)
        {
            Rectangle<int> pRect = world.Player.GetBounds();
            _sdl.RenderCopy(r, (Texture*)Assets.PlayerTexture, null, ref pRect);
        }
        else
        {
            RenderPlayerFallback(r, world.Player);
        }

        if (world.ActiveMeleeBox.HasValue)
        {
            var rect = world.ActiveMeleeBox.Value;
            if (Assets.SwordTexture != IntPtr.Zero)
            {
                double angle = (15 - world.MeleeTimer) * 6.0; 
                _sdl.RenderCopyEx(r, (Texture*)Assets.SwordTexture, null, ref rect, angle, null, RendererFlip.None);
            }
            else
            {
                _sdl.SetRenderDrawColor(r, 255, 165, 0, 255);
                _sdl.RenderFillRect(r, ref rect);
            }
        }

        if (world.FinalBoss != null && !world.FinalBoss.IsDefeated)
        {
            var bossRect = world.FinalBoss.Bounds;
            if (Assets.BossTexture != IntPtr.Zero)
                _sdl.RenderCopy(r, (Texture*)Assets.BossTexture, null, ref bossRect);
            else
            {
                _sdl.SetRenderDrawColor(r, 128, 0, 128, 255);
                _sdl.RenderFillRect(r, ref bossRect);
            }

            UI.DrawBossHp(r, _sdl, world.FinalBoss);
        }

        UI.DrawRoomProgressBar(r, _sdl, world.Score, world.CurrentRoom);
        UI.DrawScore(r, _sdl, world.Score, 20, 20);

        _sdl.RenderPresent(r);
    }

    private unsafe void RenderPlayerFallback(Renderer* r, Player player)
    {
        _sdl.SetRenderDrawColor(r, 0, 255, 0, 255); 
        var rect = player.GetBounds();
        _sdl.RenderFillRect(r, ref rect);
    }

    private unsafe void RenderEnemy(Renderer* r, Enemy enemy)
    {
        var rect = enemy.Bounds;
        IntPtr tex = enemy.IsFastMob ? Assets.Mob2Texture : Assets.Mob1Texture;
        
        if (tex != IntPtr.Zero)
            _sdl.RenderCopy(r, (Texture*)tex, null, ref rect);
        else
        {
            _sdl.SetRenderDrawColor(r, 255, 0, 0, 255); 
            _sdl.RenderFillRect(r, ref rect);
        }
    }

    private unsafe void RenderCollectible(Renderer* r, Collectible collectible)
    {
        var rect = collectible.Bounds;
        if (Assets.GoodFoodTexture != IntPtr.Zero)
            _sdl.RenderCopy(r, (Texture*)Assets.GoodFoodTexture, null, ref rect);
        else
        {
            _sdl.SetRenderDrawColor(r, 0, 0, 255, 255); 
            _sdl.RenderFillRect(r, ref rect);
        }
    }

    private unsafe void RenderProjectile(Renderer* r, Projectile projectile)
    {
        _sdl.SetRenderDrawColor(r, 255, 255, 0, 255); 
        var rect = projectile.GetBounds();
        _sdl.RenderFillRect(r, ref rect);
    }

    public unsafe void Dispose()
    {
        Assets?.Dispose();
        _sdl.DestroyRenderer((Renderer*)_renderer);
        _sdl.DestroyWindow((Window*)_window);
        _sdl.Quit();
        GC.SuppressFinalize(this);
    }

    public Sdl GetSdl() => _sdl;
}