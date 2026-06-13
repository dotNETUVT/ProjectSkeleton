using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;

public enum AppScreen { Menu, Playing }

public class MenuState
{
    public string PlayerName      = "";
    public int    SelectedDiff    = 1;   // default Medium
    public bool   NameActive      = true;
}

public sealed class GameRenderer : IDisposable
{
    // ── Layout ───────────────────────────────────────────────────────────────
    public const int CellSize     = 80;
    public const int CellDraw     = 74;
    public const int BoardOffsetX = 20;
    public const int BoardOffsetY = 160;
    public const int WindowWidth  = MinesweeperGame.Cols * CellSize + BoardOffsetX * 2;
    public const int WindowHeight = BoardOffsetY + MinesweeperGame.Rows * CellSize + 60;

    // Difficulty button rects (for click detection in Program.cs)
    public static Rectangle<int>[] DiffButtons()
    {
        int y = 174; int h = 44;
        int w = (WindowWidth - 10 * 5) / 4;
        return Enumerable.Range(0, 4)
            .Select(i => new Rectangle<int> { Origin = new(10 + i * (w + 10), y), Size = new(w, h) })
            .ToArray();
    }

    // ── Palette ───────────────────────────────────────────────────────────────
    private static (byte R, byte G, byte B) ColBg        = (10, 14, 28);
    private static (byte R, byte G, byte B) ColPanel     = (20, 26, 50);
    private static (byte R, byte G, byte B) ColCard      = (28, 36, 65);
    private static (byte R, byte G, byte B) ColHidden    = (36, 48, 85);
    private static (byte R, byte G, byte B) ColHiddenTop = (55, 72, 118);
    private static (byte R, byte G, byte B) ColHover     = (50, 66, 110);
    private static (byte R, byte G, byte B) ColHoverTop  = (72, 95, 148);
    private static (byte R, byte G, byte B) ColGemHi     = (50, 220, 130);
    private static (byte R, byte G, byte B) ColGemLo     = (20, 150,  75);
    private static (byte R, byte G, byte B) ColGemShine  = (190, 255, 220);
    private static (byte R, byte G, byte B) ColBombOut   = (190,  35,  35);
    private static (byte R, byte G, byte B) ColBombIn    = (255, 100,  50);
    private static (byte R, byte G, byte B) ColBombSpk   = (220,  65,  45);
    private static (byte R, byte G, byte B) ColGold      = (255, 200,  50);
    private static (byte R, byte G, byte B) ColSilver     = (200, 200, 200);
    private static (byte R, byte G, byte B) ColBronze     = (180, 120,  60);
    private static (byte R, byte G, byte B) ColFuse       = (180, 140,  60);
    private static (byte R, byte G, byte B) ColWin       = ( 50, 215,  95);
    private static (byte R, byte G, byte B) ColLose      = (215,  50,  50);
    private static (byte R, byte G, byte B) ColText      = (235, 242, 255);
    private static (byte R, byte G, byte B) ColTextDim   = (155, 168, 205);
    private static (byte R, byte G, byte B) ColAccent    = ( 80, 160, 255);

    // Difficulty accent colors
    private static (byte R, byte G, byte B)[] DiffColors =
    [
        (50,  200, 100),   // Easy  - green
        (80,  160, 255),   // Medium - blue
        (255, 160,  50),   // Hard  - orange
        (220,  60,  60),   // Extreme - red
    ];

    private readonly Sdl     _sdl;
    private readonly IntPtr  _renderer;
    private bool _disposed;

    // Animation: track tick when each cell was first seen as revealed
    private readonly Dictionary<(int, int), long> _revealTick = new();

    public GameRenderer(Sdl sdl, IntPtr renderer)
    {
        _sdl      = sdl;
        _renderer = renderer;
    }

    // ═══════════════════════════════════════════════════════════════════════
    //  MENU RENDER
    // ═══════════════════════════════════════════════════════════════════════

