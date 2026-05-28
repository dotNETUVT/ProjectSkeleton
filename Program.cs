using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Silk.NET.SDL;
using Silk.NET.Maths;

namespace TheAdventure;

// --- GAME LOGIC ---
// AI-generated
public class GameStateException : Exception { public GameStateException(string message) : base(message) { } }

public abstract class GameObject
{
    public float X { get; set; }
    public float Y { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }

    protected GameObject(float x, float y, int width, int height)
    {
        X = x; Y = y; Width = width; Height = height;
    }

    public abstract unsafe void Render(Sdl sdl, Renderer* renderer);

    public bool Intersects(GameObject other)
    {
        return !(other.X > X + Width || 
                 other.X + other.Width < X || 
                 other.Y > Y + Height || 
                 other.Y + other.Height < Y);
    }
}

public class Basket : GameObject
{
    public const float Speed = 500f;
    public Basket(float x, float y) : base(x, y, 80, 20) { }

    public override unsafe void Render(Sdl sdl, Renderer* renderer)
    {
        sdl.SetRenderDrawColor(renderer, 139, 69, 19, 255);
        var rect = new Rectangle<int>((int)X, (int)Y, Width, Height);
        sdl.RenderFillRect(renderer, ref rect);

        sdl.SetRenderDrawColor(renderer, 101, 67, 33, 255);
        var rim = new Rectangle<int>((int)X - 4, (int)Y, Width + 8, 6);
        sdl.RenderFillRect(renderer, ref rim);
    }
}

public class Apple : GameObject
{
    public const float FallSpeed = 250f;
    public bool IsCaught { get; set; }
    public bool IsMissed { get; set; }

    public Apple(float x, float y) : base(x, y, 20, 20) { }

    public override unsafe void Render(Sdl sdl, Renderer* renderer)
    {
        sdl.SetRenderDrawColor(renderer, 220, 20, 60, 255);
        var rect = new Rectangle<int>((int)X, (int)Y, Width, Height);
        sdl.RenderFillRect(renderer, ref rect);

        sdl.SetRenderDrawColor(renderer, 50, 205, 50, 255);
        var leaf = new Rectangle<int>((int)X + Width / 2 - 4, (int)Y - 6, 8, 6);
        sdl.RenderFillRect(renderer, ref leaf);
    }
}

// Clasa pentru efectul de Artificii
public class Particle
{
    public float X { get; set; }
    public float Y { get; set; }
    public float VX { get; set; }
    public float VY { get; set; }
    public byte R { get; set; }
    public byte G { get; set; }
    public byte B { get; set; }
    public float Life { get; set; }
}
// end AI-generated

