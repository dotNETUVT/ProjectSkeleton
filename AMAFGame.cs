using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;  
using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;

public unsafe class AMAFGame : IDisposable
{
    private enum GameState { Menu, Playing, LevelTransition, GameOver, GameWon }

    private Sdl _sdl;
    private Window* _window;
    private Renderer* _renderer;
    private bool _quit = false;
    
    private GameState _gameState = GameState.Menu;

    private List<Document> _coada = new List<Document>();
    private Document? _documentInMana = null;
    private int _dragOffsetX = 0;
    private int _dragOffsetY = 0;

    private int _score = 0;
    private int _highScore = 0;
    private const string FISIER_RECORD = "highscore.txt";

    private int _currentLevel = 1;
    private int _maxLevel = 5;
    private Stopwatch _levelTimer = new Stopwatch();
    private int _levelTimeLimit = 0;

    // AI-generated
    private static readonly Dictionary<char, string[]> _font = new Dictionary<char, string[]>()
    {
        {'A', new[]{"010","101","111","101","101"}}, {'B', new[]{"110","101","110","101","110"}},
        {'C', new[]{"011","100","100","100","011"}}, {'D', new[]{"110","101","101","101","110"}},
        {'E', new[]{"111","100","110","100","111"}}, {'F', new[]{"111","100","110","100","100"}},
        {'G', new[]{"011","100","101","101","011"}}, {'H', new[]{"101","101","111","101","101"}},
        {'I', new[]{"111","010","010","010","111"}}, {'J', new[]{"001","001","001","101","010"}},
        {'K', new[]{"101","101","110","101","101"}}, {'L', new[]{"100","100","100","100","111"}},
        {'M', new[]{"101","111","101","101","101"}}, {'N', new[]{"110","101","101","101","101"}},
        {'O', new[]{"010","101","101","101","010"}}, {'P', new[]{"110","101","110","100","100"}},
        {'Q', new[]{"010","101","101","110","011"}}, {'R', new[]{"110","101","110","101","101"}},
        {'S', new[]{"011","100","010","001","110"}}, {'T', new[]{"111","010","010","010","010"}},
        {'U', new[]{"101","101","101","101","011"}}, {'V', new[]{"101","101","101","101","010"}},
        {'W', new[]{"101","101","101","111","101"}}, {'X', new[]{"101","101","010","101","101"}},
        {'Y', new[]{"101","101","010","010","010"}}, {'Z', new[]{"111","001","010","100","111"}},
        {'0', new[]{"010","101","101","101","010"}}, {'1', new[]{"010","110","010","010","111"}},
        {'2', new[]{"110","001","010","100","111"}}, {'3', new[]{"111","001","011","001","111"}},
        {'4', new[]{"101","101","111","001","001"}}, {'5', new[]{"111","100","111","001","111"}},
        {'6', new[]{"111","100","111","101","111"}}, {'7', new[]{"111","001","010","010","010"}},
        {'8', new[]{"111","101","111","101","111"}}, {'9', new[]{"111","101","111","001","111"}},
        {' ', new[]{"000","000","000","000","000"}}, {':', new[]{"000","010","000","010","000"}},
        {'-', new[]{"000","000","111","000","000"}}, {'!', new[]{"010","010","010","000","010"}},
        {'%', new[]{"101","001","010","100","101"}}, {'<', new[]{"001","010","100","010","001"}},
        {'>', new[]{"100","010","001","010","100"}}, {'^', new[]{"010","101","000","000","000"}}
    };

    private static readonly string[] _logoAnaf = new[]
    {
        "1111111111111111", "1111111111111111", "1111111000000001", "1111111000000001",
        "1111111000000001", "1111111000000001", "1111111000000001", "1111111000000001",
        "1000000111111111", "0100000111111110", "0010000111111100", "0001000111111000",
        "0000100111110000", "0000010111100000", "0000001111000000", "0000000110000000"
    };
    // end AI-generated

    public AMAFGame()
    {
        _sdl = new Sdl(new SdlContext());
        IncarcaRecord();
    }

