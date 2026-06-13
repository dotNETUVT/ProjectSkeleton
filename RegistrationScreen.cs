using Silk.NET.SDL;

namespace TheAdventure;

/// <summary>
/// Blocking setup screen shown before the game starts.
/// Runs its own SDL event loop until the player clicks PLAY or presses Enter,
/// then returns a <see cref="PlayerProfile"/> the caller passes to <see cref="Game"/>.
/// Returns null if the player closes the window.
/// </summary>
public sealed class RegistrationScreen
{
    // ── Palette options ───────────────────────────────────────────────────
    private static readonly (byte R, byte G, byte B)[] SnakeColors =
    [
        (50,  255, 120),  // lime green  (default)
        (80,  180, 255),  // sky blue
        (255, 220,  50),  // yellow
        (180,  80, 255),  // purple
        (255, 100, 100),  // coral
        (255, 165,  50),  // orange
    ];

    private static readonly (byte R, byte G, byte B)[] FoodColors =
    [
        (220,  50,  50),  // red  (default)
        (255, 210,   0),  // gold
        (50,  210, 255),  // cyan
        (220,  50, 220),  // magenta
        (130, 255, 130),  // light green
        (255, 130,  50),  // orange
    ];

    // ── Layout constants ──────────────────────────────────────────────────
    private const int SwatchSize    = 52;
    private const int SwatchGap     = 12;
    private const int SwatchRowX    = 180;  // left edge of first swatch
    private const int SnakeSwatchY  = 220;
    private const int FoodSwatchY   = 360;
    private const int InputBoxX     = 180;
    private const int InputBoxY     = 130;
    private const int InputBoxW     = 440;
    private const int InputBoxH     = 42;
    private const int PlayBtnX      = 300;
    private const int PlayBtnY      = 490;
    private const int PlayBtnW      = 200;
    private const int PlayBtnH      = 52;

    // ── State ─────────────────────────────────────────────────────────────
    private readonly Sdl         _sdl;
    private readonly SdlRenderer _renderer;

    private string _name          = "";
    private int    _snakeColorIdx = 0;
    private int    _foodColorIdx  = 0;

    public RegistrationScreen(Sdl sdl, SdlRenderer renderer)
    {
        _sdl      = sdl;
        _renderer = renderer;
    }

    /// <summary>
    /// Blocks until the player confirms their choices.
    /// Returns null only when the OS close button is pressed.
    /// </summary>
    public PlayerProfile? Run()
    {
        var ev   = new Event();
        bool done = false;
        bool quit = false;

        while (!done)
        {
            while (_sdl.PollEvent(ref ev) != 0)
            {
                if (ev.Type == (uint)EventType.Quit)
                {
                    quit = true;
                    done = true;
                    break;
                }

                if (ev.Type == (uint)EventType.Keydown)
                {
                    var key = (KeyCode)ev.Key.Keysym.Scancode;
                    HandleKey(key, ref done);
                }

                if (ev.Type == (uint)EventType.Mousebuttondown && ev.Button.Button == 1)
                    HandleClick(ev.Button.X, ev.Button.Y, ref done);
            }

            Draw();
        }

        return quit ? null : BuildProfile();
    }

    // ── Input handlers ────────────────────────────────────────────────────

    private void HandleKey(KeyCode key, ref bool done)
    {
        // Letters A–Z
        if (key >= KeyCode.A && key <= KeyCode.Z && _name.Length < 12)
        {
            char c = (char)('A' + (key - KeyCode.A));
            _name += c;
            return;
        }

        // Digits 1–9
        if (key >= KeyCode.One && key <= KeyCode.Nine && _name.Length < 12)
        {
            _name += (char)('1' + (key - KeyCode.One));
            return;
        }

        switch (key)
        {
            case KeyCode.Zero when _name.Length < 12:
                _name += '0';
                break;
            case KeyCode.Backspace when _name.Length > 0:
                _name = _name[..^1];
                break;
            case KeyCode.Return:
            case KeyCode.KpEnter:
                done = true;
                break;
            case KeyCode.Escape:
                done = true;
                break;
        }
    }

