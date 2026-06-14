using System;
using Silk.NET.SDL;

namespace TheAdventure;

public class GameRenderer : IDisposable
{
    private readonly Sdl _sdl;
    private readonly IntPtr _renderer;
    private readonly int _windowWidth;
    private readonly int _windowHeight;

    public GameRenderer(Sdl sdl, IntPtr renderer, int windowWidth, int windowHeight)
    {
        _sdl = sdl;
        _renderer = renderer;
        _windowWidth = windowWidth;
        _windowHeight = windowHeight;
    }

    public void Render(GameLogic gameLogic)
    {
        ClearScreen();
        RenderGame(gameLogic);
        PresentFrame();
    }

    private void ClearScreen()
    {
        unsafe
        {
            var r = (Silk.NET.SDL.Renderer*)_renderer;
            _sdl.SetRenderDrawColor(r, 128, 128, 128, 255);
            _sdl.RenderClear(r);
        }
    }

    private void RenderGame(GameLogic gameLogic)
    {
        RenderRectangle(gameLogic.FoodPosition, 255, 0, 0);

        for (int i = 0; i < gameLogic.SnakeBody.Count; i++)
        {
            var position = gameLogic.SnakeBody[i];
            
            if (i == 0) 
            {
                RenderRectangle(position, 144, 238, 144);
            }
            else 
            {
                RenderRectangle(position, 0, 128, 0);
            }
        }
    }

    private void RenderRectangle(System.Drawing.Point gridPosition, byte r, byte g, byte b)
    {
        int cellSize = CalculateCellSize();
        int x = gridPosition.X * cellSize;
        int y = gridPosition.Y * cellSize;

        unsafe
        {
            var renderer = (Silk.NET.SDL.Renderer*)_renderer;
            _sdl.SetRenderDrawColor(renderer, r, g, b, 255);

            var rect = new FRect
            {
                X = x,
                Y = y,
                W = cellSize,
                H = cellSize
            };

            _sdl.RenderFillRectF(renderer, &rect);

            _sdl.SetRenderDrawColor(renderer, 0, 0, 0, 255);
            _sdl.RenderDrawRectF(renderer, &rect);
        }
    }

    private int CalculateCellSize()
    {
        int cellSizeX = _windowWidth / 40;
        int cellSizeY = _windowHeight / 40;
        return Math.Min(cellSizeX, cellSizeY);
    }

    private void PresentFrame()
    {
        unsafe
        {
            var renderer = (Silk.NET.SDL.Renderer*)_renderer;
            _sdl.RenderPresent(renderer);
        }
    }

    public void Dispose()
    {}
}