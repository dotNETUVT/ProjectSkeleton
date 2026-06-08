using System.Diagnostics;
using Silk.NET.SDL;

namespace TheAdventure;

public static class Program
{
    private const int WindowWidth= 800;
    private const int WindowHeight=800;

    public static void Main()
    {
        var sdl=new Sdl(new SdlContext());
        var sdlInitResult=sdl.Init(
            Sdl.InitVideo |
            Sdl.InitAudio |
            Sdl.InitEvents |
            Sdl.InitTimer |
            Sdl.InitGamecontroller |
            Sdl.InitJoystick
        );

        if (sdlInitResult< 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

        IntPtr window;

        unsafe
        {
            window=(IntPtr)sdl.CreateWindow(
                "F1 Pit Lane Dodge",
                Sdl.WindowposUndefined,
                Sdl.WindowposUndefined,
                WindowWidth,
                WindowHeight,
                (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi
            );

            if (window==IntPtr.Zero)
            {
                var ex = sdl.GetErrorAsException();
                if (ex is not null){
                    throw ex;
                }
                throw new InvalidOperationException("Failed to create window.");
            }
        }

        IntPtr renderer;

        unsafe
        {
            renderer=(IntPtr)sdl.CreateRenderer(
                (Window*)window,
                -1,
                (uint)RendererFlags.Accelerated
            );

            sdl.RenderSetVSync((Renderer*)renderer, 1);
        }

        if (renderer==IntPtr.Zero)
        {
            var ex =sdl.GetErrorAsException();

            if (ex is not null){
                throw ex;
            }
            throw new InvalidOperationException("Failed to create renderer.");
        }
        var ev =new Event();
        var timer=Stopwatch.StartNew();
        var game=new Game(WindowWidth, WindowHeight);
        game.InitializeAsync().GetAwaiter().GetResult();

        var quit=false;

        while (!quit){
            while (sdl.PollEvent(ref ev)!= 0)
            {
                if (ev.Type==(uint)EventType.Quit)
                {
                    quit=true;
                }
            }

            ReadOnlySpan<byte> keyboardState;
            unsafe
            {
                keyboardState=new ReadOnlySpan<byte>(
                    sdl.GetKeyboardState(null),
                    (int)KeyCode.Count
                );
            }

            var elapsed=timer.Elapsed;
            timer.Restart();
            var deltaSeconds=MathF.Min((float)elapsed.TotalSeconds, 0.05f);
            var input=ReadInput(keyboardState);

            if (input.Quit) {
                quit= true;
            }
            game.SetInputForFrame(input);
            game.HandleInput(input);
            game.Update(deltaSeconds);
            unsafe
            {
                game.Render(sdl,(Renderer*)renderer);}

            Console.Title=game.WindowTitle;
        }

        game.DisposeAsync().AsTask().GetAwaiter().GetResult();

        unsafe
        {
            sdl.DestroyRenderer((Renderer*)renderer);
            sdl.DestroyWindow((Window*)window);}

        sdl.Quit();
    }
    private static InputState ReadInput(ReadOnlySpan<byte> keyboardState)
    {
        return new InputState(
            MoveLeft: IsPressed(keyboardState, KeyCode.A) || IsPressed(keyboardState, KeyCode.Left),
            MoveRight: IsPressed(keyboardState, KeyCode.D) || IsPressed(keyboardState, KeyCode.Right),
            Accelerate: IsPressed(keyboardState, KeyCode.W) || IsPressed(keyboardState, KeyCode.Up),
            Brake: IsPressed(keyboardState, KeyCode.S) || IsPressed(keyboardState, KeyCode.Down),
            Start: IsPressed(keyboardState, KeyCode.Return) || IsPressed(keyboardState, KeyCode.Space),
            Restart: IsPressed(keyboardState, KeyCode.R),
            Quit: IsPressed(keyboardState, KeyCode.Escape)
        );}

    private static bool IsPressed(ReadOnlySpan<byte> keyboardState, KeyCode keyCode){
        return keyboardState[(int)keyCode] > 0; }
}