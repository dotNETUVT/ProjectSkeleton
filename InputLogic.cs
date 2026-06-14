using Silk.NET.Core;
using Silk.NET.SDL; 
namespace TheAdventure;

public class InputLogic
{
    public void ProcessKeyBord(Event sdlEvent, GameLogic logic)
    {
        if (sdlEvent.Type != (uint)EventType.Keydown) return; 
        
        KeyCode pressedKey = (KeyCode)sdlEvent.Key.Keysym.Scancode;

        switch (pressedKey)
        {
            case KeyCode.Up:
            case KeyCode.W:
                if (logic.CurrentDirection.Y == 1) break; 
            
                logic.CurrentDirection = new System.Drawing.Point(0, -1);

            break; 
                
            case KeyCode.Down:
            case KeyCode.S:
                if (logic.CurrentDirection.Y == -1) break; 
                
                logic.CurrentDirection = new System.Drawing.Point(0, 1); 

            break;

            case KeyCode.Left:
            case KeyCode.A:
                if (logic.CurrentDirection.X == 1) break; 
                
                logic.CurrentDirection = new System.Drawing.Point(-1, 0);

            break;

            case KeyCode.Right:
            case KeyCode.D:
                if (logic.CurrentDirection.X == -1) break; 
                
                logic.CurrentDirection = new System.Drawing.Point(1, 0);

            break;

            case KeyCode.Space:
            case KeyCode.Return:
                if (!logic.GameOver) break; 
                
                logic.RestartGame();

            break;

            case KeyCode.R:
                
                logic.RestartGame();

            break;
        }
    }
}