    public void RenderMenu(MenuState menu, ScoreManager scores)
    {
        unsafe
        {
            var r = (Renderer*)_renderer;
            long tick = Environment.TickCount64;

            SetColor(r, ColBg);
            _sdl.RenderClear(r);

            // ── Title panel ─────────────────────────────────────────────
            FillRoundedRect(r, 10, 10, WindowWidth - 20, 70, ColPanel);
            DrawPixelText(r, "MINES", WindowWidth / 2 - 45, 18, ColGold, 3);
            DrawPixelText(r, "FIND ALL SAFE TILES", WindowWidth / 2 - 57, 54, ColTextDim, 1);

            // ── Name input ──────────────────────────────────────────────
            DrawPixelText(r, "YOUR NAME", 18, 88, ColTextDim, 2);

            bool inputActive = menu.NameActive;
            var inputBorder = inputActive ? ColAccent : ColTextDim;
            FillRoundedRect(r, 14, 108, WindowWidth - 28, 40, ColCard);
            DrawRoundedBorder(r, 14, 108, WindowWidth - 28, 40, inputBorder);

            string displayName = menu.PlayerName;
            bool   cursorOn    = tick % 1000 < 500;
            string nameRender  = displayName + (inputActive && cursorOn ? "|" : "");
            DrawPixelText(r, nameRender.Length > 0 ? nameRender : (inputActive ? "" : "ENTER NAME..."),
                28, 119, nameRender.Length > 0 ? ColText : ColTextDim, 2);

            // ── Difficulty selection ─────────────────────────────────────
            DrawPixelText(r, "DIFFICULTY", 18, 158, ColTextDim, 2);
            var btns = DiffButtons();
            for (int i = 0; i < 4; i++)
            {
                var btn = btns[i];
                bool sel = menu.SelectedDiff == i;
                var  dc  = DiffColors[i];
                var  bg  = sel ? dc : ColCard;

                FillRoundedRect(r, btn.Origin.X, btn.Origin.Y, btn.Size.X, btn.Size.Y, bg);
                if (sel)
                    DrawRoundedBorder(r, btn.Origin.X, btn.Origin.Y, btn.Size.X, btn.Size.Y, dc);

                string label = MinesweeperGame.Difficulties[i].Name;
                int    lw    = label.Length * 12; // scale=2: 6*2=12px per char
                var    tc    = sel ? ColBg : dc;
                DrawPixelText(r, label, btn.Origin.X + btn.Size.X / 2 - lw / 2, btn.Origin.Y + 15, tc, 2);
            }

            // Mine count hint
            int mines = MinesweeperGame.Difficulties[menu.SelectedDiff].MineCount;
            string hint = $"{mines} MINES  {25 - mines} SAFE TILES";
            DrawPixelText(r, hint, WindowWidth / 2 - hint.Length * 6 / 2, 226, DiffColors[menu.SelectedDiff], 1);

            // ── Leaderboard ──────────────────────────────────────────────
            FillRoundedRect(r, 10, 242, WindowWidth - 20, 300, ColPanel);
            DrawPixelText(r, "LEADERBOARD", WindowWidth / 2 - 66, 252, ColGold, 2);

            // Column headers
            DrawPixelText(r, "RANK", 18,  280, ColTextDim, 1);
            DrawPixelText(r, "NAME",  62,  280, ColTextDim, 1);
            DrawPixelText(r, "DIFF", 210, 280, ColTextDim, 1);
            DrawPixelText(r, "SCORE", 280, 280, ColTextDim, 1);
            DrawPixelText(r, "DATE",  370, 280, ColTextDim, 1);

            // Separator line
            SetColor(r, ColAccent);
            var sep = new Rectangle<int> { Origin = new(18, 292), Size = new(WindowWidth - 36, 1) };
            _sdl.RenderFillRect(r, ref sep);

            var top = scores.GetTop(8);
            for (int i = 0; i < top.Count; i++)
            {
                var e   = top[i];
                int ey  = 298 + i * 28;

                // Alternate row shading
                if (i % 2 == 0)
                {
                    var shade = new Rectangle<int> { Origin = new(14, ey - 2), Size = new(WindowWidth - 28, 26) };
                    _sdl.SetRenderDrawBlendMode(r, BlendMode.Blend);
                    _sdl.SetRenderDrawColor(r, 255, 255, 255, 10);
                    _sdl.RenderFillRect(r, ref shade);
                    _sdl.SetRenderDrawBlendMode(r, BlendMode.None);
                }

                // Rank
                var rankCol = i == 0 ? ColGold : i == 1 ? ColSilver : i == 2 ? ColBronze : ColTextDim;
                DrawPixelText(r, $"{i + 1}.", 20, ey, rankCol, 1);

                // Name (truncated to 10 chars)
                string name = e.Name.Length > 10 ? e.Name[..10] : e.Name;
                DrawPixelText(r, name.ToUpper(), 58, ey, ColText, 1);

                // Difficulty colored
                int di = Array.FindIndex(MinesweeperGame.Difficulties, d => d.Name == e.Difficulty);
                var dc = di >= 0 ? DiffColors[di] : ColTextDim;
                string shortDiff = e.Difficulty.Length > 3 ? e.Difficulty[..3] : e.Difficulty;
                DrawPixelText(r, shortDiff, 210, ey, dc, 1);

                DrawPixelText(r, e.Score.ToString(), 280, ey, ColGold, 1);
                DrawPixelText(r, e.Date, 368, ey, ColTextDim, 1);
            }

            if (top.Count == 0)
                DrawPixelText(r, "NO RECORDS YET - BE THE FIRST!",
                    WindowWidth / 2 - 93, 330, ColTextDim, 1);

            // ── Start prompt ─────────────────────────────────────────────
            bool canStart = menu.PlayerName.Trim().Length > 0;
            if (canStart)
            {
                bool blink = tick % 800 < 500;
                if (blink)
                {
                    FillRoundedRect(r, 40, WindowHeight - 56, WindowWidth - 80, 40, ColAccent);
                    DrawPixelText(r, "PRESS ENTER TO PLAY",
                        WindowWidth / 2 - 19 * 12 / 2, WindowHeight - 47, ColBg, 2);
                }
            }
            else
            {
                DrawPixelText(r, "TYPE YOUR NAME ABOVE TO START",
                    WindowWidth / 2 - 29 * 6 / 2, WindowHeight - 44, ColTextDim, 1);
            }

            _sdl.RenderPresent(r);
        }
    }

