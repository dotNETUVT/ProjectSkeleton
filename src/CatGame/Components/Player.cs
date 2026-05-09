using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CatGame.Components;

/// <summary>The player-controlled cat. Handles movement, boundary clamping, and rendering.</summary>
public class Player
{
    private Vector2 _position;
    private readonly int _width;
    private readonly int _height;

    public Texture2D? Sprite { get; set; }
    public Vector2 Position => _position;
    public Rectangle Bounds => new Rectangle((int)_position.X, (int)_position.Y, _width, _height);

    public Player(float startX, float startY, int width, int height)
    {
        _position = new Vector2(startX, startY);
        _width = width;
        _height = height;
    }

    public void MoveLeft(float stepSize, float leftBoundary) =>
        _position.X = Math.Max(leftBoundary, _position.X - stepSize);

    public void MoveRight(float stepSize, float rightBoundary) =>
        _position.X = Math.Min(rightBoundary - _width, _position.X + stepSize);

    public void Draw(SpriteBatch spriteBatch)
    {
        if (Sprite != null)
            spriteBatch.Draw(Sprite, Bounds, Color.White);
    }
}
