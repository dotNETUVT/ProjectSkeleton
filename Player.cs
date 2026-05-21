using System;
using Silk.NET.Maths;

namespace NutriQuest;

public class Player
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public int Size { get; private set; }
    public int Speed { get; private set; }

    public Player(int startX, int startY)
    {
        X = startX;
        Y = startY;
        Size = 32;
        Speed = 5;
    }

    public void SetPosition(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void HandleInput(ReadOnlySpan<byte> keyboardState)
    {
        if (keyboardState[(int)KeyCode.W] > 0 || keyboardState[(int)KeyCode.Up] > 0)
        {
            Y -= Speed;
        }
        if (keyboardState[(int)KeyCode.S] > 0 || keyboardState[(int)KeyCode.Down] > 0)
        {
            Y += Speed;
        }
        if (keyboardState[(int)KeyCode.A] > 0 || keyboardState[(int)KeyCode.Left] > 0)
        {
            X -= Speed;
        }
        if (keyboardState[(int)KeyCode.D] > 0 || keyboardState[(int)KeyCode.Right] > 0)
        {
            X += Speed;
        }

        if (X < 0) X = 0;
        if (Y < 0) Y = 0;
        if (X > GameSettings.ScreenWidth - Size) X = GameSettings.ScreenWidth - Size;
        if (Y > GameSettings.ScreenHeight - Size) Y = GameSettings.ScreenHeight - Size;
    }

    public Rectangle<int> GetBounds()
    {
        return new Rectangle<int>(X, Y, Size, Size);
    }

}