using Silk.NET.SDL;
using Silk.NET.Maths;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using TheAdventure.Models;
using SdlPoint = Silk.NET.SDL.Point;
namespace TheAdventure.Core;

public unsafe class GameRenderer
{
    private readonly Sdl _sdl;
    private readonly Renderer* _renderer;
    private readonly GameLogic _gameLogic;

    private readonly TextureData _playBtn;
    private readonly TextureData _playClick;
    private readonly TextureData _exitBtn;
    private readonly TextureData _exitClick;
    private readonly TextureData _titleBackground;
    private readonly TextureData _gameBackground;
    private readonly TextureData _heroIdleUp;
    private readonly TextureData _heroIdleDown;
    private readonly TextureData _heroRunUp;
    private readonly TextureData _heroRunDown;
    private readonly TextureData _heroRunLeft;
    private readonly TextureData _heroRunRight;
    private readonly TextureData _heroAttack1Up;
    private readonly TextureData _heroAttack2Up;
    private readonly TextureData _tileBase;
    private readonly TextureData _tileCurrent;
    private readonly TextureData _tileFlagged;
    private readonly TextureData _bombDefault;
    private readonly TextureData _bombWin;
    private readonly TextureData _bombLose;
    private readonly TextureData _wizardIdle;
    private readonly TextureData _wizardAttack;
    private readonly TextureData _magicMoving;
    private readonly TextureData _magicExplode;
    private readonly TextureData _gameOverPlaceholder;
    private readonly TextureData _gameOverText;
    private readonly TextureData _victoryText;
    private readonly TextureData _catSpriteSheet;
    private readonly TextureData _ExplosionSpell;
    private readonly Dictionary<int,TextureData> _numberTiles = new();
    private const int CatFrameWidth = 32;
    private const int CatFrameHeight = 32;
    private const int CatFrameCount = 8;
    private const int CatAnimationSpeedMs = 120;
    private const int CatDirectionsPerRow = 4;
    private const int CatFramesPerDirection = 8;
    private const int HeroFrameCount = 8;
    private const int HeroAnimationSpeedMs = 95;
    private const int HeroDrawWidth = 80;
    private const int HeroDrawHeight = 80;
    private const int WizardIdleFrames = 10;
    private const int WizardAttackFrames = 13;
    private const int WizardAnimationSpeedMs = 100;
    private const int MagicMoveFrames = 4;
    private const int MagicExplosionFrames = 7;
    private const int MagicAnimationSpeedMs = 80;
    private const int ExplosionSpellFrames = 6;
    private const int ExplosionSpellAnimationSpeedMs = 100;
    private readonly struct TextureData
    {
        public readonly Texture* Texture;
        public readonly int Width;
        public readonly int Height;

        public TextureData(Texture* texture,int width,int height)
        {
            Texture = texture;
            Width = width;
            Height = height;
        }
    }

