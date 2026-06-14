namespace TheAdventure.Game.Input;

public readonly record struct InputSnapshot(
    bool FlapPressed,
    bool RestartPressed,
    bool QuitPressed);
