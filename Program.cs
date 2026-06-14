using Silk.NET.SDL;
using Silk.NET.Maths;
using StbImageSharp;

namespace TheAdventure;
//the app contains 2 screens, the main menu and the one with the actual game
public enum AppScreen { MainMenu, Playing }

public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());
        var ev = new Event();

        if (sdl.Init(Sdl.InitVideo | Sdl.InitEvents) < 0) throw new Exception("Failed to init SDL.");

        IntPtr window;
        unsafe
        {
            window = (IntPtr)sdl.CreateWindow("Blackjack", Sdl.WindowposUndefined, Sdl.WindowposUndefined, 800, 800, (uint)WindowFlags.Resizable);
        }

        IntPtr renderer;
        unsafe
        {
            renderer = (IntPtr)sdl.CreateRenderer((Window*)window, -1, (uint)RendererFlags.Accelerated);
            sdl.RenderSetVSync((Renderer*)renderer, 1);
        }

        // i inserted the texture for the cards(AI used for help)
        IntPtr cardTexture = IntPtr.Zero;
        unsafe
        {
            byte[] fileData = File.ReadAllBytes("Playing Cards-Sheet 8x.png"); 
            var image = ImageResult.FromMemory(fileData, ColorComponents.RedGreenBlueAlpha);
            
            cardTexture = (IntPtr)sdl.CreateTexture((Renderer*)renderer, (uint)PixelFormatEnum.Abgr8888, (int)TextureAccess.Static, image.Width, image.Height);
            sdl.SetTextureBlendMode((Texture*)cardTexture, BlendMode.Blend);

            fixed (byte* ptr = image.Data) 
            {
                sdl.UpdateTexture((Texture*)cardTexture, null, ptr, image.Width * 4);
            }
        }

        // i inserted the texture of back of the cards
        IntPtr cardBackTexture = IntPtr.Zero;
        unsafe
        {
            byte[] backData = File.ReadAllBytes("Playing Card Backs-Sheet 8x.png"); 
            var backImg = ImageResult.FromMemory(backData, ColorComponents.RedGreenBlueAlpha);
            
            cardBackTexture = (IntPtr)sdl.CreateTexture((Renderer*)renderer, (uint)PixelFormatEnum.Abgr8888, (int)TextureAccess.Static, backImg.Width, backImg.Height);
            sdl.SetTextureBlendMode((Texture*)cardBackTexture, BlendMode.Blend);

            fixed (byte* ptr = backImg.Data) 
            {
                sdl.UpdateTexture((Texture*)cardBackTexture, null, ptr, backImg.Width * 4);
            }
        }

        // i inserted the texture of the font
        IntPtr fontTexture = IntPtr.Zero;
        unsafe
        {
            byte[] fontData = File.ReadAllBytes("font_spritesheet.png"); 
            var fontImg = ImageResult.FromMemory(fontData, ColorComponents.RedGreenBlueAlpha);
            
            fontTexture = (IntPtr)sdl.CreateTexture((Renderer*)renderer, (uint)PixelFormatEnum.Abgr8888, (int)TextureAccess.Static, fontImg.Width, fontImg.Height);
            sdl.SetTextureBlendMode((Texture*)fontTexture, BlendMode.Blend);

            fixed (byte* ptr = fontImg.Data) 
            {
                sdl.UpdateTexture((Texture*)fontTexture, null, ptr, fontImg.Width * 4);
            }
        }

        var game = new BlackjackGame();
        var currentScreen = AppScreen.MainMenu;
        bool quit = false;
    
        while (!quit)
        {
            while (sdl.PollEvent(ref ev) != 0) 
            {
                if (ev.Type == (uint)EventType.Quit) quit = true;

                if (ev.Type == (uint)EventType.Keydown)
                {
                    var key = (KeyCode)ev.Key.Keysym.Scancode;
                    if (key == KeyCode.Escape) //escape is used for going back to the main menu
                    {
                        if (currentScreen == AppScreen.Playing)
                        {
                            currentScreen = AppScreen.MainMenu; 
                        }
                        else
                        {
                            quit = true; //if the player is already on the main menu and presses Esc, it quits the game
                        }
                    }

                    // increases or decreses the bet using up and down keys, only if the game didn't start yet
                    if (currentScreen == AppScreen.MainMenu || game.State == GameState.GameOver)
                    {
                        if (key == KeyCode.Up) game.IncreaseBet();
                        if (key == KeyCode.Down) game.DecreaseBet();
                    }
                    //on the main menu the space bar starts the game
                    if (currentScreen == AppScreen.MainMenu)
                    {
                        if (key == KeyCode.Space)
                        {
                            currentScreen = AppScreen.Playing;
                            game.StartNewHand();
                        }
                    }
                    else if (currentScreen == AppScreen.Playing)
                    {
                        _ = key switch
                        {
                            KeyCode.H => TryHit(game), // H is used for hitting
                            KeyCode.S => TryStand(game), // S is used for standing
                            KeyCode.Space => TryRestart(game), // space bar is used for restarting
                            _ => false // any other key does nothing
                        };
                    }
                }
            }

            unsafe
            {
                var r = (Renderer*)renderer; 

                if (currentScreen == AppScreen.MainMenu) //the design of the main menu(pink background, white text, yellow highscore)
                {
                    sdl.SetRenderDrawColor(r,Theme.Pink.R, Theme.Pink.G, Theme.Pink.B,255); 
                    sdl.RenderClear(r);

                    DrawText(sdl, r, (Texture*)fontTexture, "WELCOME TO BLACKJACK", 0, 150, Theme.White.R, Theme.White.G, Theme.White.B, center: true);
                    DrawText(sdl, r, (Texture*)fontTexture, $"High Score: {game.HighScore}", 0, 220, Theme.Yellow.R, Theme.Yellow.G, Theme.Yellow.B, center: true);
                    DrawText(sdl, r, (Texture*)fontTexture, $"Current Chips: {game.PlayerChips}", 0, 260, Theme.White.R, Theme.White.G, Theme.White.B, center: true);
                    DrawText(sdl, r, (Texture*)fontTexture, "ESC to Menu", 500, 50, Theme.White.R, Theme.White.G, Theme.White.B);

                    DrawText(sdl, r, (Texture*)fontTexture, "INSTRUCTIONS:", 150, 360, Theme.White.R, Theme.White.G, Theme.White.B);
                    DrawText(sdl, r, (Texture*)fontTexture, "- Press SPACE to start", 150, 410, Theme.White.R, Theme.White.G, Theme.White.B);
                    DrawText(sdl, r, (Texture*)fontTexture, "- Press UP/DOWN to change Bet", 150, 460, Theme.White.R, Theme.White.G, Theme.White.B);
                    DrawText(sdl, r, (Texture*)fontTexture, "- Press H to Hit, S to Stand", 150, 510, Theme.White.R, Theme.White.G, Theme.White.B);
                }
                else if (currentScreen == AppScreen.Playing) //the design of the game screen (black background, pink text)
                {
                    sdl.SetRenderDrawColor(r, Theme.Black.R, Theme.Black.G,Theme.Black.B,255); 
                    sdl.RenderClear(r);

                    DrawText(sdl, r, (Texture*)fontTexture, $"Chips: {game.PlayerChips}", 20, 20, Theme.Pink.R,Theme.Pink.G,Theme.Pink.B);
                    DrawText(sdl, r, (Texture*)fontTexture, $"Bet: {game.CurrentBet}", 20, 50, Theme.Pink.R,Theme.Pink.G,Theme.Pink.B); 
                    DrawText(sdl, r, (Texture*)fontTexture, $"High Score: {game.HighScore}", 500, 20, Theme.Pink.R,Theme.Pink.G,Theme.Pink.B);
                    
                    string dealerScoreText = game.State == GameState.PlayerTurn ? "?" : game.CalculateScore(game.DealerHand).ToString();
                    
                    
                    DrawText(sdl, r, (Texture*)fontTexture, game.Message, 0, 350, Theme.Pink.R,Theme.Pink.G,Theme.Pink.B, center: true); 
                    DrawText(sdl, r, (Texture*)fontTexture, $"Player Score: {game.CalculateScore(game.PlayerHand)}", 0, 460, Theme.Pink.R,Theme.Pink.G,Theme.Pink.B, center: true);

                    DrawHand(sdl, r, (Texture*)cardTexture, (Texture*)cardBackTexture, game.DealerHand, 300, 100, game.State == GameState.PlayerTurn);
                    DrawHand(sdl, r, (Texture*)cardTexture, (Texture*)cardBackTexture, game.PlayerHand, 300, 500, false);
                }

                sdl.RenderPresent(r);
            }
        }

        unsafe //destroys the textures, renderer and window when the game is closed
        {
            if (fontTexture != IntPtr.Zero) sdl.DestroyTexture((Texture*)fontTexture);
            if (cardTexture != IntPtr.Zero) sdl.DestroyTexture((Texture*)cardTexture);
            if (cardBackTexture != IntPtr.Zero) sdl.DestroyTexture((Texture*)cardBackTexture);
            
            sdl.DestroyRenderer((Renderer*)renderer);
            sdl.DestroyWindow((Window*)window);
        }
        sdl.Quit();
    }

    private static bool TryHit(BlackjackGame game) { game.Hit(); return true; } 
    private static bool TryStand(BlackjackGame game) { game.Stand(); return true; }
    private static bool TryRestart(BlackjackGame game)
    {
        if (game.State == GameState.GameOver) game.StartNewHand();
        return true;
    }

    // draws the text on the screen, using the font texture and the SDL renderer(AI generated)
    private static unsafe void DrawText(Sdl sdl, Renderer* renderer, Texture* fontTexture, string text, int startX, int startY, byte r, byte g, byte b, bool center = false)
    {
        if (string.IsNullOrEmpty(text)) return;

        sdl.SetTextureColorMod(fontTexture, r, g, b);

        int columns = 10;
        int spriteCharWidth = 61;  
        int spriteCharHeight = 65; 
        int displayCharWidth = 20;  
        int displayCharHeight = 22; 

        int totalWidth = text.Length * displayCharWidth;
        int currentX = center ? (800 / 2) - (totalWidth / 2) : startX;

        foreach (char c in text)
        {
            int index = (int)c - 32;
            if (index < 0 || index >= 100) continue;

            int col = index % columns;
            int row = index / columns;

            var srcRect = new Rectangle<int>(col * spriteCharWidth, row * spriteCharHeight, spriteCharWidth, spriteCharHeight);
            var dstRect = new Rectangle<int>(currentX, startY, displayCharWidth, displayCharHeight);

            sdl.RenderCopy(renderer, fontTexture, ref srcRect, ref dstRect);
            currentX += displayCharWidth; 
        }
    }
    // end AI generated code

    // draws the cards on the screen, using the card face texture, card back texture and the SDL renderer(AI generated)
    private static unsafe void DrawHand(Sdl sdl, Renderer* renderer, Texture* faceTexture, Texture* backTexture, List<Card> hand, int startX, int startY, bool hideFirstCard)
    {
        int cardDisplayWidth = 100;
        int cardDisplayHeight = 156;
        int spacing = 120;

        int spriteSourceWidth = 456; 
        int spriteSourceHeight = 712; 

        for (int i = 0; i < hand.Count; i++)
        {
            var dstRect = new Rectangle<int>(startX + (i * spacing), startY, cardDisplayWidth, cardDisplayHeight);

            // hide the first card of the dealer on player's turn
            if (i == 0 && hideFirstCard)
            {
                sdl.RenderCopy(renderer, backTexture, null, ref dstRect);
            }
            else
            {
                int columnX = (int)hand[i].Rank * spriteSourceWidth;
                int rowY = (int)hand[i].Suit * spriteSourceHeight;

                var srcRect = new Rectangle<int>(columnX, rowY, spriteSourceWidth, spriteSourceHeight);
                sdl.RenderCopy(renderer, faceTexture, ref srcRect, ref dstRect);
            }
        }
    }
    // end AI generated code
}

//a class for the colours used
public static class Theme
{
    public static readonly (byte R, byte G, byte B) Pink = (255,192,203);
    public static readonly (byte R, byte G, byte B) Black = (0, 0, 0);
    public static readonly (byte R, byte G, byte B) White = (255, 255, 255);
    public static readonly (byte R, byte G, byte B) Yellow = (255, 255, 0);
}