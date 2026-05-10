using Silk.NET.SDL;

namespace TheAdventure;

public sealed unsafe class Input(Sdl sdl)
{
    public event EventHandler<(int X, int Y)>? OnLeftClick;
    public event EventHandler<(int X, int Y)>? OnRightClick;
    public event EventHandler<(int NewWidth, int NewHeight)>? OnWindowResize;
    public event Action? OnRestartPressed;
    public event Action<int>? OnDifficultyKey;

    public bool ProcessInput()
    {
        var ev = new Event();
        while (sdl.PollEvent(ref ev) != 0)
        {
            switch (ev.Type)
            {
                case (uint)EventType.Quit:
                    return true;

                case (uint)EventType.Windowevent
                    when ev.Window.Event == (byte)WindowEventID.SizeChanged:
                    OnWindowResize?.Invoke(this, (ev.Window.Data1, ev.Window.Data2));
                    break;

                case (uint)EventType.Windowevent
                    when ev.Window.Event == (byte)WindowEventID.TakeFocus:
                    sdl.SetWindowInputFocus(sdl.GetWindowFromID(ev.Window.WindowID));
                    break;

                case (uint)EventType.Mousebuttondown:
                    switch (ev.Button.Button)
                    {
                        case (byte)MouseButton.Primary:
                            OnLeftClick?.Invoke(this, (ev.Button.X, ev.Button.Y));
                            break;
                        case (byte)MouseButton.Secondary:
                            OnRightClick?.Invoke(this, (ev.Button.X, ev.Button.Y));
                            break;
                    }
                    break;

                case (uint)EventType.Keydown:
                    HandleKey(ev.Key.Keysym.Scancode);
                    break;
            }
        }

        return false;
    }

    private void HandleKey(Scancode scancode)
    {
        switch ((KeyCode)(ushort)scancode)
        {
            case KeyCode.R:
                OnRestartPressed?.Invoke();
                break;
            case KeyCode.One:
                OnDifficultyKey?.Invoke(1);
                break;
            case KeyCode.Two:
                OnDifficultyKey?.Invoke(2);
                break;
            case KeyCode.Three:
                OnDifficultyKey?.Invoke(3);
                break;
        }
    }
}
