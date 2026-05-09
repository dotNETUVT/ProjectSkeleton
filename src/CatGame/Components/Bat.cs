using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CatGame.Components;

/// <summary>Animated bat enemy with HP that slowly descends from the top of the screen.</summary>
public class Bat
{
    private Vector2 _position;
    private float _animTimer;
    private int _currentFrame;

    public int Hp { get; private set; }
    public bool IsDead => Hp <= 0;
    public bool IsOffScreen => _position.Y > GameConfig.ScreenHeight;
    public Rectangle Bounds => new Rectangle((int)_position.X, (int)_position.Y,
        GameConfig.BatWidth, GameConfig.BatHeight);

    public Bat(float startX)
    {
        _position = new Vector2(startX, -GameConfig.BatHeight);
        Hp = GameConfig.BatMaxHp;
    }

    public void Update(float deltaSeconds)
    {
        _position.Y += GameConfig.BatDescentSpeed * deltaSeconds;

        _animTimer += deltaSeconds;
        if (_animTimer >= 1f / GameConfig.BatAnimFps)
        {
            _animTimer = 0f;
            _currentFrame = (_currentFrame + 1) % GameConfig.BatFrameCount;
        }
    }

    public void TakeHit() => Hp = Math.Max(0, Hp - 1);

    public void Draw(SpriteBatch spriteBatch, Texture2D spriteSheet, Texture2D white)
    {
        var src = new Rectangle(_currentFrame * GameConfig.BatFrameSize, 0,
            GameConfig.BatFrameSize, GameConfig.BatFrameSize);
        spriteBatch.Draw(spriteSheet, Bounds, src, Color.White);

        int barX = (int)_position.X + (GameConfig.BatWidth - GameConfig.HpBarWidth) / 2;
        int barY = (int)_position.Y + GameConfig.BatHeight + GameConfig.HpBarOffsetY;
        int filled = (int)(GameConfig.HpBarWidth * (float)Hp / GameConfig.BatMaxHp);
        var fillColor = Hp switch { >= 3 => Color.LimeGreen, 2 => Color.Yellow, _ => Color.Red };

        spriteBatch.Draw(white, new Rectangle(barX, barY, GameConfig.HpBarWidth, GameConfig.HpBarHeight), new Color(80, 0, 0));
        if (filled > 0)
            spriteBatch.Draw(white, new Rectangle(barX, barY, filled, GameConfig.HpBarHeight), fillColor);
    }
}
