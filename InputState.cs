namespace TheAdventure;

public readonly record struct InputState(
    bool MoveLeft,
    bool MoveRight,
    bool Accelerate,
    bool Brake,
    bool Start,
    bool Restart,
    bool Quit
);