    private void HandleClick(int mx, int my, ref bool done)
    {
        // Snake color swatches
        for (int i = 0; i < SnakeColors.Length; i++)
        {
            int sx = SwatchRowX + i * (SwatchSize + SwatchGap);
            if (InRect(mx, my, sx, SnakeSwatchY, SwatchSize, SwatchSize))
            {
                _snakeColorIdx = i;
                return;
            }
        }

        // Food color swatches
        for (int i = 0; i < FoodColors.Length; i++)
        {
            int fx = SwatchRowX + i * (SwatchSize + SwatchGap);
            if (InRect(mx, my, fx, FoodSwatchY, SwatchSize, SwatchSize))
            {
                _foodColorIdx = i;
                return;
            }
        }

        // PLAY button
        if (InRect(mx, my, PlayBtnX, PlayBtnY, PlayBtnW, PlayBtnH))
            done = true;
    }

    private static bool InRect(int mx, int my, int x, int y, int w, int h) =>
        mx >= x && mx < x + w && my >= y && my < y + h;

    private PlayerProfile BuildProfile() =>
        new PlayerProfile(
            _name.Length > 0 ? _name : "SNAKE",
            SnakeColors[_snakeColorIdx],
            FoodColors[_foodColorIdx]);

    // ── Rendering ─────────────────────────────────────────────────────────

    private void Draw()
    {
        // Background
        _renderer.SetDrawColor(18, 18, 30);
        _renderer.Clear();

        // Title
        PixelFont.DrawText(_renderer, "SNAKE SETUP", CenterX("SNAKE SETUP", 3), 30, (50, 255, 120), 3);

        // ── Name section ──────────────────────────────────────────────────
        PixelFont.DrawText(_renderer, "NAME YOUR SNAKE:", InputBoxX, 108, (180, 180, 210), 2);

        // Input box background + border
        _renderer.SetDrawColor(35, 35, 55);
        _renderer.FillRect(InputBoxX, InputBoxY, InputBoxW, InputBoxH);
        _renderer.SetDrawColor(100, 100, 160);
        _renderer.DrawRect(InputBoxX, InputBoxY, InputBoxW, InputBoxH);

        // Typed text + blinking cursor char
        string display = _name + "_";
        PixelFont.DrawText(_renderer, display, InputBoxX + 10, InputBoxY + 13, (240, 240, 255), 2);

        // ── Snake color section ───────────────────────────────────────────
        PixelFont.DrawText(_renderer, "SNAKE COLOR:", SwatchRowX, 198, (180, 180, 210), 2);

        for (int i = 0; i < SnakeColors.Length; i++)
        {
            int sx = SwatchRowX + i * (SwatchSize + SwatchGap);
            var (r, g, b) = SnakeColors[i];
            _renderer.SetDrawColor(r, g, b);
            _renderer.FillRect(sx, SnakeSwatchY, SwatchSize, SwatchSize);

            if (i == _snakeColorIdx)
            {
                _renderer.SetDrawColor(255, 255, 255);
                _renderer.DrawRect(sx - 3, SnakeSwatchY - 3, SwatchSize + 6, SwatchSize + 6);
            }
        }

        // ── Food color section ────────────────────────────────────────────
        PixelFont.DrawText(_renderer, "FOOD COLOR:", SwatchRowX, 338, (180, 180, 210), 2);

        for (int i = 0; i < FoodColors.Length; i++)
        {
            int fx = SwatchRowX + i * (SwatchSize + SwatchGap);
            var (r, g, b) = FoodColors[i];
            _renderer.SetDrawColor(r, g, b);
            _renderer.FillRect(fx, FoodSwatchY, SwatchSize, SwatchSize);

            if (i == _foodColorIdx)
            {
                _renderer.SetDrawColor(255, 255, 255);
                _renderer.DrawRect(fx - 3, FoodSwatchY - 3, SwatchSize + 6, SwatchSize + 6);
            }
        }

        // ── PLAY button ───────────────────────────────────────────────────
        _renderer.SetDrawColor(40, 160, 70);
        _renderer.FillRect(PlayBtnX, PlayBtnY, PlayBtnW, PlayBtnH);
        _renderer.SetDrawColor(80, 220, 110);
        _renderer.DrawRect(PlayBtnX, PlayBtnY, PlayBtnW, PlayBtnH);
        PixelFont.DrawText(_renderer, "PLAY", CenterX("PLAY", 3), PlayBtnY + 14, (255, 255, 255), 3);

        // ── Hint ──────────────────────────────────────────────────────────
        PixelFont.DrawText(_renderer, "TYPE NAME > PICK COLORS > CLICK PLAY OR PRESS ENTER",
            50, 578, (80, 80, 110), 1);

        _renderer.Present();
    }

    /// <summary>Returns the x offset that horizontally centres <paramref name="text"/> in the 800px window.</summary>
    private static int CenterX(string text, int scale) =>
        (800 - PixelFont.MeasureWidth(text, scale)) / 2;
}
