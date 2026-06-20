using System.Diagnostics;
using Silk.NET.SDL;
using TheAdventure;
using TheAdventure.Rendering;
using TheAdventure.Services;

using AppKeyCode = TheAdventure.KeyCode;
using AppSdlCtx = TheAdventure.SdlContext;

var sdl = new Sdl(new AppSdlCtx());

var sdlInitResult = sdl.Init(Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer);
if (sdlInitResult < 0)
    throw new InvalidOperationException($"Failed to initialise SDL: {sdl.GetErrorAsException()?.Message}");

const int WindowWidth = 900;
const int WindowHeight = 800;

IntPtr window;
unsafe
{
    window = (IntPtr)sdl.CreateWindow(
        "Dungeon Escape",
        Sdl.WindowposUndefined,
        Sdl.WindowposUndefined,
        WindowWidth,
        WindowHeight,
        (uint)(WindowFlags.Resizable | WindowFlags.AllowHighdpi));

    if (window == IntPtr.Zero)
    {
        var exception = sdl.GetErrorAsException();
        if (exception is not null)
            throw exception;

        throw new InvalidOperationException("Failed to create window.");
    }
}

IntPtr renderer;
unsafe
{
    renderer = (IntPtr)sdl.CreateRenderer(
        (Window*)window,
        -1,
        (uint)RendererFlags.Accelerated);
}

if (renderer == IntPtr.Zero)
{
    var exception = sdl.GetErrorAsException();
    if (exception is not null)
        throw exception;

    throw new InvalidOperationException("Failed to create renderer.");
}

unsafe
{
    sdl.RenderSetVSync((Renderer*)renderer, 1);
}

using var sdlRenderer = new SdlRenderer(sdl, renderer);
var scoreService = new ScoreService();
var game = new Game(sdlRenderer, scoreService);
await game.InitialiseAsync();

var previousEnter = false;
var previousEscape = false;
var timer = Stopwatch.StartNew();
var ev = new Event();
var quit = false;

while (!quit && !game.ShouldQuit)
{
    while (sdl.PollEvent(ref ev) != 0)
    {
        if (ev.Type == (uint)EventType.Quit)
        {
            quit = true;
            break;
        }
    }

    var elapsed = timer.Elapsed;
    timer.Restart();

    bool up;
    bool down;
    bool left;
    bool right;
    bool enter;
    bool escape;

    unsafe
    {
        var keyboardState = new ReadOnlySpan<byte>(
            sdl.GetKeyboardState(null),
            (int)AppKeyCode.Count);

        up = keyboardState[(int)AppKeyCode.Up] > 0 || keyboardState[(int)AppKeyCode.W] > 0;
        down = keyboardState[(int)AppKeyCode.Down] > 0 || keyboardState[(int)AppKeyCode.S] > 0;
        left = keyboardState[(int)AppKeyCode.Left] > 0 || keyboardState[(int)AppKeyCode.A] > 0;
        right = keyboardState[(int)AppKeyCode.Right] > 0 || keyboardState[(int)AppKeyCode.D] > 0;
        enter = keyboardState[(int)AppKeyCode.Return] > 0;
        escape = keyboardState[(int)AppKeyCode.Escape] > 0;
    }

    var enterPressed = enter && !previousEnter;
    var escapePressed = escape && !previousEscape;
    previousEnter = enter;
    previousEscape = escape;

    game.HandleInput(up, down, left, right, enterPressed, escapePressed);
    game.Update(elapsed.TotalMilliseconds);
    game.Render(WindowWidth, WindowHeight);
}

await game.WaitForPendingSaveAsync();

unsafe
{
    sdl.DestroyRenderer((Renderer*)renderer);
    sdl.DestroyWindow((Window*)window);
}

sdl.Quit();
