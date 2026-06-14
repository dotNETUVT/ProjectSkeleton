using System;
using Silk.NET.SDL;

namespace Blackjack.Rendering;

public interface IRenderable
{
    void Render(IntPtr renderer, Sdl sdl);
}

