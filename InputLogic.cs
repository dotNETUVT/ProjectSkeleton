using Silk.NET.SDL;

namespace TheAdventure;

public sealed class InputLogic
{
    private readonly Sdl _sdl;
    private readonly GameLogic _gameLogic;
    private Event _event;

    public InputLogic(Sdl sdl, GameLogic gameLogic)
    {
        _sdl = sdl;
        _gameLogic = gameLogic;
    }

    public bool ProcessInput()
    {
        while (_sdl.PollEvent(ref _event) != 0)
        {
            if (_event.Type == (uint)EventType.Quit)
            {
                return true;
            }

            switch (_event.Type)
            {
                case (uint)EventType.Keydown:
                    return ProcessKeyDown((KeyCode)_event.Key.Keysym.Scancode);
                case (uint)EventType.Windowevent:
                    ProcessWindowEvent();
                    break;
            }
        }

        return false;
    }

    private bool ProcessKeyDown(KeyCode keyCode)
    {
        return keyCode switch
        {
            KeyCode.Escape => true,
            KeyCode.R => RestartGame(),
            KeyCode.Up or KeyCode.W => MovePlayer(Direction.Up),
            KeyCode.Down or KeyCode.S => MovePlayer(Direction.Down),
            KeyCode.Left or KeyCode.A => MovePlayer(Direction.Left),
            KeyCode.Right or KeyCode.D => MovePlayer(Direction.Right),
            _ => false,
        };
    }

    private bool MovePlayer(Direction direction)
    {
        _gameLogic.TryMovePlayer(direction);
        return false;
    }

    private bool RestartGame()
    {
        _gameLogic.Restart();
        return false;
    }

    private unsafe void ProcessWindowEvent()
    {
        if (_event.Window.Event == (byte)WindowEventID.TakeFocus)
        {
            _sdl.SetWindowInputFocus(_sdl.GetWindowFromID(_event.Window.WindowID));
        }
    }
}

