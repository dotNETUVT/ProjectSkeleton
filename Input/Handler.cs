namespace Snake.Input;

public static class Handler
{
    public static UserAction KeyToAction(KeyCode key) => key switch
    {
        KeyCode.W => UserAction.Up,
        KeyCode.Up => UserAction.Up, 
        KeyCode.A => UserAction.Left,
        KeyCode.Left => UserAction.Left,
        KeyCode.S => UserAction.Down,
        KeyCode.Down => UserAction.Down,
        KeyCode.D => UserAction.Right,
        KeyCode.Right => UserAction.Right,
        KeyCode.Space => UserAction.Speed,
        _ => UserAction.None
    };
}