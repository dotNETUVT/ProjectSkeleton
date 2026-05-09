using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using CatGame.Models;

namespace CatGame.Components;

/// <summary>A single falling obstacle.</summary>
public class Obstacle
{
    private Vector2 _position;

    public ObstacleType Type { get; }
    public float FallSpeed { get; }
    public Vector2 Position => _position;
    public Rectangle Bounds => new Rectangle((int)_position.X, (int)_position.Y,
        GameConfig.ObstacleSize, GameConfig.ObstacleSize);

    public Obstacle(ObstacleType type, float startX, float startY, float fallSpeed)
    {
        Type = type;
        _position = new Vector2(startX, startY);
        FallSpeed = fallSpeed;
    }

    public void Update(float deltaSeconds) =>
        _position.Y += FallSpeed * deltaSeconds;

    public void Draw(SpriteBatch spriteBatch, Dictionary<ObstacleType, Texture2D> sprites)
    {
        if (sprites.TryGetValue(Type, out var texture))
            spriteBatch.Draw(texture, Bounds, Color.White);
    }
}
