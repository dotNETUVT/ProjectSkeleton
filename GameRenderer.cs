using Silk.NET.SDL;
using Silk.NET.Maths;
using System;
using TheAdventure.Models;

namespace TheAdventure;

public unsafe class GameRenderer
{
    private readonly Sdl _sdl;
    private readonly void* _renderer;
    private readonly GameLogic _gameLogic;
    private readonly UiButton _pauseButton;


    public GameRenderer(Sdl sdl, IntPtr rendererPtr, GameLogic gameLogic, UiButton pauseButton)
    {
        _sdl = sdl;
        _gameLogic = gameLogic;      
        _renderer = (void*)rendererPtr;
        _pauseButton = pauseButton;
    }

    public void Render()
    {
        var renderer = (Renderer*)_renderer;

        
        _sdl.SetRenderDrawColor(renderer, 0, 0, 0, 255);
        _sdl.RenderClear(renderer);

        
        int cellWidth = 800 / _gameLogic.Columns;
        int cellHeight = 800 / _gameLogic.Rows;

        
        for (int r = 0; r < _gameLogic.Rows; r++)
        {
           
            for (int c = 0; c < _gameLogic.Columns; c++)
            {
                var cellType = _gameLogic.Grid[r, c];

                var miniRectangle = new Rectangle<int>(
                    new Vector2D<int>(c * cellWidth, r * cellHeight),
                    new Vector2D<int>(cellWidth, cellHeight)
                );

                
                if (cellType == GridValue.Empty)
                {
                    
                    _sdl.SetRenderDrawColor(renderer, 25, 25, 25, 255);
                    _sdl.RenderFillRect(renderer, ref miniRectangle);

                   
                    _sdl.SetRenderDrawColor(renderer, 0, 0, 0, 255);
                    _sdl.RenderDrawRect(renderer, ref miniRectangle);

                    continue;
                }

               
                if (cellType == GridValue.Snake)
                {
                    
                    if (_gameLogic.IsGameOver)
                    {
                        _sdl.SetRenderDrawColor(renderer, 139, 0, 0, 255);
                    }
                    else
                    {
                        _sdl.SetRenderDrawColor(renderer, 46, 204, 113, 255);
                    }
                }
                else if (cellType == GridValue.Food)
                {
                    _sdl.SetRenderDrawColor(renderer, 231, 76, 60, 255); 
                }

                _sdl.RenderFillRect(renderer, ref miniRectangle);

                _sdl.SetRenderDrawColor(renderer, 0, 0, 0, 255);
                _sdl.RenderDrawRect(renderer, ref miniRectangle);
            }
        }



        _sdl.SetRenderDrawColor(renderer, 45, 45, 48, 255);

        var sidebarRect = new Rectangle<int>(
            new Vector2D<int>(800, 0),
            new Vector2D<int>(200, 800)
            );

        _sdl.RenderFillRect(renderer, ref sidebarRect);


        
        _sdl.SetRenderDrawColor(renderer, 255, 255, 255, 255);

        PixelFont.DrawText(_sdl, renderer, _gameLogic.Score.ToString(), 820, 20, 5);
   
        _sdl.SetRenderDrawColor(renderer, 255, 215, 0, 255);
  
        PixelFont.DrawText(_sdl, renderer, _gameLogic.HighScore.ToString(), 930, 20, 5);
      



        // AI-generated

        int btnX = _pauseButton.Bounds.Origin.X;
        int btnY = _pauseButton.Bounds.Origin.Y;

       
        _sdl.SetRenderDrawColor(renderer, 255, 255, 255, 255);

       
        if (!_gameLogic.IsPaused)
        {
            PixelFont.DrawText(_sdl, renderer, "11", btnX, btnY, 5);
        }
        else
        {
           
            var stopSquare = new Rectangle<int>(new Vector2D<int>(btnX + 5, btnY + 5), new Vector2D<int>(30, 30));

            _sdl.RenderFillRect(renderer, ref stopSquare);
        }

        // AI-generated

        _sdl.RenderPresent(renderer);


    }


        
}