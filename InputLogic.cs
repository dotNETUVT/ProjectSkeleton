using Silk.NET.SDL;
using TheAdventure.Models;

namespace TheAdventure;

public class InputLogic
{
    private readonly Sdl _sdl;

    private bool _quit;
    private bool _restart;
    private Direction? _direction;

    public InputLogic(Sdl sdl)
    {
        _sdl = sdl;
    }

    public bool QuitRequested { get { return _quit; } }
    public bool RestartRequested { get { return _restart; } }
    public Direction? RequestedDirection { get { return _direction; } }

    public void ProcessInput()
    {
        _restart = false;
        _direction = null;

        Event sdlEvent = new Event();
        while (_sdl.PollEvent(ref sdlEvent) != 0)
        {
            if (sdlEvent.Type == (uint)EventType.Quit)
            {
                _quit = true;
            }
            else if (sdlEvent.Type == (uint)EventType.Keydown)
            {
                KeyCode pressedKey = (KeyCode)sdlEvent.Key.Keysym.Scancode;
                ReadKey(pressedKey);
            }
        }
    }

    private void ReadKey(KeyCode key)
    {
        if (key == KeyCode.Escape)
        {
            _quit = true;
        }
        else if (key == KeyCode.R)
        {
            _restart = true;
        }
        else if (key == KeyCode.Up || key == KeyCode.W)
        {
            _direction = Direction.Up;
        }
        else if (key == KeyCode.Down || key == KeyCode.S)
        {
            _direction = Direction.Down;
        }
        else if (key == KeyCode.Left || key == KeyCode.A)
        {
            _direction = Direction.Left;
        }
        else if (key == KeyCode.Right || key == KeyCode.D)
        {
            _direction = Direction.Right;
        }
    }
}