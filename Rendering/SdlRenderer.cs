using Silk.NET.SDL;
using TheAdventure.Entities;
using TheAdventure.GameState;
using TheAdventure.Map;

namespace TheAdventure.Rendering;

public class SdlRenderer : IDisposable
{
    private const int TileSize  = 32;
    private const int HudHeight = 64;

    private static (byte R, byte G, byte B, byte A) ColWall => (15, 10, 8, 255);
    private static (byte R, byte G, byte B, byte A) ColFloor => (90, 80, 65, 255);
    private static (byte R, byte G, byte B, byte A) ColKey => (255, 215, 0, 255);
    private static (byte R, byte G, byte B, byte A) ColExit => (50, 200, 100, 255);
    private static (byte R, byte G, byte B, byte A) ColPlayer => (100, 180, 255, 255);
    private static (byte R, byte G, byte B, byte A) ColMonster => (220, 60, 60, 255);
    private static (byte R, byte G, byte B, byte A) ColBackground => (8, 5, 3, 255);
    private static (byte R, byte G, byte B, byte A) ColHud => (15, 10, 5, 255);
    private static (byte R, byte G, byte B, byte A) ColText => (220, 200, 160, 255);
    private static (byte R, byte G, byte B, byte A) ColOverlay => (0, 0, 0, 200);

    private static (byte R, byte G, byte B, byte A) C(int r, int g, int b, int a = 255)
        => ((byte)r, (byte)g, (byte)b, (byte)a);

    private Sdl sdl;
    private IntPtr rendererPtr;

    public SdlRenderer(Sdl sdl, IntPtr renderer)
    {
        this.sdl = sdl;
        this.rendererPtr = renderer;
    }

    public void RenderFrame(
        GameStatus                status,
        DungeonMap?               map,
        Player?                   player,
        IReadOnlyList<Monster>    monsters,
        IReadOnlyList<ScoreEntry> scores,
        int                       currentLevel,
        int                       totalScore,
        int                       windowW,
        int                       windowH)
    {
        Clear(ColBackground);

        switch (status)
        {
            case GameStatus.MainMenu:
                DrawMainMenu(scores, windowW, windowH);
                break;
            case GameStatus.Playing when map is not null && player is not null:
                DrawGame(map, player, monsters, currentLevel, windowW, windowH);
                break;
            case GameStatus.LevelComplete when player is not null:
                DrawLevelComplete(player, currentLevel, windowW, windowH);
                break;
            case GameStatus.Won when player is not null:
                DrawWin(totalScore, windowW, windowH);
                break;
            case GameStatus.Lost:
                DrawLoss(windowW, windowH);
                break;
        }

        unsafe { sdl.RenderPresent((Renderer*)rendererPtr); }
    }

    private void DrawGame(
        DungeonMap map, Player player, IReadOnlyList<Monster> monsters,
        int level, int windowW, int windowH)
    {
        var mapPixelW = map.Cols * TileSize;
        var mapPixelH = map.Rows * TileSize;
        var offsetX   = Math.Max(0, (windowW - mapPixelW) / 2);
        var offsetY   = HudHeight + Math.Max(0, (windowH - HudHeight - mapPixelH) / 2);

        FillRect(0, 0, windowW, HudHeight, ColHud);

        for (var r = 0; r < map.Rows; r++)
        for (var c = 0; c < map.Cols; c++)
        {
            var x   = offsetX + c * TileSize;
            var y   = offsetY + r * TileSize;
            var col = map.Tiles[r, c] switch
            {
                TileType.Wall  => ColWall,
                TileType.Floor => ColFloor,
                TileType.Key   => ColKey,
                TileType.Exit  => ColExit,
                _              => ColFloor,
            };
            FillRect(x, y, TileSize, TileSize, col);
            OutlineRect(x, y, TileSize, TileSize, C(0, 0, 0, 50));
        }

        var exitX = offsetX + map.ExitPosition.Col * TileSize + 4;
        var exitY = offsetY + map.ExitPosition.Row * TileSize + 4;
        FillRect(exitX, exitY, TileSize - 8, TileSize - 8,
            player.HasKey ? C(80, 255, 140) : C(50, 120, 70));

        if (!player.HasKey)
        {
            var kx = offsetX + map.KeyPosition.Col * TileSize + TileSize / 2;
            var ky = offsetY + map.KeyPosition.Row * TileSize + TileSize / 2;
            DrawDiamond(kx, ky, 9, ColKey);
        }

        foreach (var m in monsters.Where(m => m.IsAlive))
        {
            var mx = offsetX + m.Col * TileSize + 2;
            var my = offsetY + m.Row * TileSize + 2;
            FillRect(mx, my, TileSize - 4, TileSize - 4, ColMonster);
            FillRect(mx + 5,  my + 6, 4, 4, C(255, 255, 255));
            FillRect(mx + 17, my + 6, 4, 4, C(255, 255, 255));
            FillRect(mx + 6,  my + 7, 2, 2, C(0, 0, 0));
            FillRect(mx + 18, my + 7, 2, 2, C(0, 0, 0));
        }

        var px = offsetX + player.Col * TileSize + 2;
        var py = offsetY + player.Row * TileSize + 2;
        FillRect(px, py, TileSize - 4, TileSize - 4, ColPlayer);
        FillRect(px + 4, py + 6, TileSize - 12, 8, C(200, 230, 255));

        DrawHud(player, level);
    }

