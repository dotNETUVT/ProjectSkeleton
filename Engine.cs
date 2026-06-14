using TheAdventure.Models;

namespace TheAdventure;

public sealed class Engine : IDisposable
{
    private const int HeaderHeight = 80;
    private const int BorderPad = 12;
    private const int CellSize = 32;
    private const int CellGap = 2;

    private readonly GameRenderer _renderer;
    private readonly Input _input;
    private readonly ScoreBoard _scores;
    private readonly Random _rng = new();

    private Board _board;
    private Difficulty _difficulty = Difficulty.Medium;
    private GamePhase _phase = GamePhase.Menu;
    private bool _disposed;

    private DateTime _gameStartTime;
    private int _elapsedSeconds;

    private double _overlayAlphaMs;

    private static readonly Dictionary<
        Difficulty,
        (int Rows, int Cols, int Mines)
    > DifficultyConfig = new()
    {
        [Difficulty.Easy] = (9, 9, 10),
        [Difficulty.Medium] = (16, 16, 40),
        [Difficulty.Hard] = (16, 30, 99),
    };

    public Engine(GameRenderer renderer, Input input, ScoreBoard scores)
    {
        _renderer = renderer;
        _input = input;
        _scores = scores;

        _input.OnLeftClick += HandleLeftClick;
        _input.OnRightClick += HandleRightClick;
        _input.OnRestartPressed += () => NewGame(_difficulty);
        _input.OnDifficultyKey += d =>
        {
            var diff = d switch
            {
                1 => Difficulty.Easy,
                3 => Difficulty.Hard,
                _ => Difficulty.Medium,
            };
            NewGame(diff);
        };
        _input.OnWindowResize += (_, size) => _renderer.UpdateSize(size.NewWidth, size.NewHeight);

        _board = MakeBoard(Difficulty.Medium);
    }

    private void NewGame(Difficulty difficulty)
    {
        _difficulty = difficulty;
        _board = MakeBoard(difficulty);
        _phase = GamePhase.Playing;
        _gameStartTime = DateTime.Now;
        _elapsedSeconds = 0;
        _overlayAlphaMs = 0;
    }

    public void ShowMenu() => _phase = GamePhase.Menu;

    public void ProcessFrame(double deltaMs)
    {
        switch (_phase)
        {
            case GamePhase.Playing:
                _elapsedSeconds = (int)(DateTime.Now - _gameStartTime).TotalSeconds;
                break;
            case GamePhase.Won or GamePhase.Lost:
                _overlayAlphaMs = Math.Min(_overlayAlphaMs + deltaMs, 600);
                break;
        }
    }

    // AI-generated
    public void RenderFrame()
    {
        _renderer.Clear(40, 40, 40);

        switch (_phase)
        {
            case GamePhase.Menu:
                RenderMenu();
                break;
            case GamePhase.Playing:
            case GamePhase.Won:
            case GamePhase.Lost:
                RenderHeader();
                RenderBoard();
                if (_phase is GamePhase.Won or GamePhase.Lost)
                    RenderOverlay();
                break;
        }

        _renderer.Present();
    }
    // end AI-generated

    private static Board MakeBoard(Difficulty d)
    {
        var (rows, cols, mines) = DifficultyConfig[d];
        return new Board(rows, cols, mines);
    }

    //  AI-generated
    private void HandleLeftClick(object? sender, (int X, int Y) coords)
    {
        switch (_phase)
        {
            case GamePhase.Menu:
                HandleMenuClick(coords.X, coords.Y);
                return;
            case GamePhase.Won or GamePhase.Lost:
                HandleEndClick(coords.X, coords.Y);
                return;
            case GamePhase.Playing:
                break;
            default:
                return;
        }

        if (coords.Y < HeaderHeight)
        {
            var smileyCx = _renderer.WindowWidth / 2;
            const int smileyCy = HeaderHeight / 2;
            int dx = coords.X - smileyCx,
                dy = coords.Y - smileyCy;
            if (dx * dx + dy * dy <= 20 * 20)
            {
                NewGame(_difficulty);
            }
            return;
        }

        var cell = ScreenToCell(coords.X, coords.Y);
        if (cell is null)
            return;

        var (row, col) = cell.Value;
        var c = _board.GetCell(row, col);

        if (c.IsRevealed && c.AdjacentMines > 0)
        {
            var (hitMine, _) = _board.Chord(row, col);
            if (hitMine)
                Lose();
            else if (_board.IsWon)
                Win();
            return;
        }

        if (c.IsFlagged || c.IsRevealed)
            return;

        if (_board.AllCells().All(x => !x.IsRevealed))
            _board.PlaceMines(row, col, _rng);

        if (c.HasMine)
        {
            c.Reveal();
            Lose();
            return;
        }

        _board.RevealFrom(row, col);
        if (_board.IsWon)
            Win();
    }

