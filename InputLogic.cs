using Silk.NET.SDL;

namespace TheAdventure;

public class InputLogic
{
    public bool MoveUp { get; private set; }
    public bool MoveDown { get; private set; }
    public bool MoveLeft { get; private set; }
    public bool MoveRight { get; private set; }
    public bool Shoot { get; private set; }
    public int MouseX { get; private set; }
    public int MouseY { get; private set; }
    public bool PressedEscape { get; private set; }
    public bool IsMouseDown { get; private set; }
    public bool WasMouseDown { get; private set; }
    public bool QuitRequested { get; private set; }
    public bool Key1 { get; private set; }
    public bool Key2 { get; private set; }
    public bool Key3 { get; private set; }
    
    private bool _wasMouseDownPrev = false;
    
    public void Update(ReadOnlySpan<byte> keyboardState, Span<byte> mouseButtonStates, 
                       int mouseX, int mouseY, bool escapePressed)
    {
        MoveUp = keyboardState[(int)KeyCode.W] == 1 || keyboardState[(int)KeyCode.Up] == 1;
        MoveDown = keyboardState[(int)KeyCode.S] == 1 || keyboardState[(int)KeyCode.Down] == 1;
        MoveLeft = keyboardState[(int)KeyCode.A] == 1 || keyboardState[(int)KeyCode.Left] == 1;
        MoveRight = keyboardState[(int)KeyCode.D] == 1 || keyboardState[(int)KeyCode.Right] == 1;
        
        Key1 = keyboardState[(int)KeyCode.One] == 1;
        Key2 = keyboardState[(int)KeyCode.Two] == 1;
        Key3 = keyboardState[(int)KeyCode.Three] == 1;

        PressedEscape = escapePressed;

        MouseX = mouseX;
        MouseY = mouseY;
        
        WasMouseDown = _wasMouseDownPrev;
        IsMouseDown = mouseButtonStates[(byte)MouseButton.Primary] == 1;
        _wasMouseDownPrev = IsMouseDown;
        Shoot = IsMouseDown;

        QuitRequested = false;
    }
}