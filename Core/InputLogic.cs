using Silk.NET.SDL;

namespace TheAdventure.Core;

public class InputLogic
{
    private readonly Sdl _sdl;
    private readonly GameLogic _gameLogic;

    public InputLogic(Sdl sdl,GameLogic gameLogic)
    {
        _sdl = sdl;
        _gameLogic = gameLogic;
    }

    public bool ProcessInput()
    {
        Event ev = new Event();

        while (_sdl.PollEvent(ref ev)!=0)
        {
            if (ev.Type==(uint)EventType.Quit)
                return true;

            if (ev.Type==(uint)EventType.Mousemotion)
                _gameLogic.UpdateMousePosition(ev.Motion.X,ev.Motion.Y);

            if (ev.Type==(uint)EventType.Mousebuttondown)
            {
                if (ev.Button.Button==1)
                    _gameLogic.HandleLeftClick(ev.Button.X,ev.Button.Y);

                if (ev.Button.Button==3)
                    _gameLogic.HandleRightClick(ev.Button.X,ev.Button.Y);
            }
        }

        return false;
    }
}