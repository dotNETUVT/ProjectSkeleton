using Microsoft.Xna.Framework.Input;

namespace CatGame.Components;

/// <summary>Translates keyboard state into named game actions.</summary>
public class InputHandler
{
    public bool IsMovingLeft(KeyboardState state) =>
        state.IsKeyDown(Keys.Left) || state.IsKeyDown(Keys.A);

    public bool IsMovingRight(KeyboardState state) =>
        state.IsKeyDown(Keys.Right) || state.IsKeyDown(Keys.D);

    public bool IsShooting(KeyboardState state) =>
        state.IsKeyDown(Keys.Z) || state.IsKeyDown(Keys.LeftControl);
}