    private void IncarcaRecord()
    {
        if (File.Exists(FISIER_RECORD) && int.TryParse(File.ReadAllText(FISIER_RECORD), out int recordSalvat))
        {
            _highScore = recordSalvat;
        }
    }

    private void SalveazaRecord(int recordNou)
    {
        File.WriteAllText(FISIER_RECORD, recordNou.ToString());
    }

    private void StartLevel(int level)
    {
        _currentLevel = level;
        _coada.Clear();
        _documentInMana = null;

        int docCount = 10 + (level * 5); 
        _levelTimeLimit = 40 - (level * 4); 
        
        Random rand = new Random();
        for(int i = 0; i < docCount; i++)
        {
            bool isFlyer = rand.Next(0, 100) < 20; 

            if (isFlyer)
            {
                _coada.Add(new Document(DocumentType.CerereTip, 360 - (i * 2), 230 - (i * 3), 180, 240, 255, 230, 100));
            }
            else
            {
                var doc = new Document(DocumentType.DosarCuSina, 360 - (i * 2), 230 - (i * 3), 180, 240, 245, 245, 235);
                doc.AreCerere = rand.Next(0, 2) == 1;
                _coada.Add(doc);
            }
        }

        _levelTimer.Restart();
        _gameState = GameState.Playing;
    }

    public void Run()
    {
        InitializeSdl();
        GameLoop();
        Dispose();
    }

    private void InitializeSdl()
    {
        if (_sdl.Init(Sdl.InitVideo | Sdl.InitEvents) < 0)
            throw new InvalidOperationException("Failed to initialize SDL.");

        _window = (Window*)_sdl.CreateWindow("AMAF: Ghiseul de Evaluare", Sdl.WindowposUndefined, Sdl.WindowposUndefined, 900, 600, (uint)WindowFlags.Shown);
        _renderer = (Renderer*)_sdl.CreateRenderer(_window, -1, (uint)RendererFlags.Accelerated);
    }

    private void DrawText(string text, int x, int y, int pixelSize, byte r, byte g, byte b)
    {
        _sdl.SetRenderDrawColor(_renderer, r, g, b, 255);
        int currentX = x;

        foreach (char c in text.ToUpper())
        {
            if (_font.TryGetValue(c, out var lines))
            {
                for (int row = 0; row < 5; row++)
                {
                    for (int col = 0; col < 3; col++)
                    {
                        if (lines[row][col] == '1')
                        {
                            var rect = new Rectangle<int>(currentX + col * pixelSize, y + row * pixelSize, pixelSize, pixelSize);
                            _sdl.RenderFillRect(_renderer, ref rect);
                        }
                    }
                }
            }
            currentX += 4 * pixelSize; 
        }
    }

    private void DrawEmblem(int x, int y, int pixelSize, byte r, byte g, byte b)
    {
        _sdl.SetRenderDrawColor(_renderer, r, g, b, 255);
        for (int row = 0; row < 16; row++)
        {
            for (int col = 0; col < 16; col++)
            {
                if (_logoAnaf[row][col] == '1')
                {
                    var rect = new Rectangle<int>(x + col * pixelSize, y + row * pixelSize, pixelSize, pixelSize);
                    _sdl.RenderFillRect(_renderer, ref rect);
                }
            }
        }
    }