    // ═══════════════════════════════════════════════════════════════════════
    //  GAME RENDER
    // ═══════════════════════════════════════════════════════════════════════

    public void RenderGame(MinesweeperGame game)
    {
        unsafe
        {
            var r    = (Renderer*)_renderer;
            long now = Environment.TickCount64;

            SetColor(r, ColBg);
            _sdl.RenderClear(r);

            int mx, my;
            _sdl.GetMouseState(&mx, &my);

            DrawGameHud(r, game);
            DrawBoard(r, game, mx, my, now);

            if (game.State != GameState.Playing)
                DrawGameOverlay(r, game);

            _sdl.RenderPresent(r);
        }
    }

    // ── HUD ──────────────────────────────────────────────────────────────────

    private unsafe void DrawGameHud(Renderer* r, MinesweeperGame game)
    {
        FillRoundedRect(r, 10, 8, WindowWidth - 20, BoardOffsetY - 18, ColPanel);

        // Player name + difficulty (scale=2)
        int di = Array.FindIndex(MinesweeperGame.Difficulties, d => d.Name == game.DifficultyName);
        var dc = di >= 0 ? DiffColors[di] : ColAccent;

        string pname = game.PlayerName.ToUpper();
        DrawPixelText(r, pname, 22, 16, ColText, 2);
        string dname = game.DifficultyName;
        DrawPixelText(r, dname, WindowWidth - dname.Length * 12 - 18, 16, dc, 2);

        // Timer (centered, scale=2)
        int secs = (int)game.Elapsed.TotalSeconds;
        int mins = secs / 60; secs %= 60;
        string timeStr = $"{mins:D2}:{secs:D2}";
        DrawPixelText(r, timeStr, WindowWidth / 2 - timeStr.Length * 12 / 2, 16, ColTextDim, 2);

        // Safe / mines counters (scale=2)
        int revealed = game.SafeRevealed;
        int total    = game.TotalSafe;
        string safeStr  = $"SAFE: {revealed}/{total}";
        string mineStr  = $"MINES: {game.MineCount}";
        DrawPixelText(r, safeStr, 22, 48, ColGemHi, 2);
        DrawPixelText(r, mineStr, WindowWidth - mineStr.Length * 12 - 18, 48, ColLose, 2);

        // Progress bar
        int barW = WindowWidth - 44;
        FillRoundedRect(r, 22, 82, barW, 10, ColCard);
        if (total > 0)
        {
            int fillW = (int)((float)revealed / total * barW);
            if (fillW > 4)
                FillRoundedRect(r, 22, 82, fillW, 10, ColGemHi);
        }

        // Controls hint (scale=1, bright dim)
        DrawPixelText(r, "R=MENU  SPACE=STOP  ESC=QUIT", 22, 104, ColTextDim, 1);
    }

