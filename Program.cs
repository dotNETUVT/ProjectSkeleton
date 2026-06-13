using System.Diagnostics;
using System.Linq;
using System.Media;
using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;

public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());

        var timer = new Stopwatch();

        var ev = new Event();

        var sdlInitResult = sdl.Init(Sdl.InitVideo | Sdl.InitAudio | Sdl.InitEvents | Sdl.InitTimer | Sdl.InitGamecontroller |
                                     Sdl.InitJoystick);
        if (sdlInitResult < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

        SoundPlayer? backgroundMusic = null;
        try
        {
            if (OperatingSystem.IsWindows())
            {
                string musicFolder = Path.Combine(AppContext.BaseDirectory, "assets", "music");
                System.Console.WriteLine($"Looking for music in: {musicFolder}");

                string[] candidates = new[] { "background.wav", "background.mp3", "background.ogg" };
                string? found = null;
                foreach (var c in candidates)
                {
                    var p = Path.Combine(musicFolder, c);
                    if (File.Exists(p))
                    {
                        found = p;
                        break;
                    }
                }

                if (found != null)
                {
                    System.Console.WriteLine($"Found music file: {found}");
                    var ext = Path.GetExtension(found);
                    if (ext.Equals(".wav", StringComparison.OrdinalIgnoreCase))
                    {
                        backgroundMusic = new SoundPlayer(found);
                        backgroundMusic.PlayLooping();
                        System.Console.WriteLine("WAV music started playing on loop.");
                        System.Threading.Thread.Sleep(100);
                    }
                    else
                    {
                        System.Console.WriteLine($"File {Path.GetFileName(found)} found, but only WAV is supported by the built-in player. Convert it to WAV or add a decoder (e.g. NAudio).");
                    }
                }
                else
                {
                    System.Console.WriteLine("No background audio found (looked for background.wav/.mp3/.ogg in assets/music).");
                }
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Warning: Could not load background music: {ex.Message}");
        }

        IntPtr window;
        unsafe
        {
            window = (IntPtr)sdl.CreateWindow(
                "Blackjack Tournament", Sdl.WindowposUndefined, Sdl.WindowposUndefined, 1000, 700,
                (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi
            );

            if (window == IntPtr.Zero)
            {
                var ex = sdl.GetErrorAsException();
                if (ex != null)
                {
                    throw ex;
                }

                throw new Exception("Failed to create window.");
            }
        }

        IntPtr renderer;
        unsafe
        {
            renderer = (IntPtr)sdl.CreateRenderer((Window*)window, -1, (uint)RendererFlags.Accelerated);
            sdl.RenderSetVSync((Renderer*)renderer, 1);
            sdl.RenderSetLogicalSize((Renderer*)renderer, 1000, 700);
        }

        if (renderer == IntPtr.Zero)
        {
            var ex = sdl.GetErrorAsException();
            if (ex != null)
            {
                throw ex;
            }

            throw new Exception("Failed to create renderer.");
        }

        var gameState = new GameState();
        var campaign = new CampaignGame(gameState);

        CardTextureCache? cardTextures;
        nint tableBackgroundTexture = 0;
        nint[] levelBackgroundTextures = new nint[Levels.Opponents.Length];
        unsafe
        {
            cardTextures = new CardTextureCache(sdl, (Renderer*)renderer);

            var r = (Renderer*)renderer;
            string[] assetRoots =
            [
                Path.Combine(AppContext.BaseDirectory, "assets"),
                Path.Combine(Directory.GetCurrentDirectory(), "assets"),
            ];

            string[] levelBackgroundNames = Levels.Opponents.Select(o => o.BackgroundFileBaseName).ToArray();

            foreach (var root in assetRoots)
            {
                if (!Directory.Exists(root))
                    continue;

                if (tableBackgroundTexture == 0)
                {
                    string? tablePick = FindBackgroundPath(root, "table", "felt");
                    if (tablePick != null)
                    {
                        var tex = TextureLoader.LoadPngAsTextureOrNull(sdl, r, tablePick);
                        if (tex != null)
                            tableBackgroundTexture = (nint)tex;
                    }
                }

                for (int i = 0; i < levelBackgroundTextures.Length; i++)
                {
                    if (levelBackgroundTextures[i] != 0)
                        continue;

                    string? levelPick = FindBackgroundPath(root, levelBackgroundNames[i]);
                    if (levelPick == null)
                        continue;

                    var tex = TextureLoader.LoadPngAsTextureOrNull(sdl, r, levelPick);
                    if (tex != null)
                        levelBackgroundTextures[i] = (nint)tex;
                }

                if (tableBackgroundTexture != 0 && levelBackgroundTextures.All(t => t != 0))
                    break;
            }
        }

        timer.Start();

        bool quit = false;
        string? inputBuffer = null;
        bool isSelectingCardForSwap = false;
        int mouseX = 0;
        int mouseY = 0;
        bool leftClick = false;
        int clickX = 0;
        int clickY = 0;
        string? toastMessage = null;
        double toastTtlSeconds = 0;
        
        int qPressCount = 0;
        bool debugModeActive = false;
        string? debugMenuState = null;
        string? debugBalanceInput = null;

        while (!quit)
        {
            while (sdl.PollEvent(ref ev) != 0)
            {
                if (ev.Type == (uint)EventType.Quit)
                {
                    quit = true;
                    break;
                }

                switch (ev.Type)
                {
                    case (uint)EventType.Keydown:
                    {
                        KeyCode key = (KeyCode)ev.Key.Keysym.Scancode;

                        if (key == KeyCode.Escape)
                        {
                            quit = true;
                            break;
                        }

                        if (key == KeyCode.Q)
                        {
                            qPressCount++;
                            if (qPressCount >= 6)
                            {
                                debugModeActive = true;
                                debugMenuState = "balance";
                                debugBalanceInput = null;
                                qPressCount = 0;
                            }
                        }
                        else
                        {
                            qPressCount = 0;
                        }

                        if (debugModeActive)
                        {
                            if (debugMenuState == "balance")
                            {
                                if (TryEditNumberBuffer(key, ref debugBalanceInput))
                                {
                                }
                                else if (key == KeyCode.Return && !string.IsNullOrEmpty(debugBalanceInput))
                                {
                                    if (decimal.TryParse(debugBalanceInput, out decimal balance) && balance > 0)
                                    {
                                        gameState.Balance = balance;
                                        debugMenuState = "level";
                                    }
                                }
                                else if (key == KeyCode.Escape)
                                {
                                    debugModeActive = false;
                                    debugMenuState = null;
                                }
                            }
                            else if (debugMenuState == "level")
                            {
                                int levelIndex = GetDigit(key) - 1;
                                if (levelIndex >= 0 && levelIndex < Levels.Opponents.Length)
                                {
                                    gameState.CurrentLevel = levelIndex;
                                    gameState.OpponentBalance = Levels.GetOpponent(levelIndex).StartingBalance;
                                    campaign = new CampaignGame(gameState);
                                    campaign.StartLevel();
                                    debugModeActive = false;
                                    debugMenuState = null;
                                }
                                else if (key == KeyCode.Escape)
                                {
                                    debugModeActive = false;
                                    debugMenuState = null;
                                }
                            }
                            break;
                        }
                        if (campaign.Phase == CampaignGame.CampaignPhase.OpeningStory || campaign.Phase == CampaignGame.CampaignPhase.LevelIntro)
                        {
                            if (key == KeyCode.Return)
                            {
                                campaign.StartLevel();
                                inputBuffer = null;
                            }
                        }
                        else if (campaign.Phase == CampaignGame.CampaignPhase.LevelStory)
                        {
                            if (key == KeyCode.Return)
                            {
                                campaign.AdvanceToNextLevel();
                                inputBuffer = null;
                            }
                        }
                        else if (campaign.Phase == CampaignGame.CampaignPhase.CampaignWon)
                        {
                            if (key == KeyCode.R)
                            {
                                campaign.RestartCampaign();
                                inputBuffer = null;
                            }
                        }
                        else if (campaign.Phase == CampaignGame.CampaignPhase.CampaignLost)
                        {
                            if (key == KeyCode.Return)
                            {
                                campaign.ShowLossStats();
                                inputBuffer = null;
                            }
                            else if (key == KeyCode.R)
                            {
                                campaign.RestartCampaign();
                                inputBuffer = null;
                            }
                        }
                        else if (campaign.Phase == CampaignGame.CampaignPhase.CampaignLostStats)
                        {
                            if (key == KeyCode.R)
                            {
                                campaign.RestartCampaign();
                                inputBuffer = null;
                            }
                        }
                        else if (campaign.Phase == CampaignGame.CampaignPhase.Playing)
                        {
                            var game = campaign.Game;

                            if (game.Phase == BlackjackGame.GamePhase.GameOver)
                            {
                                if (key == KeyCode.R)
                                {
                                    campaign.RestartCampaign();
                                    inputBuffer = null;
                                }

                                break;
                            }

                            if (game.Phase == BlackjackGame.GamePhase.Betting)
                            {
                                if (TryEditNumberBuffer(key, ref inputBuffer))
                                {
                                }
                                else if (key == KeyCode.Return && !string.IsNullOrEmpty(inputBuffer))
                                {
                                    if (decimal.TryParse(inputBuffer, out decimal bet))
                                    {
                                        TryGameAction(() => game.PlaceBet(bet), ref toastMessage, ref toastTtlSeconds);
                                        if (toastMessage == null)
                                            inputBuffer = null;
                                    }
                                }
                            }
                            else if (game.Phase == BlackjackGame.GamePhase.PlayerTurn)
                            {
                                if (key == KeyCode.H)
                                    game.Hit();
                                else if (key == KeyCode.S)
                                    game.Stand();
                                else if (key == KeyCode.D)
                                {
                                    TryGameAction(game.DoubleDown, ref toastMessage, ref toastTtlSeconds);
                                }
                                else if (key == KeyCode.P)
                                {
                                    TryGameAction(game.Split, ref toastMessage, ref toastTtlSeconds);
                                }
                                else if (key == KeyCode.V)
                                {
                                    if (game.PlayerPowerups.FirstOrDefault(p => p.Type == PowerupType.Peek) != null)
                                    {
                                        game.UsePeek();
                                        if (game.PeekedCard != null)
                                        {
                                            toastMessage = $"PEEKED: Next card is {game.PeekedCard}";
                                            toastTtlSeconds = 3;
                                        }
                                    }
                                    else
                                    {
                                        toastMessage = "No Peek powerup available";
                                        toastTtlSeconds = 2;
                                    }
                                }
                                else if (key == KeyCode.X)
                                {
                                    if (game.PlayerPowerups.FirstOrDefault(p => p.Type == PowerupType.Freeze) != null)
                                    {
                                        game.UseFreeze();
                                        toastMessage = "FREEZE activated! Dealer frozen.";
                                        toastTtlSeconds = 2.5;
                                    }
                                    else
                                    {
                                        toastMessage = "No Freeze powerup available";
                                        toastTtlSeconds = 2;
                                    }
                                }
                                else if (key == KeyCode.C)
                                {
                                    if (game.PlayerPowerups.FirstOrDefault(p => p.Type == PowerupType.Swap) != null)
                                    {
                                        isSelectingCardForSwap = true;
                                        toastMessage = $"SELECT CARD (1-{game.PlayerHand.Cards.Count}) to swap:";
                                        toastTtlSeconds = 5;
                                    }
                                    else
                                    {
                                        toastMessage = "No Swap powerup available";
                                        toastTtlSeconds = 2;
                                    }
                                }
                                else if (isSelectingCardForSwap && (key >= KeyCode.One && key <= KeyCode.Nine))
                                {
                                    int cardIndex = (int)(key - KeyCode.One);
                                    if (cardIndex < game.PlayerHand.Cards.Count)
                                    {
                                        game.UseSwap(cardIndex);
                                        isSelectingCardForSwap = false;
                                        toastMessage = $"Swapped card {cardIndex + 1}!";
                                        toastTtlSeconds = 2;
                                    }
                                    else
                                    {
                                        toastMessage = $"Invalid card {cardIndex + 1}. You only have {game.PlayerHand.Cards.Count} cards.";
                                        toastTtlSeconds = 1.5;
                                    }
                                }
                                else if (isSelectingCardForSwap && key == KeyCode.Escape)
                                {
                                    isSelectingCardForSwap = false;
                                    toastMessage = "Swap cancelled.";
                                    toastTtlSeconds = 1;
                                }
                            }
                            else if (game.Phase == BlackjackGame.GamePhase.InsuranceOffer)
                            {
                                if (key == KeyCode.I)
                                {
                                    TryGameAction(game.TakeInsurance, ref toastMessage, ref toastTtlSeconds);
                                }
                                else if (key == KeyCode.N)
                                {
                                    TryGameAction(game.DeclineInsurance, ref toastMessage, ref toastTtlSeconds);
                                }
                            }
                            else if (game.Phase == BlackjackGame.GamePhase.Result)
                            {
                                if (key == KeyCode.Return)
                                {
                                    campaign.UpdateAfterRound();
                                    if (campaign.Phase == CampaignGame.CampaignPhase.Playing)
                                    {
                                        game.NewHand();
                                    }
                                }
                                else if (key == KeyCode.R && gameState.Balance <= 0)
                                {
                                    campaign.RestartCampaign();
                                    inputBuffer = null;
                                }
                            }
                            else if (campaign.Phase == CampaignGame.CampaignPhase.CampaignLost)
                            {
                                if (key == KeyCode.Return)
                                {
                                    campaign.ShowLossStats();
                                    inputBuffer = null;
                                }
                                else if (key == KeyCode.R)
                                {
                                    campaign.RestartCampaign();
                                    inputBuffer = null;
                                }
                            }
                            else if (campaign.Phase == CampaignGame.CampaignPhase.CampaignLostStats)
                            {
                                if (key == KeyCode.R)
                                {
                                    campaign.RestartCampaign();
                                    inputBuffer = null;
                                }
                            }
                        }

                        break;
                    }

                    case (uint)EventType.Mousemotion:
                    {
                        mouseX = ev.Motion.X;
                        mouseY = ev.Motion.Y;
                        break;
                    }

                    case (uint)EventType.Mousebuttondown:
                    {
                        if (ev.Button.Button == (byte)MouseButton.Primary)
                        {
                            leftClick = true;
                            clickX = ev.Button.X;
                            clickY = ev.Button.Y;
                        }
                        break;
                    }

                    case (uint)EventType.Windowevent:
                    {
                        if (ev.Window.Event == (byte)WindowEventID.Close)
                        {
                            quit = true;
                        }
                        break;
                    }
                }
            }

            var elapsed = timer.Elapsed;
            timer.Restart();

            if (toastTtlSeconds > 0)
            {
                toastTtlSeconds -= elapsed.TotalSeconds;
                if (toastTtlSeconds <= 0)
                {
                    toastTtlSeconds = 0;
                    toastMessage = null;
                }
            }

            unsafe
            {
                var r = (Renderer*)renderer;

                int windowW = 1000;
                int windowH = 700;
                sdl.GetRendererOutputSize(r, &windowW, &windowH);

                const int ww = 1000;
                const int hh = 700;

                float sx = windowW / (float)ww;
                float sy = windowH / (float)hh;
                float scale = MathF.Min(sx, sy);
                int viewW = (int)MathF.Round(ww * scale);
                int viewH = (int)MathF.Round(hh * scale);
                int offX = (windowW - viewW) / 2;
                int offY = (windowH - viewH) / 2;

                int logicalMouseX = scale > 0 ? (int)MathF.Round((mouseX - offX) / scale) : mouseX;
                int logicalMouseY = scale > 0 ? (int)MathF.Round((mouseY - offY) / scale) : mouseY;
                int logicalClickX = scale > 0 ? (int)MathF.Round((clickX - offX) / scale) : clickX;
                int logicalClickY = scale > 0 ? (int)MathF.Round((clickY - offY) / scale) : clickY;

                if (campaign.Phase == CampaignGame.CampaignPhase.Playing && campaign.Game.Phase == BlackjackGame.GamePhase.GameOver)
                {
                    campaign.UpdateAfterRound();
                }

                bool openingStoryFlatBackground = campaign.Phase == CampaignGame.CampaignPhase.OpeningStory;

                nint bgTex;
                if (campaign.Phase == CampaignGame.CampaignPhase.OpeningStory)
                {
                    bgTex = 0;
                }
                else if (campaign.Phase is CampaignGame.CampaignPhase.CampaignWon or CampaignGame.CampaignPhase.CampaignLost)
                {
                    int levelIndex = Math.Clamp(campaign.CurrentLevel, 0, levelBackgroundTextures.Length - 1);
                    bgTex = levelBackgroundTextures[levelIndex] != 0 ? levelBackgroundTextures[levelIndex] : tableBackgroundTexture;
                }
                else
                {
                    int levelIndex = Math.Clamp(campaign.CurrentLevel, 0, levelBackgroundTextures.Length - 1);
                    bgTex = levelBackgroundTextures[levelIndex] != 0 ? levelBackgroundTextures[levelIndex] : tableBackgroundTexture;
                }

                if (bgTex != 0)
                {
                    var dst = new Rectangle<int>(0, 0, ww, hh);
                    sdl.RenderCopy(r, (Texture*)bgTex, (Rectangle<int>*)null, &dst);
                }
                else
                {
                    if (openingStoryFlatBackground)
                    {
                        sdl.SetRenderDrawColor(r, 24, 34, 42, 255);
                    }
                    else
                    {
                        sdl.SetRenderDrawColor(r, 34, 139, 34, 255);
                    }
                    sdl.RenderClear(r);
                }

                {
                    int btnW = 72;
                    int btnH = 28;
                    int btnX = ww - 12 - btnW;
                    int btnY = 12;

                    if (gameState.IsMuted)
                        sdl.SetRenderDrawColor(r, 160, 40, 40, 255);
                    else
                        sdl.SetRenderDrawColor(r, 40, 160, 40, 255);

                    var rect = new Rectangle<int>(btnX, btnY, btnW, btnH);
                    sdl.RenderFillRect(r, &rect);

                    BitmapFont5x7.DrawText(sdl, r, gameState.IsMuted ? "MUTED" : "MUTE", btnX + 8, btnY + 6, 2, 255, 255, 255);

                    if (leftClick && IsInside(logicalClickX, logicalClickY, btnX, btnY, btnW, btnH))
                    {
                        gameState.IsMuted = !gameState.IsMuted;
                        try { gameState.Save(); } catch { }

                        if (OperatingSystem.IsWindows())
                        {
                            if (gameState.IsMuted)
                            {
                                try { backgroundMusic?.Stop(); } catch { }
                            }
                            else
                            {
                                try
                                {
                                    backgroundMusic?.PlayLooping();
                                }
                                catch
                                {
                                    System.Console.WriteLine("Cannot resume music: no WAV background or unsupported format.");
                                }
                            }
                        }

                        leftClick = false;
                    }
                }

                if (debugModeActive)
                {
                    if (debugMenuState == "balance")
                    {
                        BitmapFont5x7.DrawText(sdl, r, "DEBUG MODE", 250, 100, 5, 255, 0, 255);
                        BitmapFont5x7.DrawText(sdl, r, "ENTER YOUR BALANCE", 200, 200, 3, 255, 255, 255);
                        BitmapFont5x7.DrawText(sdl, r, $"BALANCE: ${debugBalanceInput ?? "0"}", 200, 280, 4, 255, 215, 0);
                        BitmapFont5x7.DrawText(sdl, r, "PRESS ENTER TO CONFIRM", 200, 360, 2, 200, 200, 200);
                    }
                    else if (debugMenuState == "level")
                    {
                        BitmapFont5x7.DrawText(sdl, r, "SELECT STARTING LEVEL", 180, 200, 3, 255, 255, 255);
                        BitmapFont5x7.DrawText(sdl, r, "1 = Level 1 (Julian \"The Ghost\" Vane, $500)", 100, 300, 2, 200, 255, 200);
                        BitmapFont5x7.DrawText(sdl, r, "2 = Level 2 (Silas \"The Grinder\" Thorne, $1000)", 100, 340, 2, 200, 255, 200);
                        BitmapFont5x7.DrawText(sdl, r, "3 = Level 3 (The House, $2000)", 100, 380, 2, 200, 255, 200);
                        BitmapFont5x7.DrawText(sdl, r, "PRESS 1, 2, OR 3", 250, 480, 3, 255, 215, 0);
                    }
                }
                else if (campaign.Phase == CampaignGame.CampaignPhase.OpeningStory)
                {
                    BitmapFont5x7.DrawText(sdl, r, "DOUBLE DOWN ON DESTINY", 20, 80, 4, 255, 255, 255);
                    BitmapFont5x7.DrawText(sdl, r, "CHAMPIONSHIP DUEL", 20, 140, 3, 255, 215, 0);

                    if (campaign.CampaignMessage != null)
                    {
                        var lines = campaign.CampaignMessage.Split('\n');
                        int y = 200;
                        foreach (var line in lines)
                        {
                            BitmapFont5x7.DrawText(sdl, r, line, 50, y, 2, 230, 230, 230);
                            y += 30;
                        }
                    }

                    DrawButton(sdl, r, 680, 580, 300, 70, "START (ENTER)", logicalMouseX, logicalMouseY, 3);

                    if (leftClick && IsInside(logicalClickX, logicalClickY, 680, 580, 300, 70))
                    {
                        campaign.StartLevel();
                        inputBuffer = null;
                        leftClick = false;
                    }

                }
                else if (campaign.Phase == CampaignGame.CampaignPhase.LevelIntro)
                {
                    BitmapFont5x7.DrawText(sdl, r, "LEVEL " + (campaign.CurrentLevel + 1), 20, 80, 4, 255, 215, 0);
                    BitmapFont5x7.DrawText(sdl, r, campaign.CurrentOpponent.Name.ToUpper(), 20, 140, 3, 255, 100, 100);

                    if (campaign.CampaignMessage != null)
                    {
                        var lines = campaign.CampaignMessage.Split('\n');
                        int y = 200;
                        foreach (var line in lines)
                        {
                            BitmapFont5x7.DrawText(sdl, r, line, 50, y, 2, 230, 230, 230);
                            y += 30;
                        }
                    }

                    DrawButton(sdl, r, 680, 580, 300, 70, "START (ENTER)", logicalMouseX, logicalMouseY, 3);

                    if (leftClick && IsInside(logicalClickX, logicalClickY, 680, 580, 300, 70))
                    {
                        campaign.StartLevel();
                        inputBuffer = null;
                        leftClick = false;
                    }
                }
                else if (campaign.Phase == CampaignGame.CampaignPhase.LevelStory)
                {
                    BitmapFont5x7.DrawText(sdl, r, "VICTORY!", 20, 80, 4, 100, 255, 100);
                    BitmapFont5x7.DrawText(sdl, r, campaign.CurrentOpponent.Name + " DEFEATED", 20, 140, 3, 100, 200, 100);

                    if (campaign.CampaignMessage != null)
                    {
                        var lines = campaign.CampaignMessage.Split('\n');
                        int y = 200;
                        foreach (var line in lines)
                        {
                            BitmapFont5x7.DrawText(sdl, r, line, 50, y, 2, 230, 230, 230);
                            y += 30;
                        }
                    }

                    DrawButton(sdl, r, 680, 580, 300, 70, "CONTINUE (ENTER)", logicalMouseX, logicalMouseY, 3);

                    if (leftClick && IsInside(logicalClickX, logicalClickY, 680, 580, 300, 70))
                    {
                        campaign.AdvanceToNextLevel();
                        inputBuffer = null;
                        leftClick = false;
                    }
                }
                else if (campaign.Phase == CampaignGame.CampaignPhase.CampaignWon)
                {
                    BitmapFont5x7.DrawTextWithOutline(sdl, r, "CHAMPION!", 100, 20, 5, 255, 215, 0, outlineWidth: 2);

                    var campaignState = campaign.State;
                    TimeSpan? campaignDuration = null;
                    if (campaignState.CampaignStartTime.HasValue)
                    {
                        DateTime endTime = campaignState.CampaignEndTime ?? DateTime.Now;
                        campaignDuration = endTime - campaignState.CampaignStartTime.Value;
                    }

                    decimal profit = campaignState.Balance - GameState.StartingBalance;

                    int statsY = 100;
                    int statsLineHeight = 25;
                    int statsX = 50;

                    if (campaign.CampaignMessage != null)
                    {
                        var lines = campaign.CampaignMessage.Split('\n');
                        for (int i = 0; i < Math.Min(lines.Length, 3); i++)
                        {
                            BitmapFont5x7.DrawTextWithOutline(sdl, r, lines[i], statsX, statsY, 2, 230, 230, 230, outlineWidth: 1);
                            statsY += 20;
                        }
                    }

                    statsY += 10;

                    BitmapFont5x7.DrawTextWithOutline(sdl, r, "= FINAL STATISTICS =", statsX, statsY, 2, 255, 255, 100, outlineWidth: 1);
                    statsY += 30;

                    if (campaignDuration.HasValue)
                    {
                        string durationStr = $"TIME: {(int)campaignDuration.Value.TotalMinutes}m {campaignDuration.Value.Seconds}s";
                        BitmapFont5x7.DrawTextWithOutline(sdl, r, durationStr, statsX, statsY, 2, 100, 255, 100, outlineWidth: 1);
                        statsY += statsLineHeight;
                    }

                    string handsStr = $"HANDS: {campaignState.HandsPlayed} ({campaignState.HandsWon}W / {campaignState.HandsLost}L / {campaignState.HandsPush}P)";
                    BitmapFont5x7.DrawTextWithOutline(sdl, r, handsStr, statsX, statsY, 2, 100, 200, 255, outlineWidth: 1);
                    statsY += statsLineHeight;

                    string powerupsStr = $"POWERUPS USED: {campaignState.PowerupsUsed}";
                    BitmapFont5x7.DrawTextWithOutline(sdl, r, powerupsStr, statsX, statsY, 2, 200, 200, 100, outlineWidth: 1);
                    statsY += statsLineHeight;

                    decimal handWinRate = campaignState.GetHandWinRate();
                    string winRateStr = $"WIN RATE: {(handWinRate * 100m):F1}%";
                    BitmapFont5x7.DrawTextWithOutline(sdl, r, winRateStr, statsX, statsY, 2, 100, 200, 255, outlineWidth: 1);
                    statsY += statsLineHeight;

                    string moneyStr = $"BALANCE: ${campaignState.Balance:F0} (started: ${GameState.StartingBalance})";
                    BitmapFont5x7.DrawTextWithOutline(sdl, r, moneyStr, statsX, statsY, 2, 100, 255, 100, outlineWidth: 1);
                    statsY += statsLineHeight;

                    string profitStr = profit >= 0 ? 
                        $"PROFIT: +${profit:F0}" : 
                        $"LOSS: -${Math.Abs(profit):F0}";
                    byte pr = profit >= 0 ? (byte)100 : (byte)255;
                    byte pg = profit >= 0 ? (byte)255 : (byte)100;
                    byte pb = (byte)100;
                    BitmapFont5x7.DrawTextWithOutline(sdl, r, profitStr, statsX, statsY, 2, pr, pg, pb, outlineWidth: 1);
                    statsY += statsLineHeight;

                    string opponentsStr = $"OPPONENTS BEATEN: {campaignState.CampaignLevelsCompleted} / {Levels.Opponents.Length}";
                    BitmapFont5x7.DrawTextWithOutline(sdl, r, opponentsStr, statsX, statsY, 2, 255, 150, 100, outlineWidth: 1);

                    DrawButton(sdl, r, 680, 580, 300, 70, "RESTART (R)", logicalMouseX, logicalMouseY, 3);

                    if (leftClick && IsInside(logicalClickX, logicalClickY, 680, 580, 300, 70))
                    {
                        campaign.RestartCampaign();
                        inputBuffer = null;
                        leftClick = false;
                    }
                }
                else if (campaign.Phase == CampaignGame.CampaignPhase.CampaignLost)
                {
                    BitmapFont5x7.DrawTextWithOutline(sdl, r, "GAME OVER", 100, 20, 5, 255, 80, 80, outlineWidth: 2);

                    var game = campaign.Game;

                    const int cardsX = 20;
                    const int dealerLabelY = 100;
                    const int dealerY = dealerLabelY + 50;
                    const int playerLabelY = 350;
                    const int playerY = playerLabelY + 50;

                    BitmapFont5x7.DrawText(sdl, r, campaign.CurrentOpponent.Name.ToUpper(), cardsX, dealerLabelY, 3, 255, 255, 255);
                    DrawHandCards(sdl, r, cardTextures, game.DealerHand, cardsX, dealerY, hideFirstCard: false);
                    BitmapFont5x7.DrawText(sdl, r, $"VALUE: {game.DealerHand.GetValue()}", cardsX, dealerY + 140, 2, 230, 230, 230);

                    BitmapFont5x7.DrawText(sdl, r, "YOU", cardsX, playerLabelY, 3, 255, 255, 255);
                    DrawHandCards(sdl, r, cardTextures, game.PlayerHand, cardsX, playerY, hideFirstCard: false);
                    BitmapFont5x7.DrawText(sdl, r, $"VALUE: {game.PlayerHand.GetValue()}", cardsX, playerY + 140, 2, 230, 230, 230);

                    BitmapFont5x7.DrawText(sdl, r, "PRESS ENTER FOR STATS", 520, 260, 2, 255, 215, 0);
                    BitmapFont5x7.DrawText(sdl, r, "PRESS R TO RESTART", 520, 295, 2, 200, 255, 200);

                    DrawButton(sdl, r, 680, 580, 300, 70, "ENTER FOR STATS", logicalMouseX, logicalMouseY, 3);

                    if (leftClick && IsInside(logicalClickX, logicalClickY, 680, 580, 300, 70))
                    {
                        campaign.ShowLossStats();
                        leftClick = false;
                    }
                }
                else if (campaign.Phase == CampaignGame.CampaignPhase.CampaignLostStats)
                {
                    BitmapFont5x7.DrawTextWithOutline(sdl, r, "GAME OVER", 100, 20, 5, 255, 80, 80, outlineWidth: 2);

                    var campaignState = campaign.State;
                    TimeSpan? campaignDuration = null;
                    if (campaignState.CampaignStartTime.HasValue)
                    {
                        DateTime endTime = campaignState.CampaignEndTime ?? DateTime.Now;
                        campaignDuration = endTime - campaignState.CampaignStartTime.Value;
                    }

                    decimal profit = campaignState.Balance - GameState.StartingBalance;

                    int statsY = 100;
                    int statsLineHeight = 25;
                    int statsX = 50;

                    if (campaign.CampaignMessage != null)
                    {
                        var lines = campaign.CampaignMessage.Split('\n');
                        for (int i = 0; i < Math.Min(lines.Length, 3); i++)
                        {
                            BitmapFont5x7.DrawTextWithOutline(sdl, r, lines[i], statsX, statsY, 2, 230, 230, 230, outlineWidth: 1);
                            statsY += 20;
                        }
                    }

                    statsY += 10;

                    BitmapFont5x7.DrawTextWithOutline(sdl, r, "= FINAL STATISTICS =", statsX, statsY, 2, 255, 255, 100, outlineWidth: 1);
                    statsY += 30;

                    if (campaignDuration.HasValue)
                    {
                        string durationStr = $"TIME: {(int)campaignDuration.Value.TotalMinutes}m {campaignDuration.Value.Seconds}s";
                        BitmapFont5x7.DrawTextWithOutline(sdl, r, durationStr, statsX, statsY, 2, 100, 255, 100, outlineWidth: 1);
                        statsY += statsLineHeight;
                    }

                    string handsStr = $"HANDS: {campaignState.HandsPlayed} ({campaignState.HandsWon}W / {campaignState.HandsLost}L / {campaignState.HandsPush}P)";
                    BitmapFont5x7.DrawTextWithOutline(sdl, r, handsStr, statsX, statsY, 2, 100, 200, 255, outlineWidth: 1);
                    statsY += statsLineHeight;

                    string powerupsStr = $"POWERUPS USED: {campaignState.PowerupsUsed}";
                    BitmapFont5x7.DrawTextWithOutline(sdl, r, powerupsStr, statsX, statsY, 2, 200, 200, 100, outlineWidth: 1);
                    statsY += statsLineHeight;

                    decimal handWinRate = campaignState.GetHandWinRate();
                    string winRateStr = $"WIN RATE: {(handWinRate * 100m):F1}%";
                    BitmapFont5x7.DrawTextWithOutline(sdl, r, winRateStr, statsX, statsY, 2, 100, 200, 255, outlineWidth: 1);
                    statsY += statsLineHeight;

                    string moneyStr = $"BALANCE: ${campaignState.Balance:F0} (started: ${GameState.StartingBalance})";
                    BitmapFont5x7.DrawTextWithOutline(sdl, r, moneyStr, statsX, statsY, 2, 100, 255, 100, outlineWidth: 1);
                    statsY += statsLineHeight;

                    string profitStr = profit >= 0 ?
                        $"PROFIT: +${profit:F0}" :
                        $"LOSS: -${Math.Abs(profit):F0}";
                    byte pr = profit >= 0 ? (byte)100 : (byte)255;
                    byte pg = profit >= 0 ? (byte)255 : (byte)100;
                    byte pb = (byte)100;
                    BitmapFont5x7.DrawTextWithOutline(sdl, r, profitStr, statsX, statsY, 2, pr, pg, pb, outlineWidth: 1);
                    statsY += statsLineHeight;

                    string opponentsStr = $"OPPONENTS BEATEN: {campaignState.CampaignLevelsCompleted} / {Levels.Opponents.Length}";
                    BitmapFont5x7.DrawTextWithOutline(sdl, r, opponentsStr, statsX, statsY, 2, 255, 150, 100, outlineWidth: 1);

                    DrawButton(sdl, r, 680, 580, 300, 70, "RESTART (R)", logicalMouseX, logicalMouseY, 3);

                    if (leftClick && IsInside(logicalClickX, logicalClickY, 680, 580, 300, 70))
                    {
                        campaign.RestartCampaign();
                        inputBuffer = null;
                        leftClick = false;
                    }
                }
                else if (campaign.Phase == CampaignGame.CampaignPhase.Playing)
                {
                    var game = campaign.Game;
                    var opponent = campaign.CurrentOpponent;

                    BitmapFont5x7.DrawText(sdl, r, $"LEVEL {campaign.CurrentLevel + 1}/3", 20, 10, 2, 200, 200, 255);
                    BitmapFont5x7.DrawText(sdl, r, $"vs {opponent.Name}", 200, 10, 2, 255, 215, 0);
                    BitmapFont5x7.DrawText(sdl, r, $"YOUR: ${game.State.Balance:F2}", 20, 35, 2, 100, 255, 100);
                    BitmapFont5x7.DrawText(sdl, r, $"OPP: ${game.State.OpponentBalance:F2}", 600, 35, 2, 255, 100, 100);

                    const int cardsX = 20;
                    const int dealerLabelY = 100;
                    const int dealerY = dealerLabelY + 50;
                    const int playerLabelY = 350;
                    const int playerY = playerLabelY + 50;

                    BitmapFont5x7.DrawText(sdl, r, opponent.Name.ToUpper(), cardsX, dealerLabelY, 3, 255, 255, 255);
                    bool hideDealerHoleCard = (game.Phase is BlackjackGame.GamePhase.PlayerTurn or BlackjackGame.GamePhase.InsuranceOffer) && !game.RevealDealerHoleCard;
                    DrawHandCards(sdl, r, cardTextures, game.DealerHand, cardsX, dealerY,
                        hideFirstCard: hideDealerHoleCard);
                    BitmapFont5x7.DrawText(sdl, r,
                        $"VALUE: {(hideDealerHoleCard ? "?" : game.DealerHand.GetValue().ToString())}",
                        cardsX, dealerY + 140, 2, 230, 230, 230);

                    BitmapFont5x7.DrawText(sdl, r, "YOU", cardsX, playerLabelY, 3, 255, 255, 255);
                    if (game.PlayerHandsCount <= 1)
                    {
                        DrawHandCards(sdl, r, cardTextures, game.PlayerHand, cardsX, playerY, hideFirstCard: false);
                        BitmapFont5x7.DrawText(sdl, r, $"VALUE: {game.PlayerHand.GetValue()}", cardsX, playerY + 140, 2, 230, 230, 230);
                    }
                    else
                    {
                        int gapBetweenHands = 30;
                        int cardsRegionW = 450;
                        int subW = Math.Max(100, (cardsRegionW - gapBetweenHands) / 2);
                        int h1X = cardsX;
                        int h2X = cardsX + subW + gapBetweenHands;
                        DrawHandCardsCenteredFixed(sdl, r, cardTextures, game.GetPlayerHand(0), h1X, subW, playerY, hideFirstCard: false);
                        DrawHandCardsCenteredFixed(sdl, r, cardTextures, game.GetPlayerHand(1), h2X, subW, playerY, hideFirstCard: false);
                        BitmapFont5x7.DrawText(sdl, r, $"HAND: {game.ActiveHandIndex + 1}/2", cardsX, playerY + 140, 2, 180, 255, 180);
                        BitmapFont5x7.DrawText(sdl, r, $"VALUE: {game.PlayerHand.GetValue()}", cardsX, playerY + 160, 2, 230, 230, 230);
                    }

                    if (isSelectingCardForSwap && game.Phase == BlackjackGame.GamePhase.PlayerTurn)
                    {
                        const int cardW = 90;
                        const int gap = 12;

                        if (game.PlayerHandsCount <= 1)
                        {
                            for (int i = 0; i < game.PlayerHand.Cards.Count; i++)
                            {
                                int cardX = cardsX + i * (cardW + gap);
                                BitmapFont5x7.DrawText(sdl, r, (i + 1).ToString(), cardX + 35, playerY + 55, 4, 255, 255, 0);
                            }
                        }
                        else
                        {
                            int gapBetweenHands = 30;
                            int cardsRegionW = 450;
                            int subW = Math.Max(100, (cardsRegionW - gapBetweenHands) / 2);
                            
                            Hand activeHand = game.PlayerHand;
                            int handStartX = game.ActiveHandIndex == 0 ? cardsX : cardsX + subW + gapBetweenHands;
                            
                            int count = activeHand.Cards.Count;
                            int totalW = count <= 0 ? 0 : (count * cardW) + ((count - 1) * gap);
                            int startX = handStartX + Math.Max(0, (subW - totalW) / 2);

                            for (int i = 0; i < count; i++)
                            {
                                int cardX = startX + i * (cardW + gap);
                                BitmapFont5x7.DrawText(sdl, r, (i + 1).ToString(), cardX + 35, playerY + 55, 4, 255, 255, 0);
                            }
                        }
                    }

                    if (game.PlayerPowerups.Count > 0)
                    {
                        BitmapFont5x7.DrawText(sdl, r, "POWERUPS:", cardsX, playerY + 190, 2, 255, 215, 0);
                        int powerupY = playerY + 210;
                        for (int i = 0; i < game.PlayerPowerups.Count; i++)
                        {
                            var p = game.PlayerPowerups[i];
                            string key = p.Type switch
                            {
                                PowerupType.Peek => "V",
                                PowerupType.Swap => "C",
                                PowerupType.Freeze => "X",
                                _ => "?"
                            };
                            BitmapFont5x7.DrawText(sdl, r, $"[{key}] {p.GetName()}", cardsX, powerupY, 2, 100, 255, 100);
                            powerupY += 20;
                        }
                    }

                    int hudX = 500;
                    BitmapFont5x7.DrawText(sdl, r, $"YOUR BET: ${game.CurrentBet:F2}", hudX, 120, 3, 255, 215, 0);

                    if (game.Phase == BlackjackGame.GamePhase.Betting)
                    {
                        BitmapFont5x7.DrawText(sdl, r, "PLACE YOUR BET", hudX, 180, 4, 255, 215, 0);
                        BitmapFont5x7.DrawText(sdl, r, $"BET: ${inputBuffer ?? "0"}", hudX, 230, 4, 255, 255, 255);
                        BitmapFont5x7.DrawText(sdl, r, "NUMBERS, ENTER", hudX, 280, 2, 200, 200, 200);
                    }
                    else if (game.Phase == BlackjackGame.GamePhase.PlayerTurn)
                    {
                        string actions = "H=HIT S=STAND";
                        if (game.CanDoubleDown) actions += " D=DBL";
                        if (game.CanSplit) actions += " P=SPL";
                        if (game.PlayerPowerups.Count > 0)
                        {
                            if (game.PlayerPowerups.Any(p => p.Type == PowerupType.Peek)) actions += " V=PEEK";
                            if (game.PlayerPowerups.Any(p => p.Type == PowerupType.Swap)) actions += " C=SWAP";
                            if (game.PlayerPowerups.Any(p => p.Type == PowerupType.Freeze)) actions += " X=FREEZE";
                        }

                        var buttons = GetActionButtonLayout(game, hudX, ww);

                        BitmapFont5x7.DrawText(sdl, r, actions, hudX, buttons.Y - 28, 2, 0, 255, 0);

                        DrawButton(sdl, r, buttons.HitX, buttons.Y, buttons.W, buttons.H, "HIT", logicalMouseX, logicalMouseY, 3);
                        DrawButton(sdl, r, buttons.StandX, buttons.Y, buttons.W, buttons.H, "STAND", logicalMouseX, logicalMouseY, 3);
                        if (buttons.DoubleX >= 0) DrawButton(sdl, r, buttons.DoubleX, buttons.Y, buttons.W, buttons.H, "DBL", logicalMouseX, logicalMouseY, 3);
                        if (buttons.SplitX >= 0) DrawButton(sdl, r, buttons.SplitX, buttons.Y, buttons.W, buttons.H, "SPLIT", logicalMouseX, logicalMouseY, 3);
                    }
                    else if (game.Phase == BlackjackGame.GamePhase.InsuranceOffer)
                    {
                        BitmapFont5x7.DrawText(sdl, r, "I=INSURE  N=NO", hudX, 300, 2, 0, 255, 0);
                    }
                    else if (game.Phase == BlackjackGame.GamePhase.Result)
                    {
                        BitmapFont5x7.DrawText(sdl, r, "ENTER FOR NEXT", hudX, 300, 2, 100, 255, 100);
                    }
                    else if (game.Phase == BlackjackGame.GamePhase.GameOver)
                    {
                        BitmapFont5x7.DrawText(sdl, r, "GAME OVER", hudX, 260, 4, 255, 80, 80);
                        BitmapFont5x7.DrawText(sdl, r, "PRESS R TO RESTART", hudX, 320, 2, 255, 215, 0);
                    }

                    if (game.PeekedCard != null && game.Phase == BlackjackGame.GamePhase.PlayerTurn)
                    {
                        BitmapFont5x7.DrawText(sdl, r, "PEEKED CARD:", hudX, 350, 2, 255, 215, 0);
                        DrawCard(sdl, r, cardTextures, hudX, 375, 90, 130, game.PeekedCard, faceDown: false);
                    }

                    if (toastMessage != null)
                    {
                        DrawBanner(sdl, r, toastMessage, 20, hh - 40, ww - 40, 30, 255, 80, 80);
                    }
                    else if (game.Message != null)
                    {
                        DrawBanner(sdl, r, game.Message, 20, hh - 40, ww - 40, 30, 255, 255, 120);
                    }

                    if (leftClick && game.Phase == BlackjackGame.GamePhase.PlayerTurn)
                    {
                        leftClick = false;
                        var buttons = GetActionButtonLayout(game, hudX, ww);

                        if (IsInside(logicalClickX, logicalClickY, buttons.HitX, buttons.Y, buttons.W, buttons.H))
                            game.Hit();
                        else if (IsInside(logicalClickX, logicalClickY, buttons.StandX, buttons.Y, buttons.W, buttons.H))
                            game.Stand();
                        else if (buttons.DoubleX >= 0 && IsInside(logicalClickX, logicalClickY, buttons.DoubleX, buttons.Y, buttons.W, buttons.H))
                        {
                            TryGameAction(game.DoubleDown, ref toastMessage, ref toastTtlSeconds);
                        }
                        else if (buttons.SplitX >= 0 && IsInside(logicalClickX, logicalClickY, buttons.SplitX, buttons.Y, buttons.W, buttons.H))
                        {
                            TryGameAction(game.Split, ref toastMessage, ref toastTtlSeconds);
                        }
                    }
                }

                leftClick = false;

                sdl.RenderPresent(r);
            }

        }

        gameState.Save();

        cardTextures?.Dispose();
        DestroyTextureIfSet(sdl, tableBackgroundTexture);
        foreach (var levelBackgroundTexture in levelBackgroundTextures)
            DestroyTextureIfSet(sdl, levelBackgroundTexture);

        unsafe
        {
            sdl.DestroyRenderer((Renderer*)renderer);
            sdl.DestroyWindow((Window*)window);
        }

        backgroundMusic?.Dispose();

        sdl.Quit();
    }

    private static string? FindBackgroundPath(string root, params string[] baseNames)
    {
        string[] searchRoots =
        [
            Path.Combine(root, "backgrounds"),
            root,
            Path.Combine(root, "cards"),
        ];

        string[] extensions = [".png", ".jpg", ".jpeg"];

        foreach (var searchRoot in searchRoots)
        {
            if (!Directory.Exists(searchRoot))
                continue;

            foreach (var baseName in baseNames)
            {
                foreach (var extension in extensions)
                {
                    string candidate = Path.Combine(searchRoot, baseName + extension);
                    if (File.Exists(candidate))
                        return candidate;
                }
            }
        }

        return null;
    }

    private static bool IsInside(int x, int y, int rx, int ry, int rw, int rh)
        => x >= rx && x < (rx + rw) && y >= ry && y < (ry + rh);

    private static int GetDigit(KeyCode key)
        => key == KeyCode.Zero ? 0 : key >= KeyCode.One && key <= KeyCode.Nine ? (int)(key - KeyCode.One) + 1 : -1;

    private static bool TryEditNumberBuffer(KeyCode key, ref string? buffer)
    {
        int digit = GetDigit(key);
        if (digit >= 0)
        {
            buffer = (buffer ?? "") + digit;
            return true;
        }

        if (key == KeyCode.Backspace && !string.IsNullOrEmpty(buffer))
        {
            buffer = buffer[..^1];
            return true;
        }

        return false;
    }

    private static void TryGameAction(Action action, ref string? toastMessage, ref double toastTtlSeconds)
    {
        try
        {
            action();
            toastMessage = null;
        }
        catch (Exception ex) when (ex is InvalidBetException or InvalidActionException)
        {
            toastMessage = ex.Message;
            toastTtlSeconds = 2.5;
        }
    }

    private readonly record struct ActionButtonLayout(int Y, int W, int H, int HitX, int StandX, int DoubleX, int SplitX);

    private static ActionButtonLayout GetActionButtonLayout(BlackjackGame game, int hudX, int windowWidth)
    {
        const int gap = 10;
        const int h = 60;
        const int y = 600;

        int buttonCount = 2 + (game.CanDoubleDown ? 1 : 0) + (game.CanSplit ? 1 : 0);
        int w = Math.Max(90, (Math.Max(200, windowWidth - hudX - 20) - (gap * (buttonCount - 1))) / buttonCount);
        int hitX = hudX;
        int standX = hitX + w + gap;
        int nextX = standX + w + gap;
        int doubleX = game.CanDoubleDown ? nextX : -1;
        if (game.CanDoubleDown)
            nextX += w + gap;

        int splitX = game.CanSplit ? nextX : -1;
        return new(y, w, h, hitX, standX, doubleX, splitX);
    }

    private static unsafe void DestroyTextureIfSet(Sdl sdl, nint texture)
    {
        if (texture != 0)
            sdl.DestroyTexture((Texture*)texture);
    }

    private static unsafe void FillRect(Sdl sdl, Renderer* r, int x, int y, int w, int h, byte rr, byte gg, byte bb, byte aa = 255)
    {
        sdl.SetRenderDrawColor(r, rr, gg, bb, aa);
        for (int yy = y; yy < y + h; yy++)
            sdl.RenderDrawLine(r, x, yy, x + w - 1, yy);
    }

    private static unsafe void StrokeRect(Sdl sdl, Renderer* r, int x, int y, int w, int h, byte rr, byte gg, byte bb, byte aa = 255)
    {
        sdl.SetRenderDrawColor(r, rr, gg, bb, aa);
        sdl.RenderDrawLine(r, x, y, x + w - 1, y);
        sdl.RenderDrawLine(r, x, y + h - 1, x + w - 1, y + h - 1);
        sdl.RenderDrawLine(r, x, y, x, y + h - 1);
        sdl.RenderDrawLine(r, x + w - 1, y, x + w - 1, y + h - 1);
    }

    private static unsafe void DrawButton(Sdl sdl, Renderer* r, int x, int y, int w, int h, string label, int mouseX, int mouseY, int textScale)
    {
        bool hover = IsInside(mouseX, mouseY, x, y, w, h);
        FillRect(sdl, r, x, y, w, h, hover ? (byte)60 : (byte)40, hover ? (byte)60 : (byte)40, hover ? (byte)60 : (byte)40, 220);
        StrokeRect(sdl, r, x, y, w, h, 220, 220, 220, 255);
        BitmapFont5x7.DrawText(sdl, r, label, x + 12, y + (h / 2) - 10, textScale, 255, 255, 255);
    }

    private static unsafe void DrawBanner(Sdl sdl, Renderer* r, string text, int x, int y, int w, int h, byte rr, byte gg, byte bb)
    {
        FillRect(sdl, r, x, y, w, h, 20, 20, 20, 220);
        StrokeRect(sdl, r, x, y, w, h, rr, gg, bb, 255);
        BitmapFont5x7.DrawText(sdl, r, text, x + 10, y + 8, 2, rr, gg, bb);
    }

    private static unsafe void DrawHandCards(Sdl sdl, Renderer* r, CardTextureCache? textures, Hand hand, int x, int y, bool hideFirstCard)
    {
        const int cardW = 90;
        const int cardH = 130;
        const int gap = 12;

        for (int i = 0; i < hand.Cards.Count; i++)
        {
            bool faceDown = hideFirstCard && i == 0;
            DrawCard(sdl, r, textures, x + i * (cardW + gap), y, cardW, cardH, hand.Cards[i], faceDown);
        }
    }

    private static unsafe void DrawHandCardsCenteredFixed(Sdl sdl, Renderer* r, CardTextureCache? textures, Hand hand, int regionX, int regionW, int y, bool hideFirstCard)
    {
        const int cardW = 90;
        const int cardH = 130;
        const int gap = 12;

        int count = hand.Cards.Count;
        int totalW = count <= 0 ? 0 : (count * cardW) + ((count - 1) * gap);
        int startX = regionX + Math.Max(0, (regionW - totalW) / 2);

        for (int i = 0; i < count; i++)
        {
            bool faceDown = hideFirstCard && i == 0;
            DrawCard(sdl, r, textures, startX + i * (cardW + gap), y, cardW, cardH, hand.Cards[i], faceDown);
        }
    }

    private static unsafe void DrawCard(Sdl sdl, Renderer* r, CardTextureCache? textures, int x, int y, int w, int h, Card card, bool faceDown)
    {
        if (textures != null)
        {
            var dst = new Rectangle<int>(x, y, w, h);

            if (faceDown)
            {
                var back = textures.GetBackTextureOrNull();
                if (back != null)
                {
                    sdl.RenderCopy(r, back, (Rectangle<int>*)null, &dst);
                    return;
                }
            }
            else
            {
                var front = textures.GetFrontTextureOrNull(card);
                if (front != null)
                {
                    sdl.RenderCopy(r, front, (Rectangle<int>*)null, &dst);
                    return;
                }
            }
        }

        if (faceDown)
        {
            FillRect(sdl, r, x, y, w, h, 30, 80, 160, 255);
            StrokeRect(sdl, r, x, y, w, h, 240, 240, 240, 255);
            BitmapFont5x7.DrawText(sdl, r, "?", x + (w / 2) - 6, y + (h / 2) - 10, 4, 255, 255, 255);
            return;
        }

        FillRect(sdl, r, x, y, w, h, 245, 245, 245, 255);
        StrokeRect(sdl, r, x, y, w, h, 10, 10, 10, 255);

        string rank = card.Rank switch { Rank.Ace => "A", Rank.Jack => "J", Rank.Queen => "Q", Rank.King => "K", _ => ((int)card.Rank).ToString() };
        string suit = card.Suit switch { Suit.Hearts => "H", Suit.Diamonds => "D", Suit.Clubs => "C", Suit.Spades => "S", _ => "?" };

        byte sr = (card.Suit is Suit.Hearts or Suit.Diamonds) ? (byte)200 : (byte)30;
        byte sg = (card.Suit is Suit.Hearts or Suit.Diamonds) ? (byte)30 : (byte)30;
        byte sb = (card.Suit is Suit.Hearts or Suit.Diamonds) ? (byte)30 : (byte)30;

        BitmapFont5x7.DrawText(sdl, r, rank, x + 10, y + 10, 3, sr, sg, sb);
        BitmapFont5x7.DrawText(sdl, r, suit, x + 10, y + 42, 3, sr, sg, sb);
        BitmapFont5x7.DrawText(sdl, r, $"{rank}{suit}", x + 26, y + 88, 3, sr, sg, sb);
    }
}