    private void HandleRightClick(object? sender, (int X, int Y) coords)
    {
        if (_phase != GamePhase.Playing)
            return;
        if (coords.Y < HeaderHeight)
            return;

        var cell = ScreenToCell(coords.X, coords.Y);
        if (cell is null)
            return;
        _board.ToggleFlag(cell.Value.row, cell.Value.col);
    }

    private void HandleMenuClick(int x, int y)
    {
        const int bw = 160,
            bh = 44,
            gap = 20;
        const int totalW = bw * 3 + gap * 2;
        var startX = (_renderer.WindowWidth - totalW) / 2;
        var startY = _renderer.WindowHeight / 2 + 20;

        for (int i = 0; i < 3; i++)
        {
            var bx = startX + i * (bw + gap);
            if (x < bx || x >= bx + bw || y < startY || y >= startY + bh)
            {
                continue;
            }
            var d = i switch
            {
                0 => Difficulty.Easy,
                2 => Difficulty.Hard,
                _ => Difficulty.Medium,
            };
            NewGame(d);
            return;
        }
    }

    private void HandleEndClick(int x, int y)
    {
        var won = _phase == GamePhase.Won;
        const int ow = 400,
            oh = 220;
        var ox = (_renderer.WindowWidth - ow) / 2;
        var oy = (_renderer.WindowHeight - oh) / 2;

        const int bw = 160,
            bh = 36,
            gap = 12;
        var totalBw = bw * 3 + gap * 2;
        var bStartX = ox + (ow - totalBw) / 2;
        var by = oy + oh - bh - 16;

        for (var i = 0; i < 3; i++)
        {
            var bx = bStartX + i * (bw + gap);
            if (x < bx || x >= bx + bw || y < by || y >= by + bh)
            {
                continue;
            }
            var d = i switch
            {
                0 => Difficulty.Easy,
                2 => Difficulty.Hard,
                _ => Difficulty.Medium,
            };
            NewGame(d);
            return;
        }

        int menuY = oy + oh - bh - 16 - 28;
        int menuX = ox + ow / 2 - 40;
        if (x >= menuX && x < menuX + 80 && y >= menuY && y < menuY + 20)
        {
            ShowMenu();
        }
    }
    // end AI-generated

    private void Win()
    {
        _phase = GamePhase.Won;
        _overlayAlphaMs = 0;
        try
        {
            _scores.TrySubmit(_difficulty, _elapsedSeconds);
        }
        catch (SaveDataException)
        {
            Console.WriteLine("Failed to save data.");
        }
    }

    private void Lose()
    {
        _phase = GamePhase.Lost;
        _overlayAlphaMs = 0;
        _board.RevealAllMines();
    }

    // AI-generated
    private (int row, int col)? ScreenToCell(int px, int py)
    {
        var boardX = BoardOriginX();
        const int boardY = HeaderHeight + BorderPad;

        var col = (px - boardX) / (CellSize + CellGap);
        var row = (py - boardY) / (CellSize + CellGap);

        if (row < 0 || row >= _board.Rows || col < 0 || col >= _board.Cols)
            return null;

        var cx = boardX + col * (CellSize + CellGap);
        var cy = boardY + row * (CellSize + CellGap);
        if (px >= cx && px < cx + CellSize && py >= cy && py < cy + CellSize)
            return (row, col);

        return null;
    }

    private int BoardOriginX() => (_renderer.WindowWidth - _board.Cols * (CellSize + CellGap)) / 2;

