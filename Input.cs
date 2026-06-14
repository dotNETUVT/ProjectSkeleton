using Silk.NET.SDL;

namespace TheAdventure;

public unsafe sealed class Input
{
    private readonly Sdl _sdl;
    private readonly Event _event;

    public Input(Sdl sdl)
    {
        _sdl = sdl;
        _event = new Event();
    }

    public bool ProcessInput()
    {
        var ev = _event;

        while (_sdl.PollEvent(ref ev) != 0)
        {
            if (ev.Type == (uint)EventType.Quit)
            {
                return true;
            }

            if (ev.Type == (uint)EventType.Windowevent && ev.Window.Event == (byte)WindowEventID.Close)
            {
                return true;
            }

            if (ev.Type == (uint)EventType.Keydown)
            {
                Console.WriteLine($"Key down: {(KeyCode)ev.Key.Keysym.Scancode}");
            }
        }

        return false;
    }

    public bool IsLeftPressed()
    {
        ReadOnlySpan<byte> keyboardState = new(_sdl.GetKeyboardState(null), (int)KeyCode.Count);
        return keyboardState[(int)KeyCode.Left] == 1;
    }

    public bool IsRightPressed()
    {
        ReadOnlySpan<byte> keyboardState = new(_sdl.GetKeyboardState(null), (int)KeyCode.Count);
        return keyboardState[(int)KeyCode.Right] == 1;
    }

    public bool IsDownPressed()
    {
        ReadOnlySpan<byte> keyboardState = new(_sdl.GetKeyboardState(null), (int)KeyCode.Count);
        return keyboardState[(int)KeyCode.Down] == 1;
    }
}