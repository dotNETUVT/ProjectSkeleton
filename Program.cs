using System.Diagnostics;
using Silk.NET.SDL;
using TheAdventure;
using TheAdventure.Models;
using SystemThread = System.Threading.Thread;

var sdl = new Sdl(new TheAdventure.SdlContext());

var initResult = sdl.Init(Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer);
if (initResult < 0)
    throw new SdlInitializationException("Failed to initialize SDL.");

ScoreBoard scores;
try
{
    scores = ScoreBoard.Load();
}
catch (SaveDataException ex)
{
    Console.Error.WriteLine($"Warning: could not load scores: {ex.Message}");
    scores = new ScoreBoard();
}

const int initialWidth = 1040;
const int initialHeight = 720;

using var gameWindow = new GameWindow(sdl, initialWidth, initialHeight, "Minesweeper");

var input = new Input(sdl);
var renderer = new GameRenderer(sdl, gameWindow);
using var engine = new Engine(renderer, input, scores);

engine.ShowMenu();

var quit = false;
var sw = Stopwatch.StartNew();

while (!quit)
{
    var deltaMs = sw.Elapsed.TotalMilliseconds;
    sw.Restart();

    quit = input.ProcessInput();
    if (quit)
        break;

    engine.ProcessFrame(deltaMs);
    engine.RenderFrame();

    SystemThread.Sleep(13);
}

sdl.Quit();