    private void RenderMenu()
    {
        var cx = _renderer.WindowWidth / 2;
        var cy = _renderer.WindowHeight / 2;

        const string title = "MINESWEEPER";
        var tw = GameRenderer.TextWidth(title, 4);
        _renderer.DrawText(title, cx - tw / 2, cy - 130, 4, 255, 220, 50);

        const string sub = "CLICK A DIFFICULTY TO START";
        var sw = GameRenderer.TextWidth(sub, 2);
        _renderer.DrawText(sub, cx - sw / 2, cy - 50, 2, 200, 200, 200);

        string[] labels = ["EASY", "MEDIUM", "HARD"];
        string[] sublabels = ["9x9  10 MINES", "16x16 40 MINES", "16x30 99 MINES"];
        (byte R, byte G, byte B)[] colors = [(80, 180, 80), (80, 150, 220), (220, 80, 80)];
        const int bw = 160,
            bh = 44,
            gap = 20;
        const int totalW = bw * 3 + gap * 2;
        var startX = cx - totalW / 2;
        var startY = cy + 20;

        for (var i = 0; i < 3; i++)
        {
            var bx = startX + i * (bw + gap);
            var (lr, lg, lb) = colors[i];
            _renderer.FillRect(bx, startY, bw, bh, lr, lg, lb);
            _renderer.DrawThickRect(bx, startY, bw, bh, 2, 255, 255, 255);

            var lw = GameRenderer.TextWidth(labels[i], 2);
            _renderer.DrawText(labels[i], bx + (bw - lw) / 2, startY + 6, 2, 255, 255, 255);

            var sw2 = GameRenderer.TextWidth(sublabels[i], 1);
            _renderer.DrawText(sublabels[i], bx + (bw - sw2) / 2, startY + 26, 1, 230, 230, 230);
        }

        var hsY = startY + bh + 40;
        const string hsTitle = "BEST TIMES";
        var htw = GameRenderer.TextWidth(hsTitle, 2);
        _renderer.DrawText(hsTitle, cx - htw / 2, hsY, 2, 255, 200, 50);

        string[] diffs = ["EASY", "MEDIUM", "HARD"];
        Difficulty[] diffEnums = [Difficulty.Easy, Difficulty.Medium, Difficulty.Hard];
        for (var i = 0; i < 3; i++)
        {
            var best = _scores.BestTime(diffEnums[i]);
            var line = best.HasValue ? $"{diffs[i]}  {best.Value}S" : $"{diffs[i]}  ---";
            var lw = GameRenderer.TextWidth(line, 2);
            _renderer.DrawText(line, cx - lw / 2, hsY + 30 + i * 22, 2, 180, 180, 180);
        }

        const string hint = "R TO RESTART   1 2 3 FOR DIFFICULTY";
        var hw = GameRenderer.TextWidth(hint, 1);
        _renderer.DrawText(hint, cx - hw / 2, _renderer.WindowHeight - 30, 1, 120, 120, 120);
    }

    private void RenderHeader()
    {
        _renderer.FillRect(0, 0, _renderer.WindowWidth, HeaderHeight, 60, 60, 60);
        _renderer.DrawLine(0, HeaderHeight, _renderer.WindowWidth, HeaderHeight, 80, 80, 80);

        var cx = _renderer.WindowWidth / 2;
        const int cy = HeaderHeight / 2;

        var remaining = _board.TotalMines - _board.FlagCount;
        var mineStr = $"*{Math.Max(remaining, 0):D3}";
        _renderer.DrawText(mineStr, 20, cy - GameRenderer.TextHeight(3) / 2, 3, 255, 80, 80);

        var timeStr = $"{Math.Min(_elapsedSeconds, 999):D3}";
        var tw = GameRenderer.TextWidth(timeStr, 3);
        _renderer.DrawText(
            timeStr,
            _renderer.WindowWidth - 20 - tw,
            cy - GameRenderer.TextHeight(3) / 2,
            3,
            80,
            200,
            255
        );

        DrawSmiley(cx, cy, 18, _phase == GamePhase.Lost, _phase == GamePhase.Won);

        var diffLabel = _difficulty.ToString().ToUpper();
        var dw = GameRenderer.TextWidth(diffLabel, 1);
        _renderer.DrawText(diffLabel, cx - dw / 2, 4, 1, 140, 140, 140);
    }

