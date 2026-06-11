namespace TheAdventure;

public class InputManager
{
    private readonly byte[] _keyStates = new byte[(int)KeyCode.Count];
    private readonly byte[] _mouseButtons = new byte[(int)MouseButton.Count];

    public int MouseX { get; private set; }
    public int MouseY { get; private set; }

    public bool IsKeyPressed(KeyCode code)
    {
        return _keyStates[(ushort)code] != 0;
    }

    public bool IsMouseButtonPressed(MouseButton button)
    {
        return _mouseButtons[(byte)button] != 0;
    }

    public void UpdateKeyState(ushort scanCode, bool pressed)
    {
        if (scanCode < _keyStates.Length)
        {
            _keyStates[scanCode] = (byte)(pressed ? 1 : 0);
        }
    }

    public void UpdateMouseButton(byte button, bool pressed)
    {
        if (button < _mouseButtons.Length)
        {
            _mouseButtons[button] = (byte)(pressed ? 1 : 0);
        }
    }

    public void UpdateMousePosition(int x, int y)
    {
        MouseX = x;
        MouseY = y;
    }
}