    private void GameLoop()
    {
        var ev = new Event();
        while (!_quit)
        {
           
            if (_gameState == GameState.Playing)
            {
                if (_levelTimer.Elapsed.TotalSeconds >= _levelTimeLimit)
                {
                    _gameState = GameState.GameOver;
                    if (_score > _highScore) { _highScore = _score; SalveazaRecord(_highScore); }
                }
                else if (!_coada.Any()) 
                {
                    if (_currentLevel < _maxLevel)
                        _gameState = GameState.LevelTransition;
                    else
                    {
                        _gameState = GameState.GameWon;
                        if (_score > _highScore) { _highScore = _score; SalveazaRecord(_highScore); }
                    }
                }
            }

            while (_sdl.PollEvent(ref ev) != 0)
            {
                var eventType = (EventType)ev.Type;

               
                switch (eventType)
                {
                    case EventType.Quit:
                        _quit = true;
                        break;

                    case EventType.Mousebuttondown:
                        int mx = ev.Button.X;
                        int my = ev.Button.Y;

                        switch (_gameState)
                        {
                            case GameState.Menu when mx is >= 350 and <= 550 && my is >= 300 and <= 380:
                                _score = 0; StartLevel(1);
                                break;
                            case GameState.LevelTransition when mx is >= 250 and <= 650 && my is >= 400 and <= 480:
                                StartLevel(_currentLevel + 1);
                                break;
                            case GameState.GameOver or GameState.GameWon when mx is >= 300 and <= 600 && my is >= 400 and <= 480:
                                _score = 0; StartLevel(1);
                                break;
                            case GameState.Playing:
                               
                                _documentInMana = _coada.LastOrDefault(d => d.ContainsPoint(mx, my));
                                if (_documentInMana != null)
                                {
                                    _dragOffsetX = mx - _documentInMana.X;
                                    _dragOffsetY = my - _documentInMana.Y;
                                    _coada.Remove(_documentInMana);
                                    _coada.Add(_documentInMana);
                                }
                                break;
                        }
                        break;

                    case EventType.Mousebuttonup when _gameState is GameState.Playing:
                        if (_documentInMana != null)
                        {
                            bool isFlyer = _documentInMana.Type == DocumentType.CerereTip;

                            if (_documentInMana.X > 550) 
                            {
                                _score += (!isFlyer && _documentInMana.AreCerere) ? 10 : -10;
                                _coada.Remove(_documentInMana);
                            }
                            else if (_documentInMana.X < 250) 
                            {
                                _score += (!isFlyer && !_documentInMana.AreCerere) ? 10 : -10;
                                _coada.Remove(_documentInMana);
                            }
                            else if (_documentInMana.Y > 380) 
                            {
                                _score += isFlyer ? 10 : -10;
                                _coada.Remove(_documentInMana);
                            }
                        }
                        _documentInMana = null;
                        break;

                    case EventType.Mousemotion when _gameState is GameState.Playing:
                        if (_documentInMana != null)
                        {
                            _documentInMana.X = ev.Motion.X - _dragOffsetX;
                            _documentInMana.Y = ev.Motion.Y - _dragOffsetY;
                        }
                        break;

                    case EventType.Keydown when _gameState is GameState.Playing:
                        int scancode = (int)ev.Key.Keysym.Scancode;
                        if (_documentInMana == null && _coada.Any())
                        {
                            if (scancode is 80 or 4 or 79 or 7 or 82 or 26)
                            {
                                var doc = _coada.Last();
                                bool isFlyer = doc.Type == DocumentType.CerereTip;

                                if (scancode is 82 or 26) 
                                    _score += isFlyer ? 10 : -10;
                                else if (scancode is 79 or 7) 
                                    _score += (!isFlyer && doc.AreCerere) ? 10 : -10;
                                else 
                                    _score += (!isFlyer && !doc.AreCerere) ? 10 : -10;
                                
                                _coada.Remove(doc);
                            }
                        }
                        break;
                }
            }
            Render();
        }
    }