    private void DrawSmiley(int cx, int cy, int r, bool dead, bool won)
    {
        DrawCircleFilled(cx, cy, r, 220, 200, 50);
        DrawCircleOutline(cx, cy, r, 60, 60, 0);

        if (dead)
        {
            _renderer.DrawLine(cx - 8, cy - 5, cx - 4, cy - 1, 0, 0, 0);
            _renderer.DrawLine(cx - 4, cy - 5, cx - 8, cy - 1, 0, 0, 0);
            _renderer.DrawLine(cx + 4, cy - 5, cx + 8, cy - 1, 0, 0, 0);
            _renderer.DrawLine(cx + 8, cy - 5, cx + 4, cy - 1, 0, 0, 0);
            for (var dx = -6; dx <= 6; dx++)
                _renderer.FillRect(cx + dx, cy + 4 + Math.Abs(dx) / 2, 1, 1, 0, 0, 0);
        }
        else if (won)
        {
            _renderer.FillRect(cx - 10, cy - 5, 8, 4, 0, 0, 0);
            _renderer.FillRect(cx + 2, cy - 5, 8, 4, 0, 0, 0);
            for (var dx = -6; dx <= 6; dx++)
                _renderer.FillRect(cx + dx, cy + 5 - Math.Abs(dx) / 3, 1, 2, 0, 0, 0);
        }
        else
        {
            _renderer.FillRect(cx - 8, cy - 5, 3, 4, 0, 0, 0);
            _renderer.FillRect(cx + 5, cy - 5, 3, 4, 0, 0, 0);
            for (var dx = -6; dx <= 6; dx++)
                _renderer.FillRect(cx + dx, cy + 5 - Math.Abs(dx) / 3, 1, 2, 0, 0, 0);
        }
    }

    private void DrawCircleFilled(int cx, int cy, int r, byte red, byte green, byte blue)
    {
        for (var dy = -r; dy <= r; dy++)
        {
            for (var dx = -r; dx <= r; dx++)
            {
                if (dx * dx + dy * dy <= r * r)
                {
                    _renderer.FillRect(cx + dx, cy + dy, 1, 1, red, green, blue);
                }
            }
        }
    }

    private void DrawCircleOutline(int cx, int cy, int r, byte red, byte green, byte blue)
    {
        int x = r,
            y = 0,
            err = 0;
        while (x >= y)
        {
            void P(int px, int py) => _renderer.FillRect(px, py, 1, 1, red, green, blue);
            P(cx + x, cy + y);
            P(cx + y, cy + x);
            P(cx - y, cy + x);
            P(cx - x, cy + y);
            P(cx - x, cy - y);
            P(cx - y, cy - x);
            P(cx + y, cy - x);
            P(cx + x, cy - y);
            y++;
            err += 1 + 2 * y;
            if (2 * (err - x) + 1 <= 0)
            {
                continue;
            }
            x--;
            err += 1 - 2 * x;
        }
    }

    private void RenderBoard()
    {
        var originX = BoardOriginX();
        const int originY = HeaderHeight + BorderPad;

        var boardW = _board.Cols * (CellSize + CellGap);
        var boardH = _board.Rows * (CellSize + CellGap);
        _renderer.FillRect(
            originX - BorderPad,
            originY - BorderPad,
            boardW + BorderPad * 2,
            boardH + BorderPad * 2,
            50,
            50,
            50
        );

        foreach (var cell in _board.AllCells())
        {
            var px = originX + cell.Col * (CellSize + CellGap);
            var py = originY + cell.Row * (CellSize + CellGap);
            RenderCell(cell, px, py);
        }
    }

    private void RenderCell(Models.Cell cell, int px, int py)
    {
        if (!cell.IsRevealed)
        {
            _renderer.Draw3DRect(px, py, CellSize, CellSize, raised: true);

            if (!cell.IsFlagged)
            {
                return;
            }
            int mx = px + CellSize / 2,
                my = py + CellSize / 2;
            _renderer.DrawLine(mx, my - 9, mx, my + 7, 40, 40, 40); // pole
            _renderer.FillRect(mx, my - 9, 9, 6, 220, 60, 60); // flag
        }
        else if (cell.HasMine)
        {
            _renderer.FillRect(px, py, CellSize, CellSize, 180, 60, 60);
            DrawMineIcon(px + CellSize / 2, py + CellSize / 2);
        }
        else
        {
            _renderer.FillRect(px, py, CellSize, CellSize, 28, 28, 28);
            _renderer.DrawRect(px, py, CellSize, CellSize, 45, 45, 45);

            if (cell.AdjacentMines <= 0)
            {
                return;
            }
            var (r, g, b) = NumberColor(cell.AdjacentMines);
            var n = cell.AdjacentMines.ToString();
            var tw = GameRenderer.TextWidth(n, 2);
            var th = GameRenderer.TextHeight(2);
            _renderer.DrawText(n, px + (CellSize - tw) / 2, py + (CellSize - th) / 2, 2, r, g, b);
        }
    }