    private void DrawHud(Player player, int level)
    {
        var keyStr = player.HasKey ? "[KEY OK]" : "[NO KEY]";
        DrawText($"LVL {level}  STEPS {player.Steps:D4}  TIME {player.ElapsedSeconds:F1}s  {keyStr}",
                 10, 12, ColText, 1);
        DrawText($"SCORE {player.CalculateScore()}", 10, 38, ColKey, 1);
    }

    private void DrawMainMenu(IReadOnlyList<ScoreEntry> scores, int w, int h)
    {
        DrawText("DUNGEON ESCAPE", w / 2 - 98, 100, ColKey, 2);
        DrawText("ENTER to start", w / 2 - 60, 185, ColText, 1);
        DrawText("WASD or ARROWS to move", w / 2 - 95, 210, ColText, 1);
        DrawText("Collect the KEY then reach the EXIT", w / 2 - 150, 235, ColText, 1);
        DrawText("Avoid the MONSTERS", w / 2 - 78, 260, ColText, 1);

        if (scores.Count > 0)
        {
            DrawText("HIGH SCORES", w / 2 - 47, 320, ColMonster, 1);
            var y = 348;
            foreach (var e in scores.Take(5))
            {
                DrawText(e.DisplayLine, w / 2 - 190, y, ColText, 1);
                y += 22;
            }
        }

        DrawText("ESC to quit", w / 2 - 46, h - 50, ColText, 1);
    }

    private void DrawLevelComplete(Player player, int level, int w, int h)
    {
        FillRect(0, 0, w, h, ColOverlay);
        DrawText($"LEVEL {level} COMPLETE", w / 2 - 110, h / 2 - 60, ColKey, 2);
        DrawText($"Steps {player.Steps}   Time {player.ElapsedSeconds:F1}s", w / 2 - 110, h / 2 + 5, ColText, 1);
        DrawText("ENTER for next level", w / 2 - 85, h / 2 + 50, ColText, 1);
    }

    private void DrawWin(int totalScore, int w, int h)
    {
        FillRect(0, 0, w, h, ColOverlay);
        DrawText("YOU ESCAPED!", w / 2 - 84, h / 2 - 80, ColKey, 2);
        DrawText($"Final Score  {totalScore}", w / 2 - 80, h / 2 - 20, ColText, 1);
        DrawText("Score saved to high-score table", w / 2 - 135, h / 2 + 20, ColText, 1);
        DrawText("ENTER or ESC for menu", w / 2 - 95, h / 2 + 65, ColText, 1);
    }

    private void DrawLoss(int w, int h)
    {
        FillRect(0, 0, w, h, ColOverlay);
        DrawText("YOU WERE CAUGHT!", w / 2 - 112, h / 2 - 60, ColMonster, 2);
        DrawText("ENTER to retry  /  ESC for menu", w / 2 - 130, h / 2 + 30, ColText, 1);
    }