    public GameRenderer(Sdl sdl,IntPtr renderer,GameLogic gameLogic)
    {
        _sdl = sdl;
        _renderer = (Renderer*)renderer;
        _gameLogic = gameLogic;

        _playBtn = LoadTexture(Path.Combine("Assets","UI","PlayBtn.png"));
        _playClick = LoadTexture(Path.Combine("Assets","UI","PlayClick.png"));
        _exitBtn = LoadTexture(Path.Combine("Assets","UI","ExitBtn.png"));
        _exitClick = LoadTexture(Path.Combine("Assets","UI","ExitClick.png"));
        _titleBackground = LoadTexture(Path.Combine("Assets","UI","TitleBackground.png"));
        _gameBackground = LoadTexture(Path.Combine("Assets","UI","CastleBackground.png"));

        _tileBase = LoadTexture(Path.Combine("Assets","Minesweeper_tiles","minesweeper_base.png"));
        _tileCurrent = LoadTexture(Path.Combine("Assets","Minesweeper_tiles","minesweeper_current.png"));
        _tileFlagged = LoadTexture(Path.Combine("Assets","Minesweeper_tiles","minesweeper_flagged.png"));
        _bombDefault = LoadTexture(Path.Combine("Assets","Minesweeper_tiles","minesweeper_bomb_def.png"));
        _bombWin = LoadTexture(Path.Combine("Assets","Minesweeper_tiles","minesweeper_bomb_w.png"));
        _bombLose = LoadTexture(Path.Combine("Assets","Minesweeper_tiles","minesweeper_bomb_l.png"));

        _gameOverPlaceholder = LoadTexture(Path.Combine("Assets","UI","GameOverPlaceholder.png"));
        _gameOverText = LoadTexture(Path.Combine("Assets","UI","GameOverText.png"));
        _victoryText = LoadTexture(Path.Combine("Assets","UI","VictoryText.png"));
        _catSpriteSheet = LoadTexture(Path.Combine("Assets","HeroAndCats","Cats.png"));

        _heroIdleUp = LoadTexture(Path.Combine("Assets","HeroAndCats","HeroSprites","IDLE","idle_up.png"));
        _heroIdleDown = LoadTexture(Path.Combine("Assets","HeroAndCats","HeroSprites","IDLE","idle_down.png"));
        _heroRunUp = LoadTexture(Path.Combine("Assets","HeroAndCats","HeroSprites","RUN","run_up.png"));
        _heroRunDown = LoadTexture(Path.Combine("Assets","HeroAndCats","HeroSprites","RUN","run_down.png"));
        _heroRunLeft = LoadTexture(Path.Combine("Assets","HeroAndCats","HeroSprites","RUN","run_left.png"));
        _heroRunRight = LoadTexture(Path.Combine("Assets","HeroAndCats","HeroSprites","RUN","run_right.png"));
        _heroAttack1Up = LoadTexture(Path.Combine("Assets","HeroAndCats","HeroSprites","ATTACK1","attack1_up.png"));
        _heroAttack2Up = LoadTexture(Path.Combine("Assets","HeroAndCats","HeroSprites","ATTACK2","attack2_up.png"));

        _wizardIdle = LoadTexture(Path.Combine("Assets","HotEvilWizard","Sprites","Idle.png"));
        _wizardAttack = LoadTexture(Path.Combine("Assets","HotEvilWizard","Sprites","Attack.png"));
        _magicMoving = LoadTexture(Path.Combine("Assets","HotEvilWizard","Sprites","Projectile","Moving.png"));
        _magicExplode = LoadTexture(Path.Combine("Assets","HotEvilWizard","Sprites","Projectile","Explode.png"));
        _ExplosionSpell = LoadTexture(Path.Combine("Assets","HotEvilWizard","Sprites","Projectile","ExplosionSpell.png"));
        for (int i=1;i<=8;i++)
            _numberTiles[i] = LoadTexture(Path.Combine("Assets","Minesweeper_tiles",$"minesweeper_{i}.png"));
    }

    public void Render()
    {
        if (_gameLogic.State==GameState.Title)
            RenderTitleScreen();
        else
            RenderGameScreen();

        _sdl.RenderPresent(_renderer);
    }

    private void RenderTitleScreen()
    {
        _sdl.SetRenderDrawColor(_renderer,0,0,0,255);
        _sdl.RenderClear(_renderer);

        Rectangle<int> bgRect = new(0,0,GameLogic.WindowWidth,GameLogic.WindowHeight);
        Rectangle<int> src = new(0,0,_titleBackground.Width,_titleBackground.Height);

        _sdl.RenderCopy(_renderer,_titleBackground.Texture,in src,in bgRect);

        DrawTexture(_gameLogic.PlayClicked ? _playClick : _playBtn,_gameLogic.PlayButtonRect);
        DrawTexture(_gameLogic.ExitClicked ? _exitClick : _exitBtn,_gameLogic.ExitButtonRect);
    }