    private void DrawMineIcon(int cx, int cy)
    {
        DrawCircleFilled(cx, cy, 7, 20, 20, 20);
        for (var angle = 0; angle < 360; angle += 45)
        {
            var rad = angle * Math.PI / 180.0;
            var ex = cx + (int)(Math.Cos(rad) * 10);
            var ey = cy + (int)(Math.Sin(rad) * 10);
            _renderer.DrawLine(cx, cy, ex, ey, 20, 20, 20);
        }
        _renderer.FillRect(cx - 3, cy - 5, 2, 2, 200, 200, 200);
    }

    private static (byte R, byte G, byte B) NumberColor(int n) =>
        n switch
        {
            1 => (80, 130, 255),
            2 => (50, 200, 80),
            3 => (240, 80, 60),
            4 => (120, 60, 220),
            5 => (200, 60, 60),
            6 => (60, 200, 200),
            7 => (30, 30, 30),
            _ => (150, 150, 150),
        };

    private void RenderOverlay()
    {
        var won = _phase == GamePhase.Won;
        var alpha = (float)Math.Min(_overlayAlphaMs / 600.0, 1.0);
        var a = (byte)(alpha * 180);

        const int ow = 360;
        var oh = won ? 200 : 180;
        var ox = (_renderer.WindowWidth - ow) / 2;
        var oy = (_renderer.WindowHeight - oh) / 2;

        _renderer.FillRect(
            ox,
            oy,
            ow,
            oh,
            won ? (byte)20 : (byte)40,
            won ? (byte)60 : (byte)20,
            (byte)20
        );
        _renderer.DrawThickRect(
            ox,
            oy,
            ow,
            oh,
            3,
            won ? (byte)80 : (byte)220,
            won ? (byte)220 : (byte)80,
            (byte)50
        );

        var headline = won ? "YOU WIN!" : "GAME OVER";
        (var hr, byte hg, byte hb) = won
            ? ((byte)80, (byte)220, (byte)80)
            : ((byte)220, (byte)80, (byte)80);
        const int hs = 3;
        var hw = GameRenderer.TextWidth(headline, hs);
        _renderer.DrawText(headline, ox + (ow - hw) / 2, oy + 20, hs, hr, hg, hb);

        if (won)
        {
            var timeMsg = $"TIME  {_elapsedSeconds}S";
            var tmw = GameRenderer.TextWidth(timeMsg, 2);
            _renderer.DrawText(timeMsg, ox + (ow - tmw) / 2, oy + 60, 2, 200, 200, 200);

            var best = _scores.BestTime(_difficulty);
            if (best.HasValue && best.Value == _elapsedSeconds)
            {
                const string nr = "NEW RECORD!";
                var nrw = GameRenderer.TextWidth(nr, 2);
                _renderer.DrawText(nr, ox + (ow - nrw) / 2, oy + 86, 2, 255, 220, 50);
            }
        }

        const string btnText = "PLAY AGAIN";
        const int bw = 200,
            bh = 40;
        var bx = ox + (ow - bw) / 2;
        var by = oy + oh - bh - 20;
        _renderer.FillRect(
            bx,
            by,
            bw,
            bh,
            won ? (byte)60 : (byte)160,
            won ? (byte)160 : (byte)60,
            (byte)60
        );
        _renderer.DrawThickRect(bx, by, bw, bh, 2, 255, 255, 255);
        var btw = GameRenderer.TextWidth(btnText, 2);
        _renderer.DrawText(
            btnText,
            bx + (bw - btw) / 2,
            by + (bh - GameRenderer.TextHeight(2)) / 2,
            2,
            255,
            255,
            255
        );
    }
    // end AI-generated

    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;
        _renderer.Dispose();
    }
}
