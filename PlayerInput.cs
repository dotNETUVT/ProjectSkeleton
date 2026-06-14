namespace TheAdventure;

public sealed class PlayerInput
{
    private readonly HashSet<KeyCode> _pressedThisFrame = [];

    public double HorizontalAxis { get; private set; }

    public bool ShootPressed => _pressedThisFrame.Contains(KeyCode.Space);

    public bool ShootHeld { get; private set; }

    public bool RestartPressed => _pressedThisFrame.Contains(KeyCode.R) || _pressedThisFrame.Contains(KeyCode.Return);

    public bool StartPressed => _pressedThisFrame.Contains(KeyCode.Space);

    public void BeginFrame()
    {
        _pressedThisFrame.Clear();
    }

    public void Press(KeyCode key)
    {
        _pressedThisFrame.Add(key);
    }

    public void ReadContinuousKeys(ReadOnlySpan<byte> keyboardState)
    {
        var left = IsPressed(keyboardState, KeyCode.Left) || IsPressed(keyboardState, KeyCode.A);
        var right = IsPressed(keyboardState, KeyCode.Right) || IsPressed(keyboardState, KeyCode.D);
        ShootHeld = IsPressed(keyboardState, KeyCode.Space);

        HorizontalAxis = (left, right) switch
        {
            (true, false) => -1,
            (false, true) => 1,
            _ => 0
        };
    }

    private static bool IsPressed(ReadOnlySpan<byte> keyboardState, KeyCode key)
    {
        return keyboardState[(int)key] > 0;
    }
}