    // ── Board ─────────────────────────────────────────────────────────────────

    private unsafe void DrawBoard(Renderer* r, MinesweeperGame game, int mx, int my, long now)
    {
        // Board frame shadow
        FillRoundedRect(r, BoardOffsetX - 8, BoardOffsetY - 8,
            MinesweeperGame.Cols * CellSize + 16,
            MinesweeperGame.Rows * CellSize + 16,
            ColCard);

        for (int row = 0; row < MinesweeperGame.Rows; row++)
        for (int col = 0; col < MinesweeperGame.Cols; col++)
        {
            int  x    = BoardOffsetX + col * CellSize;
            int  y    = BoardOffsetY + row * CellSize;
            var  cell = game.GetCell(row, col);
            bool hover = !cell.IsRevealed
                      && game.State == GameState.Playing
                      && mx >= x + 3 && mx < x + CellDraw - 3
                      && my >= y + 3 && my < y + CellDraw - 3;

            // Track reveal animation
            if (cell.IsRevealed && !_revealTick.ContainsKey((row, col)))
                _revealTick[(row, col)] = now;
            if (!cell.IsRevealed && _revealTick.ContainsKey((row, col)))
                _revealTick.Remove((row, col));

            float anim = 1f;
            if (_revealTick.TryGetValue((row, col), out long rt))
            {
                float t = (float)(now - rt) / 220f;
                anim = t >= 1f ? 1f : EaseOutBack(t);
            }

            DrawCell(r, x, y, cell, hover, anim);
        }
    }