    private unsafe void SetColor((byte R, byte G, byte B, byte A) col)
    {
        sdl.SetRenderDrawColor((Renderer*)rendererPtr, col.R, col.G, col.B, col.A);
    }

    private unsafe void Clear((byte R, byte G, byte B, byte A) col)
    {
        SetColor(col);
        sdl.RenderClear((Renderer*)rendererPtr);
    }

    private void FillRect(int x, int y, int w, int h, (byte R, byte G, byte B, byte A) col)
    {
        SetColor(col);
        for (var row = y; row < y + h; row++)
            DrawHLine(x, x + w - 1, row);
    }

    private void OutlineRect(int x, int y, int w, int h, (byte R, byte G, byte B, byte A) col)
    {
        SetColor(col);
        DrawHLine(x, x + w - 1, y);
        DrawHLine(x, x + w - 1, y + h - 1);
        DrawVLine(x,         y, y + h - 1);
        DrawVLine(x + w - 1, y, y + h - 1);
    }

    private unsafe void DrawHLine(int x1, int x2, int y)
        => sdl.RenderDrawLine((Renderer*)rendererPtr, x1, y, x2, y);

    private unsafe void DrawVLine(int x, int y1, int y2)
        => sdl.RenderDrawLine((Renderer*)rendererPtr, x, y1, x, y2);

    private unsafe void DrawLine(int x1, int y1, int x2, int y2,
                                  (byte R, byte G, byte B, byte A) col)
    {
        SetColor(col);
        sdl.RenderDrawLine((Renderer*)rendererPtr, x1, y1, x2, y2);
    }

    private void DrawDiamond(int cx, int cy, int radius,
                              (byte R, byte G, byte B, byte A) col)
    {
        for (var i = -radius; i <= radius; i++)
        {
            var half = radius - Math.Abs(i);
            DrawLine(cx - half, cy + i, cx + half, cy + i, col);
        }
    }

    private static readonly IReadOnlyDictionary<char, bool[,]> GlyphMap = BuildGlyphs();

    private void DrawText(string text, int x, int y,
                          (byte R, byte G, byte B, byte A) col, int scale = 1)
    {
        var cx = x;
        foreach (var ch in text)
        {
            var key = char.ToUpper(ch);
            if (GlyphMap.TryGetValue(key, out var glyph))
            {
                for (var gy = 0; gy < 7; gy++)
                for (var gx = 0; gx < 5; gx++)
                    if (glyph[gy, gx])
                        FillRect(cx + gx * scale, y + gy * scale, scale, scale, col);
            }
            cx += 6 * scale;
        }
    }