    private void RenderGameScreen()
    {
        _sdl.SetRenderDrawColor(_renderer,0,0,0,255);
        _sdl.RenderClear(_renderer);

        if (_gameLogic.State==GameState.Intro)
        {
            RenderCameraBackground();
            RenderCharacters();

            if (_gameLogic.CinematicBarsVisible)
                RenderCinematicBars();

            return;
        }

        Rectangle<int> bgSrc = new(0,0,_gameBackground.Width,_gameBackground.Height);
        Rectangle<int> bgDst = new(0,0,GameLogic.WindowWidth,GameLogic.WindowHeight);

        _sdl.RenderCopy(_renderer,_gameBackground.Texture,in bgSrc,in bgDst);

        RenderMinesweeperGrid();
        RenderCharacters();

        if (_gameLogic.DialogVisible)
            RenderEndDialog();
    }

    private void RenderCharacters()
    {
        DrawHero();

        foreach (var cat in _gameLogic.Cats)
        {
            if (!cat.IsAlive) continue;
            DrawCat(cat);
        }

        DrawWizard();
        RenderMagic();
        RenderExplosionSpell();
    }

    private void DrawCircle(double x,double y,int radius,byte r,byte g,byte b)
    {
        if (_gameLogic.State==GameState.Intro)
        {
            x = GameLogic.WindowWidth/2.0+(x-_gameLogic.CameraX)*_gameLogic.CameraZoom;
            y = GameLogic.WindowHeight/2.0+(y-_gameLogic.CameraY)*_gameLogic.CameraZoom;
            radius = Math.Max(3,(int)(radius*_gameLogic.CameraZoom));
        }

        int cx = (int)x;
        int cy = (int)y;

        _sdl.SetRenderDrawColor(_renderer,r,g,b,255);

        for (int dy=-radius;dy<=radius;dy++)
        {
            int w = (int)Math.Sqrt(radius*radius-dy*dy);
            _sdl.RenderDrawLine(_renderer,cx-w,cy+dy,cx+w,cy+dy);
        }
    }

    private void RenderMinesweeperGrid()
    {
        for (int r=0;r<GameLogic.GridSize;r++)
        {
            for (int c=0;c<GameLogic.GridSize;c++)
            {
                var cell = _gameLogic.Grid.Cells[r,c];

                Rectangle<int> target = new(
                    _gameLogic.GridX+c*GameLogic.TileSize,
                    _gameLogic.GridY+r*GameLogic.TileSize,
                    GameLogic.TileSize,
                    GameLogic.TileSize
                );

                TextureData tex = GetCellTexture(cell,r,c);
                DrawTexture(tex,target);
            }
        }
    }

    private TextureData GetCellTexture(GridCell cell,int row,int col)
    {
        bool lost = _gameLogic.Grid.Status==MineGridStatus.Lost;
        bool hovered = row==_gameLogic.HoveredRow && col==_gameLogic.HoveredCol;

        if (lost && cell.IsExplodedBomb)
            return _bombLose;

        if (lost && cell.HasBomb && cell.IsFlagged)
            return _bombWin;

        if (lost && cell.HasBomb)
            return _bombDefault;

        if (cell.IsCatTriggeredBomb)
            return _bombDefault;

        if (cell.IsRevealed && cell.NearbyBombs==0)
            return _tileCurrent;

        if (cell.IsRevealed && cell.NearbyBombs>0)
            return _numberTiles[cell.NearbyBombs];

        if (cell.IsFlagged)
            return _tileFlagged;

        if (hovered)
            return _tileCurrent;

        return _tileBase;
    }

