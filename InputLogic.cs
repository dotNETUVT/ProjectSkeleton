using Silk.NET.SDL;
using SixLabors.ImageSharp.Metadata;
using System;

namespace NeonRider;

public class InputLogic
{
    private Sdl _sdl;

    public bool IsTurningLeft { get; private set; }
    public bool IsTurningRight { get; private set; }
    public bool IsEnterPressed { get; private set; }
    public bool IsEscapePressed { get; private set; }
    public bool IsUpPressed { get; private set; }
    public bool IsDownPressed {  get; private set; }

    public InputLogic(Sdl sdl)
    {
        _sdl = sdl;
    }

    public bool ProcessInput()
    {
        var ev = new Event();
        ReadOnlySpan<byte> keyboardState;

        unsafe
        {
            keyboardState = new(_sdl.GetKeyboardState(null), (int)KeyCode.Count);
        }

        IsTurningLeft = keyboardState[(byte)Scancode.ScancodeLeft] > 0;
        IsTurningRight = keyboardState[(byte)Scancode.ScancodeRight] > 0;
        
        IsEnterPressed = keyboardState[(byte)Scancode.ScancodeReturn] > 0;
        IsEscapePressed = keyboardState[(byte)Scancode.ScancodeEscape] > 0;

        IsUpPressed = keyboardState[(byte)Scancode.ScancodeUp] > 0;
        IsDownPressed = keyboardState[(byte)Scancode.ScancodeDown] > 0;

        while (_sdl.PollEvent(ref ev) != 0)
        {
            if (ev.Type == (uint)EventType.Quit) return true;
        }

        return false;
    }
}