public static class Program
{
    private const string SaveFile = "highscore.txt";

    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());
        var timer = new Stopwatch();

        ReadOnlySpan<byte> keyboardState;
        unsafe { keyboardState = new(sdl.GetKeyboardState(null), (int)KeyCode.Count); }

        var ev = new Event();
        var sdlInitResult = sdl.Init(Sdl.InitVideo | Sdl.InitEvents);
        if (sdlInitResult < 0) throw new InvalidOperationException("Failed to initialize SDL.");

        IntPtr window;
        unsafe
        {
            window = (IntPtr)sdl.CreateWindow("Apple Catcher", Sdl.WindowposUndefined, Sdl.WindowposUndefined, 800, 600, (uint)WindowFlags.Shown);
            if (window == IntPtr.Zero) throw new Exception("Failed to create window.");
        }

        IntPtr renderer;
        unsafe
        {
            renderer = (IntPtr)sdl.CreateRenderer((Window*)window, -1, (uint)RendererFlags.Accelerated);
            if (renderer == IntPtr.Zero) throw new Exception("Failed to create renderer.");
        }

        // --- STAREA JOCULUI ---
        int score = 0;
        int missed = 0;
        int highScore = LoadHighScore();
        bool isGameOver = false;
        bool isGameWon = false;

        var basket = new Basket(360, 530); 
        var apples = new List<Apple>();
        var particles = new List<Particle>(); // Lista pentru artificii
        var random = new Random();
        double timeSinceLastApple = 0;

        timer.Start();

        bool quit = false;
        while (!quit)
        {
            var deltaTime = timer.Elapsed.TotalSeconds;
            timer.Restart();

            // 1. INPUT & EVENTS
            while (sdl.PollEvent(ref ev) != 0)
            {
                if (ev.Type == (uint)EventType.Quit) quit = true;
            }

            // --- 2. UPDATE LOGIC ---
            if (!isGameOver && !isGameWon)
            {
                // Joc Normal
                if (keyboardState[(int)KeyCode.Left] == 1) basket.X -= (float)(Basket.Speed * deltaTime);
                if (keyboardState[(int)KeyCode.Right] == 1) basket.X += (float)(Basket.Speed * deltaTime);

                if (basket.X < 0) basket.X = 0;
                if (basket.X > 800 - basket.Width) basket.X = 800 - basket.Width;

                timeSinceLastApple += deltaTime;
                if (timeSinceLastApple > 1.0) 
                {
                    apples.Add(new Apple(random.Next(0, 800 - 20), -20));
                    timeSinceLastApple = 0;
                }

                foreach (var apple in apples)
                {
                    apple.Y += (float)(Apple.FallSpeed * deltaTime);

                    if (apple.Intersects(basket))
                    {
                        apple.IsCaught = true;
                        score++;
                        Console.WriteLine($"Prins! Scor: {score}");
                    }
                    else if (apple.Y > 550)
                    {
                        apple.IsMissed = true;
                        missed++;
                        Console.WriteLine($"Ratat! Total ratate: {missed}");
                    }
                }

                apples.RemoveAll(a => a is { IsCaught: true } || a is { IsMissed: true });

                if (score >= 20)
                {
                    isGameWon = true;
                    SaveHighScore(score, highScore);
                    Console.WriteLine("VICTORIE! Ai prins 20 de mere!");
                }
                else if (missed >= 3)
                {
                    isGameOver = true;
                    SaveHighScore(score, highScore);
                    Console.WriteLine($"AI PIERDUT! Scorul tau: {score}. Highscore: {Math.Max(score, highScore)}");
                }
            }
            else if (isGameWon)
            {
                // LOGICA PENTRU ARTIFICII
                // Sansa mica in fiecare cadru sa apara o explozie noua
                if (random.NextDouble() < 0.03) 
                {
                    float startX = random.Next(100, 700);
                    float startY = random.Next(100, 400);
                    byte rColor = (byte)random.Next(100, 255);
                    byte gColor = (byte)random.Next(100, 255);
                    byte bColor = (byte)random.Next(100, 255);

                    // Generam 60 de "scantei"
                    for (int i = 0; i < 60; i++) 
                    {
                        particles.Add(new Particle {
                            X = startX, Y = startY,
                            VX = (float)((random.NextDouble() - 0.5) * 600), // Viteza explozie
                            VY = (float)((random.NextDouble() - 0.5) * 600),
                            R = rColor, G = gColor, B = bColor,
                            Life = (float)(random.NextDouble() * 1.5 + 0.5) // Traiesc intre 0.5s si 2s
                        });
                    }
                }

                // Fizica particulelor
                foreach (var p in particles)
                {
                    p.X += (float)(p.VX * deltaTime);
                    p.Y += (float)(p.VY * deltaTime);
                    p.VY += (float)(300 * deltaTime); // Gravitatia le trage in jos
                    p.Life -= (float)deltaTime;
                }
                particles.RemoveAll(p => p.Life <= 0); // Stergem particulele "moarte"
            }

            // --- 3. RENDER ---
            unsafe
            {
                var r = (Renderer*)renderer;

                if (isGameWon)
                {
                    // Cer de noapte (Dark Blue)
                    sdl.SetRenderDrawColor(r, 10, 10, 30, 255);
                    sdl.RenderClear(r);

                    // Randam Artificiile
                    foreach (var p in particles)
                    {
                        sdl.SetRenderDrawColor(r, p.R, p.G, p.B, 255);
                        var prect = new Rectangle<int>((int)p.X, (int)p.Y, 4, 4);
                        sdl.RenderFillRect(r, ref prect);
                    }
                }
                else if (isGameOver)
                {
                    // Ecran rosu intunecat (Game Over)
                    sdl.SetRenderDrawColor(r, 139, 0, 0, 255);
                    sdl.RenderClear(r);

                    // Desenam un X urias din cuburi
                    sdl.SetRenderDrawColor(r, 0, 0, 0, 255);
                    for (int i = 0; i < 20; i++)
                    {
                        var rect1 = new Rectangle<int>(210 + i * 20, 110 + i * 20, 20, 20);
                        var rect2 = new Rectangle<int>(590 - i * 20, 110 + i * 20, 20, 20);
                        sdl.RenderFillRect(r, ref rect1);
                        sdl.RenderFillRect(r, ref rect2);
                    }
                }
                else
                {
                    // Cerul normal
                    sdl.SetRenderDrawColor(r, 135, 206, 235, 255);
                    sdl.RenderClear(r);

                    // Pamantul
                    sdl.SetRenderDrawColor(r, 34, 139, 34, 255);
                    var ground = new Rectangle<int>(0, 550, 800, 50);
                    sdl.RenderFillRect(r, ref ground);

                    basket.Render(sdl, r);
                    foreach (var apple in apples) apple.Render(sdl, r);

                    // Bara de scor
                    sdl.SetRenderDrawColor(r, 100, 100, 100, 255); 
                    var scoreBg = new Rectangle<int>(20, 20, 200, 20);
                    sdl.RenderFillRect(r, ref scoreBg);

                    sdl.SetRenderDrawColor(r, 255, 215, 0, 255); 
                    int fillWidth = (int)((Math.Min(score, 20) / 20.0f) * 200);
                    var scoreFill = new Rectangle<int>(20, 20, fillWidth, 20);
                    sdl.RenderFillRect(r, ref scoreFill);

                    // Vietile
                    int lives = 3 - missed;
                    for (int i = 0; i < 3; i++)
                    {
                        if (i < lives) sdl.SetRenderDrawColor(r, 220, 20, 60, 255); 
                        else sdl.SetRenderDrawColor(r, 100, 100, 100, 255); 

                        var lifeRect = new Rectangle<int>(750 - (i * 30), 20, 20, 20);
                        sdl.RenderFillRect(r, ref lifeRect);
                    }
                }

                sdl.RenderPresent(r);
            }
        }

        unsafe
        {
            sdl.DestroyRenderer((Renderer*)renderer);
            sdl.DestroyWindow((Window*)window);
        }
        sdl.Quit();
    }

    private static int LoadHighScore()
    {
        try
        {
            if (File.Exists(SaveFile))
            {
                var text = File.ReadAllText(SaveFile);
                if (int.TryParse(text, out int savedScore)) return savedScore;
            }
        }
        catch (Exception) { }
        return 0;
    }

    private static void SaveHighScore(int score, int currentHighScore)
    {
        if (score > currentHighScore)
        {
            File.WriteAllText(SaveFile, score.ToString());
        }
    }
}