using Silk.NET.SDL;
using TheAdventure.Core;

namespace TheAdventure;

public static class Program
{
    public static unsafe void Main()
    {
        var sdl = new Sdl(new SdlContext());

        if (sdl.Init(Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer)<0)
            throw new InvalidOperationException("Failed to initialize SDL.");

        IntPtr window = (IntPtr)sdl.CreateWindow(
            "The Adventure",
            Sdl.WindowposCentered,
            Sdl.WindowposCentered,
            GameLogic.WindowWidth,
            GameLogic.WindowHeight,
            (uint)WindowFlags.Shown
        );

        if (window==IntPtr.Zero)
            throw new Exception("Failed to create window.");

        IntPtr renderer = (IntPtr)sdl.CreateRenderer(
            (Window*)window,
            -1,
            (uint)RendererFlags.Accelerated
        );

        if (renderer==IntPtr.Zero)
            throw new Exception("Failed to create renderer.");

        sdl.RenderSetVSync((Renderer*)renderer, 1);

        GameLogic gameLogic = new GameLogic();
        InputLogic inputLogic = new InputLogic(sdl, gameLogic);
        GameRenderer gameRenderer = new GameRenderer(sdl, renderer, gameLogic);
        AudioManager audioManager = new AudioManager();

        bool quit = false;

        while (!quit)
        {
            quit = inputLogic.ProcessInput();
            
            if (gameLogic.Update())
                quit = true;
            audioManager.Update(gameLogic);
            gameRenderer.Render();
        }
        audioManager.Dispose();
        sdl.DestroyRenderer((Renderer*)renderer);
        sdl.DestroyWindow((Window*)window);
        sdl.Quit();
    }
}