    private void RenderEndDialog()
    {
        Rectangle<int> overlay = new(0,0,GameLogic.WindowWidth,GameLogic.WindowHeight);

        _sdl.SetRenderDrawBlendMode(_renderer,BlendMode.Blend);
        _sdl.SetRenderDrawColor(_renderer,0,0,0,170);
        _sdl.RenderFillRect(_renderer,in overlay);
        _sdl.SetRenderDrawBlendMode(_renderer,BlendMode.None);

        DrawTexture(_gameOverPlaceholder,_gameLogic.DialogRect);

        var text = _gameLogic.Grid.Status==MineGridStatus.Won
            ? _victoryText
            : _gameOverText;

        Rectangle<int> textRect = new(
            GameLogic.WindowWidth/2-170,
            _gameLogic.DialogRect.Origin.Y+70,
            340,
            120
        );

        DrawTexture(text,textRect);

        DrawTexture(_gameLogic.DialogPlayClicked ? _playClick : _playBtn,_gameLogic.DialogPlayButtonRect);
        DrawTexture(_gameLogic.DialogExitClicked ? _exitClick : _exitBtn,_gameLogic.DialogExitButtonRect);
    }

    private void RenderCameraBackground()
    {
        Rectangle<int> src = new(0,0,_gameBackground.Width,_gameBackground.Height);

        int w = (int)(GameLogic.WindowWidth*_gameLogic.CameraZoom);
        int h = (int)(GameLogic.WindowHeight*_gameLogic.CameraZoom);

        int x = (int)(GameLogic.WindowWidth/2-_gameLogic.CameraX*_gameLogic.CameraZoom);
        int y = (int)(GameLogic.WindowHeight/2-_gameLogic.CameraY*_gameLogic.CameraZoom);

        Rectangle<int> dst = new(x,y,w,h);

        _sdl.RenderCopy(_renderer,_gameBackground.Texture,in src,in dst);
    }

    private void RenderCinematicBars()
    {
        Rectangle<int> top = new(0,0,GameLogic.WindowWidth,80);
        Rectangle<int> bottom = new(0,GameLogic.WindowHeight-80,GameLogic.WindowWidth,80);

        _sdl.SetRenderDrawColor(_renderer,0,0,0,255);
        _sdl.RenderFillRect(_renderer,in top);
        _sdl.RenderFillRect(_renderer,in bottom);
    }

    private void DrawTexture(TextureData texture,Rectangle<int> target)
    {
        Rectangle<int> source = new(0,0,texture.Width,texture.Height);
        _sdl.RenderCopy(_renderer,texture.Texture,in source,in target);
    }

    private int GetCatAnimationFrame()
    {
        int time = Environment.TickCount;
        return (time/CatAnimationSpeedMs)%CatFrameCount;
    }
    
