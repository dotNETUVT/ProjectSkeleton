using Silk.NET.SDL;

namespace TheAdventure;

internal sealed record GameInputState(
    bool MoveUp,
    bool MoveDown,
    bool NavigateUp,
    bool NavigateDown,
    bool Select,
    bool Back,
    bool Restart,
    bool Quit);

internal sealed class InputHandler
{
    private bool _wasMoveUpPressed;
    private bool _wasMoveDownPressed;
    private bool _wasSelectPressed;
    private bool _wasBackPressed;
    private bool _wasRestartPressed;

    public GameInputState Process(ReadOnlySpan<byte> keyboardState, Event currentEvent)
    {
        var moveUp = IsPressed(keyboardState, KeyCode.W) || IsPressed(keyboardState, KeyCode.Up);
        var moveDown = IsPressed(keyboardState, KeyCode.S) || IsPressed(keyboardState, KeyCode.Down);
        var select = IsPressed(keyboardState, KeyCode.Return) || IsPressed(keyboardState, KeyCode.Space);
        var back = IsPressed(keyboardState, KeyCode.Escape);
        var restart = IsPressed(keyboardState, KeyCode.R);
        var quit = currentEvent.Type == (uint)EventType.Quit;

        var navigateUp = moveUp && !_wasMoveUpPressed;
        var navigateDown = moveDown && !_wasMoveDownPressed;
        var selectPressed = select && !_wasSelectPressed;
        var backPressed = back && !_wasBackPressed;
        var restartPressed = restart && !_wasRestartPressed;

        _wasMoveUpPressed = moveUp;
        _wasMoveDownPressed = moveDown;
        _wasSelectPressed = select;
        _wasBackPressed = back;
        _wasRestartPressed = restart;

        return new GameInputState(moveUp, moveDown, navigateUp, navigateDown, selectPressed, backPressed, restartPressed, quit);
    }

    private static bool IsPressed(ReadOnlySpan<byte> keyboardState, KeyCode key)
    {
        return keyboardState[(int)key] > 0;
    }
}