    // [AI-generated start] — easing formula suggested by Claude
    private static float EaseOutBack(float t)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        return 1f + c3 * (float)Math.Pow(t - 1, 3) + c1 * (float)Math.Pow(t - 1, 2);
    }
    // [AI-generated end]

    private unsafe void DrawCell(Renderer* r, int x, int y, Cell cell, bool hover, float anim)
    {
        int d = 3;
        int cx = x + d, cy = y + d, cw = CellDraw, ch = CellDraw;

        if (!cell.IsRevealed)
        {
            // Gradient fill (lighter at top)
            var bg  = hover ? ColHover    : ColHidden;
            var top = hover ? ColHoverTop : ColHiddenTop;

            for (int i = 0; i < ch; i++)
            {
                float t  = (float)i / ch;
                byte  rr = (byte)(bg.R + (top.R - bg.R) * (1f - t) * 0.45f);
                byte  gg = (byte)(bg.G + (top.G - bg.G) * (1f - t) * 0.45f);
                byte  bb = (byte)(bg.B + (top.B - bg.B) * (1f - t) * 0.45f);
                SetColor(r, (rr, gg, bb));
                int rx = cx + (i < 6 ? 6 - i : i > ch - 7 ? i - (ch - 7) : 0);
                int rw = cw - (i < 6 ? (6 - i) * 2 : i > ch - 7 ? (i - (ch - 7)) * 2 : 0);
                if (rw > 0)
                {
                    var line = new Rectangle<int> { Origin = new(rx, cy + i), Size = new(rw, 1) };
                    _sdl.RenderFillRect(r, ref line);
                }
            }

            // Gloss
            _sdl.SetRenderDrawBlendMode(r, BlendMode.Blend);
            _sdl.SetRenderDrawColor(r, 200, 220, 255, hover ? (byte)45 : (byte)25);
            var gloss = new Rectangle<int> { Origin = new(cx + 4, cy + 4), Size = new(cw - 8, ch / 3) };
            _sdl.RenderFillRect(r, ref gloss);
            _sdl.SetRenderDrawBlendMode(r, BlendMode.None);

            // Edges
            var edgeTopH = hover ? (( byte)130, (byte)165, (byte)230) : ((byte)110, (byte)140, (byte)205);
            var edgeTopV = hover ? (( byte)110, (byte)145, (byte)210) : (( byte)90, (byte)120, (byte)185);
            DrawLine(r, cx + 6, cy + 1,      cx + cw - 6, cy + 1,      edgeTopH);
            DrawLine(r, cx + 1, cy + 6,      cx + 1,      cy + ch - 6, edgeTopV);
            DrawLine(r, cx + 6, cy + ch - 1, cx + cw - 6, cy + ch - 1, ((byte)12, (byte)16, (byte)36));
            DrawLine(r, cx + cw - 1, cy + 6, cx + cw - 1, cy + ch - 6, ((byte)12, (byte)16, (byte)36));
        }
        else if (cell.IsMine)
        {
            FillRoundedRect(r, cx, cy, cw, ch, (50, 12, 12));
            int sz = (int)(20 * Math.Clamp(anim, 0f, 1.3f));
            if (sz > 0) DrawBomb(r, cx + cw / 2, cy + ch / 2, sz);

            // Red glow
            _sdl.SetRenderDrawBlendMode(r, BlendMode.Blend);
            _sdl.SetRenderDrawColor(r, 200, 30, 30, 55);
            var glow = new Rectangle<int> { Origin = new(cx - 3, cy - 3), Size = new(cw + 6, ch + 6) };
            _sdl.RenderFillRect(r, ref glow);
            _sdl.SetRenderDrawBlendMode(r, BlendMode.None);
        }
        else
        {
            FillRoundedRect(r, cx, cy, cw, ch, (14, 36, 26));
            int sz = (int)(22 * Math.Clamp(anim, 0f, 1.3f));
            if (sz > 0) DrawGem(r, cx + cw / 2, cy + ch / 2, sz);

            // Green glow
            _sdl.SetRenderDrawBlendMode(r, BlendMode.Blend);
            _sdl.SetRenderDrawColor(r, 40, 200, 100, 40);
            var glow = new Rectangle<int> { Origin = new(cx - 3, cy - 3), Size = new(cw + 6, ch + 6) };
            _sdl.RenderFillRect(r, ref glow);
            _sdl.SetRenderDrawBlendMode(r, BlendMode.None);
        }
    }

    // ── Gem ──────────────────────────────────────────────────────────────────

    // [AI-generated start] — diamond gradient + shine math suggested by Claude
    private unsafe void DrawGem(Renderer* r, int cx, int cy, int size)
    {
        for (int dy = -size; dy <= size; dy++)
        {
            float t  = (float)(dy + size) / (size * 2);
            byte  rr = (byte)(ColGemLo.R + (ColGemHi.R - ColGemLo.R) * (1 - t));
            byte  gg = (byte)(ColGemLo.G + (ColGemHi.G - ColGemLo.G) * (1 - t));
            byte  bb = (byte)(ColGemLo.B + (ColGemHi.B - ColGemLo.B) * (1 - t));
            int   hw = (int)(size * (1.0 - (double)Math.Abs(dy) / size));
            if (hw <= 0) continue;
            var line = new Rectangle<int> { Origin = new(cx - hw, cy + dy), Size = new(hw * 2, 1) };
            SetColor(r, (rr, gg, bb));
            _sdl.RenderFillRect(r, ref line);
        }

        // Shine
        _sdl.SetRenderDrawBlendMode(r, BlendMode.Blend);
        for (int dy = -size / 2; dy < 0; dy++)
        {
            int hw = (int)((size / 3.0) * (1.0 - (double)Math.Abs(dy) / (size / 2.0)));
            if (hw <= 0) continue;
            _sdl.SetRenderDrawColor(r, ColGemShine.R, ColGemShine.G, ColGemShine.B, 140);
            var shine = new Rectangle<int> { Origin = new(cx - hw - size / 4, cy + dy - size / 6), Size = new(hw * 2, 1) };
            _sdl.RenderFillRect(r, ref shine);
        }
        _sdl.SetRenderDrawBlendMode(r, BlendMode.None);
    }
    // [AI-generated end]

    // ── Bomb ─────────────────────────────────────────────────────────────────

    // [AI-generated start] — bomb + circle fill helpers suggested by Claude
    private unsafe void DrawBomb(Renderer* r, int cx, int cy, int rad)
    {
        DrawLine(r, cx - rad - 4, cy,     cx + rad + 4, cy,     ColBombSpk);
        DrawLine(r, cx,     cy - rad - 4, cx,     cy + rad + 4, ColBombSpk);
        DrawLine(r, cx - rad, cy - rad,   cx + rad, cy + rad,   ColBombSpk);
        DrawLine(r, cx + rad, cy - rad,   cx - rad, cy + rad,   ColBombSpk);
        FillCircle(r, cx, cy, rad, ColBombOut);
        FillCircle(r, cx - rad / 4, cy - rad / 4, rad / 3, ColBombIn);
        SetColor(r, ColFuse);
        DrawLine(r, cx + rad - 2, cy - rad + 2, cx + rad + 5, cy - rad - 5, ColFuse);
        SetColor(r, (255, 220, 50));
        var spark = new Rectangle<int> { Origin = new(cx + rad + 3, cy - rad - 8), Size = new(4, 4) };
        _sdl.RenderFillRect(r, ref spark);
    }

    private unsafe void FillCircle(Renderer* r, int cx, int cy, int rad, (byte R, byte G, byte B) color)
    {
        SetColor(r, color);
        for (int dy = -rad; dy <= rad; dy++)
        {
            int hw = (int)Math.Sqrt((double)rad * rad - (double)dy * dy);
            var line = new Rectangle<int> { Origin = new(cx - hw, cy + dy), Size = new(hw * 2, 1) };
            _sdl.RenderFillRect(r, ref line);
        }
    }
    // [AI-generated end]

    // ── Game overlay (win/lose) ───────────────────────────────────────────────

    private unsafe void DrawGameOverlay(Renderer* r, MinesweeperGame game)
    {
        _sdl.SetRenderDrawBlendMode(r, BlendMode.Blend);
        _sdl.SetRenderDrawColor(r, 0, 0, 0, 170);
        var dim = new Rectangle<int> { Origin = new(0, 0), Size = new(WindowWidth, WindowHeight) };
        _sdl.RenderFillRect(r, ref dim);
        _sdl.SetRenderDrawBlendMode(r, BlendMode.None);

        bool won   = game.State == GameState.Won;
        int  bx    = WindowWidth / 2 - 165;
        int  by    = WindowHeight / 2 - 75;
        var  ac    = won ? ColWin : ColLose;

        FillRoundedRect(r, bx, by, 330, 150, (18, 22, 42));
        DrawRoundedBorder(r, bx, by, 330, 150, ac);

        if (won)
        {
            DrawPixelText(r, "YOU WIN!", bx + 330/2 - 8*12/2, by + 16, ColWin, 2);
            DrawPixelText(r, $"SCORE: {game.Score}", bx + 330/2 - ($"SCORE: {game.Score}").Length * 12 / 2, by + 52, ColGold, 2);
            DrawPixelText(r, "R = BACK TO MENU", bx + 330/2 - 16*6/2, by + 108, ColTextDim, 1);
        }
        else
        {
            DrawPixelText(r, "BOOM!", bx + 330/2 - 5*12/2, by + 16, ColLose, 2);
            DrawPixelText(r, "YOU HIT A MINE!", bx + 330/2 - 15*12/2, by + 52, ColText, 2);
            DrawPixelText(r, "R = BACK TO MENU", bx + 330/2 - 16*6/2, by + 108, ColTextDim, 1);
        }
    }

    // ── Drawing helpers ───────────────────────────────────────────────────────

    private unsafe void FillRoundedRect(Renderer* r, int x, int y, int w, int h, (byte R, byte G, byte B) color)
    {
        SetColor(r, color);
        const int cr = 7;
        var mid = new Rectangle<int> { Origin = new(x + cr, y),      Size = new(w - cr * 2, h) };
        var lft = new Rectangle<int> { Origin = new(x,      y + cr), Size = new(cr, h - cr * 2) };
        var rgt = new Rectangle<int> { Origin = new(x + w - cr, y + cr), Size = new(cr, h - cr * 2) };
        _sdl.RenderFillRect(r, ref mid);
        _sdl.RenderFillRect(r, ref lft);
        _sdl.RenderFillRect(r, ref rgt);
        for (int i = 1; i <= cr; i++)
        {
            int len = (int)Math.Sqrt((double)cr * cr - (double)(cr - i) * (cr - i));
            var tl = new Rectangle<int> { Origin = new(x + cr - len, y + i - 1),     Size = new(len, 1) };
            var tr = new Rectangle<int> { Origin = new(x + w - cr,   y + i - 1),     Size = new(len, 1) };
            var bl = new Rectangle<int> { Origin = new(x + cr - len, y + h - i),     Size = new(len, 1) };
            var br = new Rectangle<int> { Origin = new(x + w - cr,   y + h - i),     Size = new(len, 1) };
            _sdl.RenderFillRect(r, ref tl);
            _sdl.RenderFillRect(r, ref tr);
            _sdl.RenderFillRect(r, ref bl);
            _sdl.RenderFillRect(r, ref br);
        }
    }

    private unsafe void DrawRoundedBorder(Renderer* r, int x, int y, int w, int h, (byte R, byte G, byte B) color)
    {
        SetColor(r, color);
        const int cr = 7;
        _sdl.RenderDrawLine(r, x + cr, y,     x + w - cr, y);
        _sdl.RenderDrawLine(r, x + cr, y + h - 1, x + w - cr, y + h - 1);
        _sdl.RenderDrawLine(r, x,      y + cr, x,     y + h - cr);
        _sdl.RenderDrawLine(r, x + w - 1, y + cr, x + w - 1, y + h - cr);
        // Corner arcs (approximated with 3 pixels each)
        _sdl.RenderDrawLine(r, x + 2, y + 2, x + cr - 1, y + 2);
        _sdl.RenderDrawLine(r, x + 2, y + 2, x + 2, y + cr - 1);
        _sdl.RenderDrawLine(r, x + w - cr, y + 2, x + w - 3, y + 2);
        _sdl.RenderDrawLine(r, x + w - 3, y + 2, x + w - 3, y + cr - 1);
        _sdl.RenderDrawLine(r, x + 2, y + h - cr, x + 2, y + h - 3);
        _sdl.RenderDrawLine(r, x + 2, y + h - 3, x + cr - 1, y + h - 3);
        _sdl.RenderDrawLine(r, x + w - 3, y + h - cr, x + w - 3, y + h - 3);
        _sdl.RenderDrawLine(r, x + w - cr, y + h - 3, x + w - 3, y + h - 3);
    }

    private unsafe void DrawLine(Renderer* r, int x1, int y1, int x2, int y2, (byte R, byte G, byte B) c)
    {
        _sdl.SetRenderDrawColor(r, c.R, c.G, c.B, 255);
        _sdl.RenderDrawLine(r, x1, y1, x2, y2);
    }

    private unsafe void SetColor(Renderer* r, (byte R, byte G, byte B) c) =>
        _sdl.SetRenderDrawColor(r, c.R, c.G, c.B, 255);

    // ── Pixel font ────────────────────────────────────────────────────────────

    // [AI-generated start] — 5×7 bitmask font table generated by Claude (tedious to write by hand)
    private static readonly Dictionary<char, byte[]> Font = new()
    {
        ['0']=[0b01110,0b10001,0b10011,0b10101,0b11001,0b10001,0b01110],
        ['1']=[0b00100,0b01100,0b00100,0b00100,0b00100,0b00100,0b01110],
        ['2']=[0b01110,0b10001,0b00001,0b00110,0b01000,0b10000,0b11111],
        ['3']=[0b11111,0b00010,0b00100,0b00010,0b00001,0b10001,0b01110],
        ['4']=[0b00010,0b00110,0b01010,0b10010,0b11111,0b00010,0b00010],
        ['5']=[0b11111,0b10000,0b11110,0b00001,0b00001,0b10001,0b01110],
        ['6']=[0b01110,0b10000,0b10000,0b11110,0b10001,0b10001,0b01110],
        ['7']=[0b11111,0b00001,0b00010,0b00100,0b01000,0b01000,0b01000],
        ['8']=[0b01110,0b10001,0b10001,0b01110,0b10001,0b10001,0b01110],
        ['9']=[0b01110,0b10001,0b10001,0b01111,0b00001,0b00001,0b01110],
        ['A']=[0b01110,0b10001,0b10001,0b11111,0b10001,0b10001,0b10001],
        ['B']=[0b11110,0b10001,0b10001,0b11110,0b10001,0b10001,0b11110],
        ['C']=[0b01110,0b10001,0b10000,0b10000,0b10000,0b10001,0b01110],
        ['D']=[0b11110,0b10001,0b10001,0b10001,0b10001,0b10001,0b11110],
        ['E']=[0b11111,0b10000,0b10000,0b11110,0b10000,0b10000,0b11111],
        ['F']=[0b11111,0b10000,0b10000,0b11110,0b10000,0b10000,0b10000],
        ['G']=[0b01110,0b10001,0b10000,0b10111,0b10001,0b10001,0b01111],
        ['H']=[0b10001,0b10001,0b10001,0b11111,0b10001,0b10001,0b10001],
        ['I']=[0b01110,0b00100,0b00100,0b00100,0b00100,0b00100,0b01110],
        ['K']=[0b10001,0b10010,0b10100,0b11000,0b10100,0b10010,0b10001],
        ['L']=[0b10000,0b10000,0b10000,0b10000,0b10000,0b10000,0b11111],
        ['M']=[0b10001,0b11011,0b10101,0b10001,0b10001,0b10001,0b10001],
        ['N']=[0b10001,0b11001,0b10101,0b10011,0b10001,0b10001,0b10001],
        ['O']=[0b01110,0b10001,0b10001,0b10001,0b10001,0b10001,0b01110],
        ['P']=[0b11110,0b10001,0b10001,0b11110,0b10000,0b10000,0b10000],
        ['R']=[0b11110,0b10001,0b10001,0b11110,0b10100,0b10010,0b10001],
        ['S']=[0b01111,0b10000,0b10000,0b01110,0b00001,0b00001,0b11110],
        ['T']=[0b11111,0b00100,0b00100,0b00100,0b00100,0b00100,0b00100],
        ['U']=[0b10001,0b10001,0b10001,0b10001,0b10001,0b10001,0b01110],
        ['W']=[0b10001,0b10001,0b10001,0b10001,0b10101,0b11011,0b10001],
        ['X']=[0b10001,0b01010,0b00100,0b00100,0b00100,0b01010,0b10001],
        ['Y']=[0b10001,0b10001,0b01010,0b00100,0b00100,0b00100,0b00100],
        ['Z']=[0b11111,0b00001,0b00010,0b00100,0b01000,0b10000,0b11111],
        [' ']=[0,0,0,0,0,0,0],
        ['.']=[0,0,0,0,0,0,0b00100],
        [':']=[0,0b00100,0,0,0b00100,0,0],
        ['!']=[0b00100,0b00100,0b00100,0b00100,0b00100,0,0b00100],
        ['|']=[0b00100,0b00100,0b00100,0b00100,0b00100,0b00100,0b00100],
        ['/']=[0b00001,0b00010,0b00100,0b01000,0b10000,0,0],
        ['-']=[0,0,0,0b11111,0,0,0],
    };
    // [AI-generated end]

    private unsafe void DrawPixelText(Renderer* r, string text, int x, int y,
        (byte R, byte G, byte B) color, int scale = 1)
    {
        _sdl.SetRenderDrawColor(r, color.R, color.G, color.B, 255);
        int cx = x;
        foreach (char ch in text.ToUpper())
        {
            if (Font.TryGetValue(ch, out var rows))
            {
                for (int row = 0; row < 7; row++)
                for (int bit = 4; bit >= 0; bit--)
                {
                    if ((rows[row] & (1 << bit)) != 0)
                    {
                        var px = new Rectangle<int>
                        {
                            Origin = new(cx + (4 - bit) * scale, y + row * scale),
                            Size   = new(scale, scale)
                        };
                        _sdl.RenderFillRect(r, ref px);
                    }
                }
            }
            cx += 6 * scale;
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
    }
}