    private void Render()
    {
        if (_gameState == GameState.Menu)
        {
            _sdl.SetRenderDrawColor(_renderer, 240, 240, 240, 255);
            _sdl.RenderClear(_renderer);

            DrawEmblem(250, 100, 6, 34, 42, 117); 
            DrawText("AMAF", 380, 120, 12, 34, 42, 117);

            string scoreText = $"HIGH SCORE: {_highScore}";
            DrawText(scoreText, 450 - (scoreText.Length * 8), 240, 4, 100, 100, 100);

            var playRect = new Rectangle<int>(350, 300, 200, 80);
            _sdl.SetRenderDrawColor(_renderer, 0, 150, 0, 255);
            _sdl.RenderFillRect(_renderer, ref playRect);
            DrawText("START", 410, 330, 4, 255, 255, 255);
        }
        else if (_gameState == GameState.LevelTransition)
        {
            _sdl.SetRenderDrawColor(_renderer, 40, 40, 40, 255);
            _sdl.RenderClear(_renderer);

            string title = $"NIVELUL {_currentLevel} COMPLETAT!";
            DrawText(title, 450 - (title.Length * 10), 150, 5, 100, 255, 100);
            
            string scoreText = $"SCOR CURENT: {_score}";
            DrawText(scoreText, 450 - (scoreText.Length * 8), 250, 4, 255, 255, 255);

            var nextRect = new Rectangle<int>(250, 400, 400, 80);
            _sdl.SetRenderDrawColor(_renderer, 200, 100, 0, 255);
            _sdl.RenderFillRect(_renderer, ref nextRect);
            DrawText("URMATORUL NIVEL", 285, 430, 4, 255, 255, 255);
        }
        else if (_gameState == GameState.GameOver || _gameState == GameState.GameWon)
        {
            _sdl.SetRenderDrawColor(_renderer, 40, 40, 40, 255);
            _sdl.RenderClear(_renderer);

            if (_gameState == GameState.GameWon)
            {
                DrawText("FELICITARI!", 310, 100, 6, 50, 255, 50);
                DrawText("AI SUPRAVIETUIT LA AMAF!", 120, 180, 5, 255, 215, 0);
            }
            else
            {
                DrawText("TIMPUL A EXPIRAT!", 250, 100, 6, 255, 50, 50);
            }
            
            string fScore = $"SCOR FINAL: {_score}";
            DrawText(fScore, 450 - (fScore.Length * 8), 260, 4, 255, 255, 255);

            string hScore = $"HIGH SCORE: {_highScore}";
            DrawText(hScore, 450 - (hScore.Length * 8), 310, 4, 100, 200, 100);

            var restartRect = new Rectangle<int>(300, 400, 300, 80);
            _sdl.SetRenderDrawColor(_renderer, 0, 100, 200, 255);
            _sdl.RenderFillRect(_renderer, ref restartRect);
            DrawText("RESTART", 394, 430, 4, 255, 255, 255);
        }
        else if (_gameState == GameState.Playing)
        {
            var wallRect = new Rectangle<int>(0, 0, 900, 200);
            _sdl.SetRenderDrawColor(_renderer, 240, 240, 240, 255); 
            _sdl.RenderFillRect(_renderer, ref wallRect);

            DrawEmblem(360, 50, 4, 34, 42, 117); 
            DrawText("AMAF", 440, 60, 6, 34, 42, 117);
            DrawText("GHISEUL 1", 390, 130, 3, 100, 100, 100); 

            int timeLeft = Math.Max(0, _levelTimeLimit - (int)_levelTimer.Elapsed.TotalSeconds);
            if (timeLeft <= 5)
                DrawText($"TIMP: {timeLeft}S", 30, 20, 4, 255, 50, 50);
            else
                DrawText($"TIMP: {timeLeft}S", 30, 20, 4, 50, 50, 50);

            DrawText($"NIVEL: {_currentLevel}/5", 350, 20, 4, 200, 150, 0);
            DrawText($"SCOR: {_score}", 700, 20, 4, 50, 50, 50);

            var deskRect = new Rectangle<int>(0, 200, 900, 400);
            _sdl.SetRenderDrawColor(_renderer, 140, 100, 70, 255);
            _sdl.RenderFillRect(_renderer, ref deskRect);

            var noRect = new Rectangle<int>(30, 230, 280, 340);
            _sdl.SetRenderDrawColor(_renderer, 180, 60, 60, 255);
            _sdl.RenderFillRect(_renderer, ref noRect);
            _sdl.SetRenderDrawColor(_renderer, 100, 20, 20, 255);
            _sdl.RenderDrawRect(_renderer, ref noRect);
            DrawText("RESPINS", 95, 250, 5, 100, 20, 20);
            DrawText("<- STANGA / A", 70, 300, 3, 100, 20, 20);

            var okRect = new Rectangle<int>(590, 230, 280, 340);
            _sdl.SetRenderDrawColor(_renderer, 60, 180, 60, 255);
            _sdl.RenderFillRect(_renderer, ref okRect);
            _sdl.SetRenderDrawColor(_renderer, 20, 100, 20, 255);
            _sdl.RenderDrawRect(_renderer, ref okRect);
            DrawText("APROBAT", 655, 250, 5, 20, 100, 20);
            DrawText("DREAPTA / D ->", 615, 300, 3, 20, 100, 20);

            var trashRect = new Rectangle<int>(350, 470, 200, 100);
            _sdl.SetRenderDrawColor(_renderer, 60, 60, 60, 255);
            _sdl.RenderFillRect(_renderer, ref trashRect);
            _sdl.SetRenderDrawColor(_renderer, 30, 30, 30, 255);
            _sdl.RenderDrawRect(_renderer, ref trashRect);
            DrawText("GUNOI", 410, 490, 4, 180, 180, 180);
            DrawText("^ SUS / W", 414, 530, 2, 100, 100, 100);

            foreach (var doc in _coada)
            {
                _sdl.SetRenderDrawColor(_renderer, 30, 30, 30, 100);
                var shadowRect = new Rectangle<int>(doc.X + 4, doc.Y + 4, doc.Width, doc.Height);
                _sdl.RenderFillRect(_renderer, ref shadowRect);

                _sdl.SetRenderDrawColor(_renderer, doc.R, doc.G, doc.B, 255);
                var rect = new Rectangle<int>(doc.X, doc.Y, doc.Width, doc.Height);
                _sdl.RenderFillRect(_renderer, ref rect);

                _sdl.SetRenderDrawColor(_renderer, 50, 50, 50, 255);
                _sdl.RenderDrawRect(_renderer, ref rect);

                if (doc.Type == DocumentType.CerereTip) 
                {
                    DrawText("SUPER OFERTA!", doc.X + 12, doc.Y + 20, 2, 200, 0, 0);
                    DrawText("CUMPARA ACUM", doc.X + 15, doc.Y + 50, 2, 0, 0, 200);
                    
                    var promoRect = new Rectangle<int>(doc.X + 15, doc.Y + 80, 150, 100);
                    _sdl.SetRenderDrawColor(_renderer, 255, 50, 50, 255);
                    _sdl.RenderFillRect(_renderer, ref promoRect);
                    DrawText("-50%", doc.X + 35, doc.Y + 110, 4, 255, 255, 255);
                }
                else 
                {
                    DrawText("DECLARATIE 212", doc.X + 15, doc.Y + 15, 2, 50, 50, 50);

                    _sdl.SetRenderDrawColor(_renderer, 100, 100, 100, 255);
                    _sdl.RenderDrawLine(_renderer, doc.X + 15, doc.Y + 40, doc.X + doc.Width - 15, doc.Y + 40);
                    _sdl.RenderDrawLine(_renderer, doc.X + 15, doc.Y + 45, doc.X + doc.Width - 40, doc.Y + 45);

                    for(int j = 0; j < 5; j++) 
                    {
                        var cbRect = new Rectangle<int>(doc.X + 15, doc.Y + 70 + (j * 16), 10, 10);
                        _sdl.RenderDrawRect(_renderer, ref cbRect);
                        _sdl.RenderDrawLine(_renderer, doc.X + 35, doc.Y + 75 + (j * 16), doc.X + doc.Width - 25, doc.Y + 75 + (j * 16));
                    }

                    var stampRect = new Rectangle<int>(doc.X + 15, doc.Height + doc.Y - 35, 20, 20);
                    byte stampR = (byte)(doc.AreCerere ? 0 : 200);
                    byte stampG = (byte)(doc.AreCerere ? 200 : 0);
                    _sdl.SetRenderDrawColor(_renderer, stampR, stampG, 0, 255);
                    _sdl.RenderFillRect(_renderer, ref stampRect);
                    
                    if (doc.AreCerere) DrawText("OK", doc.X + 45, doc.Height + doc.Y - 30, 2, 0, 150, 0);
                    else DrawText("FALS", doc.X + 45, doc.Height + doc.Y - 30, 2, 200, 0, 0);
                }
            }
        }

        _sdl.RenderPresent(_renderer);
    }

    public void Dispose()
    {
        if (_renderer != null)
        {
            _sdl.DestroyRenderer(_renderer);
            _renderer = null;
        }
        if (_window != null)
        {
            _sdl.DestroyWindow(_window);
            _window = null;
        }
        _sdl.Quit();
        GC.SuppressFinalize(this);
    }
}