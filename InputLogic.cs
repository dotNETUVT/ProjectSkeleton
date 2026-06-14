using Silk.NET.SDL;
using System;
using TheAdventure.Models;

namespace TheAdventure;

public class InputLogic
{
    private readonly Sdl _sdl;
    private readonly GameLogic _gameLogic;
    private readonly UiButton _pauseButton;
      
    public InputLogic(Sdl sdl, GameLogic gameLogic, UiButton pauseButton)
    {
        _sdl = sdl;
        _gameLogic = gameLogic;
        _pauseButton = pauseButton;
    }

    public unsafe bool ProcessInput()
    {
        Event ev = new Event();
        while (_sdl.PollEvent(ref ev) != 0)
        {
            if (ev.Type == (uint)EventType.Quit) return true;

            switch (ev.Type)
            {
                case (uint)EventType.Keydown:
                    var scancode = (uint)ev.Key.Keysym.Scancode;

                   
                    Action kodDoOdpalenia = scancode switch
                    {
                        (uint)TheAdventure.KeyCode.Up => () => _gameLogic.ChangeDirection(Direction.Up),
                        (uint)TheAdventure.KeyCode.Down => () => _gameLogic.ChangeDirection(Direction.Down),
                        (uint)TheAdventure.KeyCode.Left => () => _gameLogic.ChangeDirection(Direction.Left),
                        (uint)TheAdventure.KeyCode.Right => () => _gameLogic.ChangeDirection(Direction.Right),
                        (uint)TheAdventure.KeyCode.Escape => () => _gameLogic.TogglePause(),

                       
                        (uint)TheAdventure.KeyCode.Space when _gameLogic.IsGameOver => () => _gameLogic.ResetGame(),

                       
                        _ => () => { } 
                    };

                   
                    kodDoOdpalenia();
                    break;

                case (uint)EventType.Mousebuttondown:
                    
                    if (_pauseButton.IsClicked(ev.Button.X, ev.Button.Y))
                    {
                        _gameLogic.TogglePause();
                    }
                    break;
            }
        }
        return false;
    }
}