    // AI-generated
    private static Dictionary<char, bool[,]> BuildGlyphs()
    {
        var raw = new Dictionary<char, string[]>
        {
            [' '] = ["     ","     ","     ","     ","     ","     ","     "],
            ['A'] = [" ### ","#   #","#   #","#####","#   #","#   #","#   #"],
            ['B'] = ["#### ","#   #","#   #","#### ","#   #","#   #","#### "],
            ['C'] = [" ####","#    ","#    ","#    ","#    ","#    "," ####"],
            ['D'] = ["#### ","#   #","#   #","#   #","#   #","#   #","#### "],
            ['E'] = ["#####","#    ","#    ","###  ","#    ","#    ","#####"],
            ['F'] = ["#####","#    ","#    ","###  ","#    ","#    ","#    "],
            ['G'] = [" ####","#    ","#    ","# ###","#   #","#   #"," ####"],
            ['H'] = ["#   #","#   #","#   #","#####","#   #","#   #","#   #"],
            ['I'] = ["#####","  #  ","  #  ","  #  ","  #  ","  #  ","#####"],
            ['J'] = ["#####","   # ","   # ","   # ","   # ","#  # "," ##  "],
            ['K'] = ["#   #","#  # ","# #  ","##   ","# #  ","#  # ","#   #"],
            ['L'] = ["#    ","#    ","#    ","#    ","#    ","#    ","#####"],
            ['M'] = ["#   #","## ##","# # #","#   #","#   #","#   #","#   #"],
            ['N'] = ["#   #","##  #","# # #","#  ##","#   #","#   #","#   #"],
            ['O'] = [" ### ","#   #","#   #","#   #","#   #","#   #"," ### "],
            ['P'] = ["#### ","#   #","#   #","#### ","#    ","#    ","#    "],
            ['Q'] = [" ### ","#   #","#   #","#   #","# # #","#  ##"," ## #"],
            ['R'] = ["#### ","#   #","#   #","#### ","# #  ","#  # ","#   #"],
            ['S'] = [" ####","#    ","#    "," ### ","    #","    #","#### "],
            ['T'] = ["#####","  #  ","  #  ","  #  ","  #  ","  #  ","  #  "],
            ['U'] = ["#   #","#   #","#   #","#   #","#   #","#   #"," ### "],
            ['V'] = ["#   #","#   #","#   #","#   #","#   #"," # # ","  #  "],
            ['W'] = ["#   #","#   #","#   #","# # #","## ##","#   #","#   #"],
            ['X'] = ["#   #"," # # ","  #  ","  #  ","  #  "," # # ","#   #"],
            ['Y'] = ["#   #","#   #"," # # ","  #  ","  #  ","  #  ","  #  "],
            ['Z'] = ["#####","    #","   # ","  #  "," #   ","#    ","#####"],
            ['0'] = [" ### ","#   #","#  ##","# # #","##  #","#   #"," ### "],
            ['1'] = ["  #  "," ##  ","  #  ","  #  ","  #  ","  #  ","#####"],
            ['2'] = [" ### ","#   #","    #"," ### ","#    ","#    ","#####"],
            ['3'] = [" ### ","#   #","    #"," ##  ","    #","#   #"," ### "],
            ['4'] = ["#   #","#   #","#   #","#####","    #","    #","    #"],
            ['5'] = ["#####","#    ","#    ","#### ","    #","    #","#### "],
            ['6'] = [" ### ","#    ","#    ","#### ","#   #","#   #"," ### "],
            ['7'] = ["#####","    #","   # ","  #  "," #   ","#    ","#    "],
            ['8'] = [" ### ","#   #","#   #"," ### ","#   #","#   #"," ### "],
            ['9'] = [" ### ","#   #","#   #"," ####","    #","    #"," ### "],
            [':'] = ["     ","  #  ","  #  ","     ","  #  ","  #  ","     "],
            ['.'] = ["     ","     ","     ","     ","     ","     ","  #  "],
            ['!'] = ["  #  ","  #  ","  #  ","  #  ","  #  ","     ","  #  "],
            ['/'] = ["    #","    #","   # ","  #  "," #   ","#    ","#    "],
            ['-'] = ["     ","     ","     ","#####","     ","     ","     "],
            ['_'] = ["     ","     ","     ","     ","     ","     ","#####"],
            ['['] = [" ##  "," #   "," #   "," #   "," #   "," #   "," ##  "],
            [']'] = [" ##  ","  #  ","  #  ","  #  ","  #  ","  #  "," ##  "],
            ['('] = ["   # ","  #  "," #   "," #   "," #   ","  #  ","   # "],
            [')'] = [" #   ","  #  ","   # ","   # ","   # ","  #  "," #   "],
            ['>'] = ["#    "," #   ","  #  ","   # ","  #  "," #   ","#    "],
            ['<'] = ["    #","   # ","  #  "," #   ","  #  ","   # ","    #"],
            ['?'] = [" ### ","#   #","    #"," ##  ","  #  ","     ","  #  "],
        };

        var result = new Dictionary<char, bool[,]>();
        foreach (var (ch, rows) in raw)
        {
            var glyph = new bool[7, 5];
            for (var r = 0; r < Math.Min(7, rows.Length); r++)
            for (var c = 0; c < Math.Min(5, rows[r].Length); c++)
                glyph[r, c] = rows[r][c] == '#';
            result[ch] = glyph;
        }
        return result;
    }
    // end AI-generated

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }
}
