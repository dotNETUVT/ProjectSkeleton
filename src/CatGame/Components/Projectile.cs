using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CatGame.Components;

/// <summary>A yarn ball fired upward by the player.</summary>
public class Projectile
{
    private Vector2 _position;

    public Rectangle Bounds => new Rectangle((int)_position.X, (int)_position.Y,
        GameConfig.ProjectileSize, GameConfig.ProjectileSize);
    public bool IsExpired { get; set; }

    public Projectile(float startX, float startY) =>
        _position = new Vector2(startX, startY);

    public void Update(float deltaSeconds)
    {
        _position.Y -= GameConfig.ProjectileSpeed * deltaSeconds;
        if (_position.Y + GameConfig.ProjectileSize < 0)
            IsExpired = true;
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D texture) =>
        spriteBatch.Draw(texture, Bounds, Color.Yellow);
}
