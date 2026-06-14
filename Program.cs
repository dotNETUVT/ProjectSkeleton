using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Silk.NET.SDL;

namespace TheAdventure;

public static class Program
{
    private static readonly string[] Words =
    {
        "ABOUT", "BEACH", "CHAIR", "DANCE", "EARTH",
        "FAITH", "GRACE", "HAPPY", "IMAGE", "JUICE",
        "KNIFE", "LIGHT", "MONEY", "NIGHT", "OCEAN",
        "PEACE", "QUEEN", "RIVER", "SLEEP", "TIGER",
        "UNDER", "VOICE", "WATER", "EXTRA", "YOUNG",
        "BLACK", "CLOUD", "DREAM", "EVERY", "FLAME",
        "GRAND", "HEART", "INPUT", "JOINT", "KNOWN",
        "LARGE", "MEDIA", "NORTH", "OFTEN", "PLANT",
        "QUICK", "ROUND", "SMALL", "TRAIN", "UNION",
        "VALID", "WATCH", "EXIST", "YIELD", "ZONES",
        "BREAD", "CLEAN", "DRINK", "EAGLE", "FRESH",
        "GLOBE", "HORSE", "INDEX", "JUDGE", "LEVEL",
    };

    private static readonly Random rng = new();
    private static WordleState game = NewGame();
    private static bool gameOver = false;
    private static bool win = false;
    private static int WinStreak = 0;
    private static int BestStreak = 0;
    private static int GamesPlayed = 0;
    private static int GamesWon = 0;
    private static int[] GuessDistribution = new int[6];
    private static readonly string SavePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "wordle_save.txt");
    
    
    public static void Main()
    {
        LoadStats();

        var sdl = new Sdl(new SdlContext());
        var ev = new Event();

        if (sdl.Init(Sdl.InitVideo | Sdl.InitEvents) < 0)
            throw new Exception("SDL init failed");

        IntPtr window;
        unsafe
        {
            window = (IntPtr)sdl.CreateWindow(
                "Wordle",
                Sdl.WindowposUndefined,
                Sdl.WindowposUndefined,
                800,
                700,
                (uint)WindowFlags.Resizable
            );
        }

        IntPtr renderer;
        unsafe
        {
            renderer = (IntPtr)sdl.CreateRenderer((Window*)window, -1, (uint)RendererFlags.Accelerated);
            sdl.RenderSetVSync((Renderer*)renderer, 1);
        }

        bool quit = false;

        while (!quit)
        {
            while (sdl.PollEvent(ref ev) != 0)
            {
                if (ev.Type == (uint)EventType.Quit)
                    quit = true;

                if (ev.Type == (uint)EventType.Mousebuttondown)
                {
                    if (gameOver && ev.Button.Button == (byte)MouseButton.Primary)
                    {
                        int mx = ev.Button.X;
                        int my = ev.Button.Y;

                        if (IsInsideButton(mx, my))
                        {
                            Restart();
                        }
                    }
                }

                if (ev.Type == (uint)EventType.Keydown)
                {
                    var key = (KeyCode)ev.Key.Keysym.Scancode;

                    if (key == KeyCode.Escape)
                        quit = true;

                    if (gameOver && key == KeyCode.Return)
                        Restart();
                    else
                        HandleInput(key);
                }
            }

            Render(sdl, renderer);
        }

        unsafe
        {
            sdl.DestroyWindow((Window*)window);
        }

        sdl.Quit();
    }

    private static void LoadStats()
    {
        try
        {
            if (!File.Exists(SavePath)) 
                return;
            
            var lines = File.ReadAllLines(SavePath);
            
            if (lines.Length >= 1) 
                int.TryParse(lines[0], out WinStreak);
            if (lines.Length >= 2) 
                int.TryParse(lines[1], out BestStreak);
            if (lines.Length >= 3) 
                int.TryParse(lines[2], out GamesPlayed);
            if (lines.Length >= 4) 
                int.TryParse(lines[3], out GamesWon);
            
            for (int i = 0; i < 6 && i + 4 < lines.Length; i++)
                int.TryParse(lines[i + 4], out GuessDistribution[i]);
        }
        catch { }
    }

    private static void SaveStats()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SavePath)!);
            var lines = new List<string>
            {
                WinStreak.ToString(),
                BestStreak.ToString(),
                GamesPlayed.ToString(),
                GamesWon.ToString(),
            };
            lines.AddRange(GuessDistribution.Select(x => x.ToString()));
            File.WriteAllLines(SavePath, lines);
        }
        catch { }
    }

    private static void HandleInput(KeyCode key)
    {
        if (gameOver)
            return;

        game.HandleKey(key);

        if (game.IsWon)
        {
            gameOver = true;
            win = true;
            GamesPlayed++;
            GamesWon++;
            WinStreak++;
            if (WinStreak > BestStreak) BestStreak = WinStreak;
            GuessDistribution[game.Guesses.Count - 1]++;
            SaveStats();
        } 
        else if (game.Guesses.Count >= 6)
        {
            gameOver = true;
            win = false;
            GamesPlayed++;
            WinStreak = 0;
            SaveStats();
        }
    }

    private static void Restart()
    {
        game = NewGame();
        gameOver = false;
        win = false;
    }

    private static WordleState NewGame() => new WordleState(Words[rng.Next(Words.Length)]);

    private static unsafe void Render(Sdl sdl, IntPtr rendererPtr)
    {
        var r = (Renderer*)rendererPtr;

        sdl.SetRenderDrawColor(r, 18, 18, 19, 255);
        sdl.RenderClear(r);

        DrawTopBar(sdl, r);

        int rows = 6;
        int cols = 5;
        int cell = 68;
        int gap = 6;
        int gridW = cols * cell + (cols - 1) * gap;
        int startX = (800 - gridW) / 2;
        int startY = 90;

        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
            {
                int cx = startX + j * (cell + gap);
                int cy = startY + i * (cell + gap);
                FillRect(sdl, r, cx, cy, cell, cell, 58, 58, 60);
            }

        for (int i = 0; i < game.Guesses.Count; i++)
        {
            var guess = game.Guesses[i];
            var states = game.Results[i];
            for (int j = 0; j < guess.Length; j++)
            {
                int cx = startX + j * (cell + gap);
                int cy = startY + i * (cell + gap);
                DrawCell(sdl, r, cx, cy, cell, states[j], guess[j]);
            }
        }

        if (!gameOver)
        {
            for (int j = 0; j < game.CurrentInput.Length; j++)
            {
                int cx = startX + j * (cell + gap);
                int cy = startY + game.Guesses.Count * (cell + gap);
                DrawCell(sdl, r, cx, cy, cell, LetterState.Absent, game.CurrentInput[j]);
            }
        }

        if (gameOver)
            DrawEndScreen(sdl, r);

        sdl.RenderPresent(r);
    }


    private static unsafe void DrawTopBar(Sdl sdl, Renderer* r)
    {
        FillRect(sdl, r, 0, 0, 800, 60, 26, 26, 27);
        FillRect(sdl, r, 0, 59, 800, 2, 58, 58, 60);
        DrawText(sdl, r, "WORDLE", 20, 16, 2);

        if (gameOver)
        {
            string status = win ? "YOU WIN!" : "YOU LOSE";
            DrawText(sdl, r, status, 560, 16, 2);
        }
        else
        {
            string right = $"STREAK {WinStreak}  BEST {BestStreak}";
            DrawText(sdl, r, right, 430, 16, 2);
        }
    }

    private static unsafe void DrawEndScreen(Sdl sdl, Renderer* r)
    {
        FillRect(sdl, r, 150, 170, 500, 320, 30, 30, 35); 
        FillRect(sdl, r, 150, 170, 500, 3, 83, 141, 78);
        FillRect(sdl, r, 150, 490, 500, 3, 83, 141, 78);
        FillRect(sdl, r, 150, 170, 3, 320, 83, 141, 78);
        FillRect(sdl, r, 647, 170, 3, 320, 83, 141, 78);

        string resultText = win ? "YOU WIN!" : "YOU LOSE";
        int textX = 400 - resultText.Length * 9;
        DrawText(sdl, r, resultText, textX, 200, 3);

        if (!win)
        {
            string wordText = $"WORD: {game.SecretWord}";
            int wx = 400 - wordText.Length * 7;
            DrawText(sdl, r, wordText, wx, 255, 2);
        }

        int winPct = GamesPlayed > 0 ? (int)((double)GamesWon / GamesPlayed * 100) : 0;

        string statsLine = $"PLAYED {GamesPlayed}  WON {GamesWon}  WIN {winPct}PCT";
        int sl = 400 - statsLine.Length * 7;
        DrawText(sdl, r, statsLine, sl, 300, 2);


        string streakLine = $"STREAK {WinStreak}  BEST {BestStreak}";
        int stl = 400 - streakLine.Length * 7;
        DrawText(sdl, r, streakLine, stl, 335, 2);

        string distLabel = string.Join("  ", GuessDistribution
            .Select((count, i) => $"{i + 1}:{count}"));
        int dl = 400 - distLabel.Length * 7;
        DrawText(sdl, r, distLabel, dl, 375, 2);

        DrawButton(sdl, r, "PRESS ENTER OR CLICK TO RESTART", 400, 430);
    }

    private static unsafe void DrawButton(Sdl sdl, Renderer* r, string text, int centerX, int y)
    {
        const int h = 54;
        int textPx = text.Length * 15;
        int w = textPx + 60;
        int x = centerX - w / 2;
        int tx = centerX - text.Length * 7;

        FillRect(sdl, r, x, y, w, h, 83, 141, 78);
        FillRect(sdl, r, x, y, w, 3, 110, 180, 100);
        DrawText(sdl, r, text, tx, y + 16, 2);
    }

    private static bool IsInsideButton(int x, int y)
    {
        string text = "PRESS ENTER OR CLICK TO RESTART";
        int w = text.Length * 15 + 60;
        int bx = 400 - w / 2;
        return x >= bx && x <= bx + w && y >= 430 && y <= 484;
    }

    private static unsafe void DrawText(Sdl sdl, Renderer* r, string text, int x, int y, int scale)
    {
        int offset = 0;
        int charW = 5 * scale + scale;
        foreach (char c in text)
        {
            if (c == ' ')
            {
                offset += charW;
                continue;
            }
            DrawLetter(sdl, r, x + offset, y, c, scale);
            offset += charW + scale;
        }
    }

    private static unsafe void DrawCell(Sdl sdl, Renderer* r, int x, int y, int size, LetterState state, char letter)
    {
        byte br, bg, bb;
        switch (state)
        {
            case LetterState.Correct:
                br = 83; bg = 141; bb = 78;
                break;
            case LetterState.Present:
                br = 181; bg = 159; bb = 59;
                break;
            default:
                br = 58; bg = 58; bb = 60;
                break;
        }

        FillRect(sdl, r, x, y, size, size, br, bg, bb);
        int scale = 5;
        int letterW = 5 * scale;
        int letterH = 5 * scale;
        int lx = x + (size - letterW) / 2 - scale;
        int ly = y + (size - letterH) / 2 - scale;

        DrawLetter(sdl, r, lx, ly, letter, scale);
    }


    private static unsafe void DrawLetter(Sdl sdl, Renderer* r, int x, int y, char c, int scale)
    {
        c = char.ToUpper(c);
        bool[,] p = GetLetterPattern(c);

        sdl.SetRenderDrawColor(r, 255, 255, 255, 255);

        for (int i = 0; i < 5; i++)
            for (int j = 0; j < 5; j++)
            {
                if (!p[i, j]) continue;

                for (int dx = 0; dx < scale; dx++)
                for (int dy = 0; dy < scale; dy++)
                    sdl.RenderDrawPoint(r,
                        x + j * scale + dx,
                        y + i * scale + dy);
            }
    }


    private static unsafe void FillRect(Sdl sdl, Renderer* r, int x, int y, int w, int h, byte red, byte green, byte blue)
    {
        sdl.SetRenderDrawColor(r, red, green, blue, 255);
        for (int i = 0; i < w; i++)
            for (int j = 0; j < h; j++)
                sdl.RenderDrawPoint(r, x + i, y + j);
    }


    private static bool[,] GetLetterPattern(char c) => c switch
    {
        'A' => new bool[,] { {false,true,true,true,false},{true,false,false,false,true},{true,true,true,true,true},{true,false,false,false,true},{true,false,false,false,true} },
        'B' => new bool[,] { {true,true,true,true,false},{true,false,false,false,true},{true,true,true,true,false},{true,false,false,false,true},{true,true,true,true,false} },
        'C' => new bool[,] { {false,true,true,true,true},{true,false,false,false,false},{true,false,false,false,false},{true,false,false,false,false},{false,true,true,true,true} },
        'D' => new bool[,] { {true,true,true,false,false},{true,false,false,true,false},{true,false,false,false,true},{true,false,false,true,false},{true,true,true,false,false} },
        'E' => new bool[,] { {true,true,true,true,true},{true,false,false,false,false},{true,true,true,true,false},{true,false,false,false,false},{true,true,true,true,true} },
        'F' => new bool[,] { {true,true,true,true,true},{true,false,false,false,false},{true,true,true,true,false},{true,false,false,false,false},{true,false,false,false,false} },
        'G' => new bool[,] { {false,true,true,true,true},{true,false,false,false,false},{true,false,true,true,true},{true,false,false,false,true},{false,true,true,true,true} },
        'H' => new bool[,] { {true,false,false,false,true},{true,false,false,false,true},{true,true,true,true,true},{true,false,false,false,true},{true,false,false,false,true} },
        'I' => new bool[,] { {true,true,true,true,true},{false,false,true,false,false},{false,false,true,false,false},{false,false,true,false,false},{true,true,true,true,true} },
        'J' => new bool[,] { {false,false,false,true,true},{false,false,false,true,false},{false,false,false,true,false},{true,false,false,true,false},{false,true,true,false,false} },
        'K' => new bool[,] { {true,false,false,true,false},{true,false,true,false,false},{true,true,false,false,false},{true,false,true,false,false},{true,false,false,true,false} },
        'L' => new bool[,] { {true,false,false,false,false},{true,false,false,false,false},{true,false,false,false,false},{true,false,false,false,false},{true,true,true,true,true} },
        'M' => new bool[,] { {true,false,false,false,true},{true,true,false,true,true},{true,false,true,false,true},{true,false,false,false,true},{true,false,false,false,true} },
        'N' => new bool[,] { {true,false,false,false,true},{true,true,false,false,true},{true,false,true,false,true},{true,false,false,true,true},{true,false,false,false,true} },
        'O' => new bool[,] { {false,true,true,true,false},{true,false,false,false,true},{true,false,false,false,true},{true,false,false,false,true},{false,true,true,true,false} },
        'P' => new bool[,] { {true,true,true,true,false},{true,false,false,false,true},{true,true,true,true,false},{true,false,false,false,false},{true,false,false,false,false} },
        'Q' => new bool[,] { {false,true,true,true,false},{true,false,false,false,true},{true,false,true,false,true},{true,false,false,true,false},{false,true,true,false,true} },
        'R' => new bool[,] { {true,true,true,true,false},{true,false,false,false,true},{true,true,true,true,false},{true,false,true,false,false},{true,false,false,true,false} },
        'S' => new bool[,] { {false,true,true,true,true},{true,false,false,false,false},{false,true,true,true,false},{false,false,false,false,true},{true,true,true,true,false} },
        'T' => new bool[,] { {true,true,true,true,true},{false,false,true,false,false},{false,false,true,false,false},{false,false,true,false,false},{false,false,true,false,false} },
        'U' => new bool[,] { {true,false,false,false,true},{true,false,false,false,true},{true,false,false,false,true},{true,false,false,false,true},{false,true,true,true,false} },
        'V' => new bool[,] { {true,false,false,false,true},{true,false,false,false,true},{true,false,false,false,true},{false,true,false,true,false},{false,false,true,false,false} },
        'W' => new bool[,] { {true,false,false,false,true},{true,false,false,false,true},{true,false,true,false,true},{true,true,false,true,true},{true,false,false,false,true} },
        'X' => new bool[,] { {true,false,false,false,true},{false,true,false,true,false},{false,false,true,false,false},{false,true,false,true,false},{true,false,false,false,true} },
        'Y' => new bool[,] { {true,false,false,false,true},{false,true,false,true,false},{false,false,true,false,false},{false,false,true,false,false},{false,false,true,false,false} },
        'Z' => new bool[,] { {true,true,true,true,true},{false,false,false,true,false},{false,false,true,false,false},{false,true,false,false,false},{true,true,true,true,true} },
        ':' => new bool[,] { {false,false,false,false,false},{false,false,true,false,false},{false,false,false,false,false},{false,false,true,false,false},{false,false,false,false,false} },
        '/' => new bool[,] { {false,false,false,false,true},{false,false,false,true,false},{false,false,true,false,false},{false,true,false,false,false},{true,false,false,false,false} },
        '!' => new bool[,] { {false,false,true,false,false},{false,false,true,false,false},{false,false,true,false,false},{false,false,false,false,false},{false,false,true,false,false} },
        '%' => new bool[,] { {true,true,false,false,true},{true,true,false,true,false},{false,false,true,false,false},{false,true,false,true,true},{true,false,false,true,true} },
        '0' => new bool[,] { {false,true,true,true,false},{true,false,false,true,true},{true,false,true,false,true},{true,true,false,false,true},{false,true,true,true,false} },
        '1' => new bool[,] { {false,false,true,false,false},{false,true,true,false,false},{false,false,true,false,false},{false,false,true,false,false},{false,true,true,true,false} },
        '2' => new bool[,] { {false,true,true,true,false},{true,false,false,false,true},{false,false,false,true,false},{false,false,true,false,false},{true,true,true,true,true} },
        '3' => new bool[,] { {true,true,true,true,false},{false,false,false,false,true},{false,true,true,true,false},{false,false,false,false,true},{true,true,true,true,false} },
        '4' => new bool[,] { {false,false,false,true,false},{false,false,true,true,false},{false,true,false,true,false},{true,true,true,true,true},{false,false,false,true,false} },
        '5' => new bool[,] { {true,true,true,true,true},{true,false,false,false,false},{true,true,true,true,false},{false,false,false,false,true},{true,true,true,true,false} },
        '6' => new bool[,] { {false,true,true,true,false},{true,false,false,false,false},{true,true,true,true,false},{true,false,false,false,true},{false,true,true,true,false} },
        '7' => new bool[,] { {true,true,true,true,true},{false,false,false,false,true},{false,false,false,true,false},{false,false,true,false,false},{false,false,true,false,false} },
        '8' => new bool[,] { {false,true,true,true,false},{true,false,false,false,true},{false,true,true,true,false},{true,false,false,false,true},{false,true,true,true,false} },
        '9' => new bool[,] { {false,true,true,true,false},{true,false,false,false,true},{false,true,true,true,true},{false,false,false,false,true},{false,true,true,true,false} },
        _ => new bool[,] { {false,false,false,false,false},{false,false,false,false,false},{false,true,true,true,false},{false,false,false,false,false},{false,false,false,false,false} }
    };
}