    private void DrawCat(GameLogic.Agent cat)
    {
        double x = cat.X;
        double y = cat.Y;

        if (_gameLogic.State==GameState.Intro)
        {
            x = GameLogic.WindowWidth/2.0+(x-_gameLogic.CameraX)*_gameLogic.CameraZoom;
            y = GameLogic.WindowHeight/2.0+(y-_gameLogic.CameraY)*_gameLogic.CameraZoom;
        }

        bool animate = cat.IsMoving || _gameLogic.State==GameState.Intro;
        int frame = animate ? GetCatAnimationFrame() : 0;

        int direction = GetCatDirection(cat);

        int frameRow = frame<4 ? 0 : 1;
        int frameInHalf = frame%4;

        int sourceX = direction*4*CatFrameWidth + frameInHalf*CatFrameWidth;
        int sourceY = frameRow*CatFrameHeight;

        Rectangle<int> source = new(
            sourceX,
            sourceY,
            CatFrameWidth,
            CatFrameHeight
        );

        int drawSize = _gameLogic.State==GameState.Intro
            ? (int)(28*_gameLogic.CameraZoom)
            : 28;

        Rectangle<int> target = new(
            (int)x-drawSize/2,
            (int)y-drawSize/2,
            drawSize,
            drawSize
        );

        _sdl.RenderCopy(_renderer,_catSpriteSheet.Texture,in source,in target);
    }
    private void DrawWizard()
    {
        TextureData texture = _gameLogic.CurrentWizardAnim==WizardAnimState.Attack
            ? _wizardAttack
            : _wizardIdle;

        int frames = _gameLogic.CurrentWizardAnim==WizardAnimState.Attack
            ? WizardAttackFrames
            : WizardIdleFrames;

        int frame = (Environment.TickCount/WizardAnimationSpeedMs)%frames;

        int frameWidth = texture.Width/frames;
        int frameHeight = texture.Height;

        Rectangle<int> source = new(
            frame*frameWidth,
            0,
            frameWidth,
            frameHeight
        );

        double x = _gameLogic.Wizard.X;
        double y = _gameLogic.Wizard.Y;

        if (_gameLogic.State==GameState.Intro)
        {
            x = GameLogic.WindowWidth/2.0+(x-_gameLogic.CameraX)*_gameLogic.CameraZoom;
            y = GameLogic.WindowHeight/2.0+(y-_gameLogic.CameraY)*_gameLogic.CameraZoom;
        }

        int drawW = _gameLogic.State==GameState.Intro ? (int)(48*_gameLogic.CameraZoom) : 48;
        int drawH = _gameLogic.State==GameState.Intro ? (int)(64*_gameLogic.CameraZoom) : 64;

        Rectangle<int> target = new(
            (int)x-drawW/2,
            (int)y-drawH/2,
            drawW,
            drawH
        );

        _sdl.RenderCopy(_renderer,texture.Texture,in source,in target);
    }
    private void RenderMagic()
    {
        if (_gameLogic.MagicState==ProjectileState.None)
            return;

        TextureData texture = _gameLogic.MagicState==ProjectileState.Moving
            ? _magicMoving
            : _magicExplode;

        int frames = _gameLogic.MagicState==ProjectileState.Moving
            ? MagicMoveFrames
            : MagicExplosionFrames;

        int frame = (Environment.TickCount/MagicAnimationSpeedMs)%frames;

        int frameWidth = texture.Width/frames;
        int frameHeight = texture.Height;

        Rectangle<int> source = new(
            frame*frameWidth,
            0,
            frameWidth,
            frameHeight
        );

        int size = _gameLogic.MagicState==ProjectileState.Moving ? 28 : 40;

        Rectangle<int> target = new(
            (int)_gameLogic.MagicX-size/2,
            (int)_gameLogic.MagicY-size/2,
            size,
            size
        );

        if (_gameLogic.MagicState==ProjectileState.Moving)
        {
            Silk.NET.SDL.Point center = new(size/2,size/2);

            _sdl.RenderCopyEx(
                _renderer,
                texture.Texture,
                in source,
                in target,
                _gameLogic.MagicAngle,
                in center,
                RendererFlip.None
            );
        }
        else
        {
            _sdl.RenderCopy(_renderer,texture.Texture,in source,in target);
        }
    }
    private void DrawHero()
    {
        TextureData texture = GetHeroTexture();

        int frameWidth = texture.Width/HeroFrameCount;
        int frameHeight = texture.Height;

        int frame = GetHeroAnimationFrame();

        Rectangle<int> source = new(
            frame*frameWidth,
            0,
            frameWidth,
            frameHeight
        );

        double x = _gameLogic.Hero.X;
        double y = _gameLogic.Hero.Y;

        int drawW = HeroDrawWidth;
        int drawH = HeroDrawHeight;

        if (_gameLogic.State==GameState.Intro)
        {
            x = GameLogic.WindowWidth/2.0+(x-_gameLogic.CameraX)*_gameLogic.CameraZoom;
            y = GameLogic.WindowHeight/2.0+(y-_gameLogic.CameraY)*_gameLogic.CameraZoom;

            drawW = (int)(HeroDrawWidth*_gameLogic.CameraZoom);
            drawH = (int)(HeroDrawHeight*_gameLogic.CameraZoom);
        }

        Rectangle<int> target = new(
            (int)x-drawW/2,
            (int)y-drawH/2-10,
            drawW,
            drawH
        );

        _sdl.RenderCopy(_renderer,texture.Texture,in source,in target);
    }
    private TextureData GetHeroTexture()
    {
        return _gameLogic.CurrentHeroAnim switch
        {
            HeroAnimState.RunUp => _heroRunUp,
            HeroAnimState.RunDown => _heroRunDown,
            HeroAnimState.RunLeft => _heroRunLeft,
            HeroAnimState.RunRight => _heroRunRight,
            HeroAnimState.Attack1Up => _heroAttack1Up,
            HeroAnimState.Attack2Up => _heroAttack2Up,
            HeroAnimState.IdleDown => _heroIdleDown,
            _ => _heroIdleUp
        };
    }
    private int GetHeroAnimationFrame()
    {
        int time = Environment.TickCount;
        return (time/HeroAnimationSpeedMs)%HeroFrameCount;
    }
    private int GetCatDirection(GameLogic.Agent cat)
    {
        if (!cat.IsMoving && _gameLogic.State!=GameState.Intro)
            return cat.DirectionIndex;

        double dx;
        double dy;

        if (_gameLogic.State==GameState.Intro)
        {
            dx = 0;
            dy = -1;
        }
        else
        {
            double targetX = _gameLogic.GridX+cat.TargetCol*GameLogic.TileSize+GameLogic.TileSize/2.0;
            double targetY = _gameLogic.GridY+cat.TargetRow*GameLogic.TileSize+GameLogic.TileSize/2.0;

            dx = targetX-cat.X;
            dy = targetY-cat.Y;
        }

        double angle = Math.Atan2(dy,dx);
        double step = Math.PI/4;

        int index = (int)Math.Round(angle/step);

        int direction = index switch
        {
            0 => 2,
            1 => 1,
            2 => 0,
            3 => 7,
            4 => 6,
            -4 => 6,
            -3 => 5,
            -2 => 4,
            -1 => 3,
            _ => cat.DirectionIndex
        };

        if (direction==3 || direction==4 || direction==5)
            cat.DirectionIndex = 4;
        else if (direction==0 || direction==1 || direction==7)
            cat.DirectionIndex = 0;
        else
            cat.DirectionIndex = direction;

        return direction;
    }
    private void RenderExplosionSpell()
    {
        if (!_gameLogic.ExplosionSpellActive)
            return;

        int frame = (Environment.TickCount/ExplosionSpellAnimationSpeedMs)%ExplosionSpellFrames;

        int frameWidth = _ExplosionSpell.Width;
        int frameHeight = _ExplosionSpell.Height/ExplosionSpellFrames;

        Rectangle<int> source = new(
            0,
            frame*frameHeight,
            frameWidth,
            frameHeight
        );

        foreach (var point in _gameLogic.ExplosionSpellPoints)
        {
            int size = 48;

            Rectangle<int> target = new(
                (int)point.X-size/2,
                (int)point.Y-size/2,
                size,
                size
            );

            _sdl.RenderCopy(_renderer,_ExplosionSpell.Texture,in source,in target);
        }
    }
    private TextureData LoadTexture(string path)
    {
        using var img = Image.Load<Rgba32>(path);

        byte[] pixels = new byte[img.Width*img.Height*4];
        img.CopyPixelDataTo(pixels);

        fixed (byte* data = pixels)
        {
            var surface = _sdl.CreateRGBSurfaceWithFormatFrom(
                data,img.Width,img.Height,32,img.Width*4,(uint)PixelFormatEnum.Rgba32);

            var texture = _sdl.CreateTextureFromSurface(_renderer,surface);
            _sdl.FreeSurface(surface);

            return new TextureData(texture,img.Width,img.Height);
        }
    }
}