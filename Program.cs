using Silk.NET.Core;
using Silk.NET.Maths;
using Silk.NET.SDL;
using StbImageSharp;


namespace TheAdventure;

public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());

        UInt64 framesRenderedCounter = 0;

        ReadOnlySpan<byte> keyboardState;
        unsafe
        {
            keyboardState = new(sdl.GetKeyboardState(null), (int)KeyCode.Count);
        }

        var ev = new Event();

        var sdlInitResult = sdl.Init(Sdl.InitVideo | Sdl.InitAudio | Sdl.InitEvents | Sdl.InitTimer | Sdl.InitGamecontroller |
                                     Sdl.InitJoystick);
        if (sdlInitResult < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }
        IntPtr window;
        int window_width = 800;
        int window_height = 800;
        unsafe
        {
            window = (IntPtr)sdl.CreateWindow(
                "Birds Hunt", Sdl.WindowposUndefined, Sdl.WindowposUndefined, window_width, window_height,
                (uint)WindowFlags.AllowHighdpi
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
        // AI-generated
        StbImage.stbi_set_flip_vertically_on_load(0);
        var backgroundImage = ImageResult.FromStream(
            File.OpenRead("backgroundImage.png"), 
            ColorComponents.RedGreenBlueAlpha
        );
        IntPtr backgroundTexture = IntPtr.Zero; 
        
        var hunterImage = ImageResult.FromStream(
            File.OpenRead("hunterImage.png"), 
            ColorComponents.RedGreenBlueAlpha
        );
        IntPtr hunterTexture = IntPtr.Zero; 
        
        var birdImage = ImageResult.FromStream(
            File.OpenRead("birdImage.png"), 
            ColorComponents.RedGreenBlueAlpha
        );
        IntPtr birdTexture = IntPtr.Zero; 
        
        var bulletImage = ImageResult.FromStream(
            File.OpenRead("bulletImage.png"), 
            ColorComponents.RedGreenBlueAlpha
            );
        IntPtr bulletTexture = IntPtr.Zero; 
        
        var gameOverImage = ImageResult.FromStream(
            File.OpenRead("gameOverImage.png"), 
            ColorComponents.RedGreenBlueAlpha
        );
        IntPtr gameOverTexture = IntPtr.Zero; 
        
        var wonImage = ImageResult.FromStream(
            File.OpenRead("wonImage.png"), 
            ColorComponents.RedGreenBlueAlpha
        );
        IntPtr wonTexture = IntPtr.Zero; 

        unsafe
        {
            var r = (Renderer*)renderer; 

            fixed (byte* ptr = backgroundImage.Data)
            {
                Surface* surface = sdl.CreateRGBSurfaceWithFormatFrom(
                    ptr,
                    backgroundImage.Width,
                    backgroundImage.Height,
                    32,
                    backgroundImage.Width * 4,
                    (uint)PixelFormatEnum.Rgba32
                );

                if (surface == null)
                {
                    Console.WriteLine("[DEBUG] EROARE! Nu s-a putut crea Surface-ul: " + sdl.GetErrorS());
                }
                else
                {
                    Console.WriteLine("[DEBUG] Surface creat cu succes.");
            
                    backgroundTexture = (IntPtr)sdl.CreateTextureFromSurface(r, surface); 
            
                    if (backgroundTexture == IntPtr.Zero)
                    {
                        Console.WriteLine("[DEBUG] EROARE! Nu s-a putut crea Textura: " + sdl.GetErrorS());
                    }
                    else
                    {
                        Console.WriteLine("[DEBUG] Textura a fost incarcata PERFECT pe placa video!");
                    }

                    sdl.FreeSurface(surface);
                }
            }
            fixed (byte* ptr = hunterImage.Data)
            {
                Surface* surface2 = sdl.CreateRGBSurfaceWithFormatFrom(
                    ptr,
                    hunterImage.Width,
                    hunterImage.Height,
                    32,
                    hunterImage.Width * 4,
                    (uint)PixelFormatEnum.Rgba32
                );

                if (surface2 == null)
                {
                    Console.WriteLine("[DEBUG] EROARE! Nu s-a putut crea Surface-ul: " + sdl.GetErrorS());
                }
                else
                {
                    Console.WriteLine("[DEBUG] Surface creat cu succes.");
            
                    hunterTexture = (IntPtr)sdl.CreateTextureFromSurface(r, surface2); 
            
                    if (hunterTexture == IntPtr.Zero)
                    {
                        Console.WriteLine("[DEBUG] EROARE! Nu s-a putut crea Textura: " + sdl.GetErrorS());
                    }
                    else
                    {
                        Console.WriteLine("[DEBUG] Textura a fost incarcata PERFECT pe placa video!");
                    }

                    sdl.FreeSurface(surface2);
                }
            }
            fixed (byte* ptr = birdImage.Data)
            {
                Surface* surface3 = sdl.CreateRGBSurfaceWithFormatFrom(
                    ptr,
                    birdImage.Width,
                    birdImage.Height,
                    32,
                    birdImage.Width * 4,
                    (uint)PixelFormatEnum.Rgba32
                );

                if (surface3 == null)
                {
                    Console.WriteLine("[DEBUG] EROARE! Nu s-a putut crea Surface-ul: " + sdl.GetErrorS());
                }
                else
                {
                    Console.WriteLine("[DEBUG] Surface creat cu succes.");
            
                    birdTexture = (IntPtr)sdl.CreateTextureFromSurface(r, surface3); 
            
                    if (birdTexture == IntPtr.Zero)
                    {
                        Console.WriteLine("[DEBUG] EROARE! Nu s-a putut crea Textura: " + sdl.GetErrorS());
                    }
                    else
                    {
                        Console.WriteLine("[DEBUG] Textura a fost incarcata PERFECT pe placa video!");
                    }

                    sdl.FreeSurface(surface3);
                }
            }
            fixed (byte* ptr = bulletImage.Data)
            {
                Surface* surface4 = sdl.CreateRGBSurfaceWithFormatFrom(
                    ptr,
                    bulletImage.Width,
                    bulletImage.Height,
                    32,
                    bulletImage.Width * 4,
                    (uint)PixelFormatEnum.Rgba32
                );

                if (surface4 == null)
                {
                    Console.WriteLine("[DEBUG] EROARE! Nu s-a putut crea Surface-ul: " + sdl.GetErrorS());
                }
                else
                {
                    Console.WriteLine("[DEBUG] Surface creat cu succes.");
            
                    bulletTexture = (IntPtr)sdl.CreateTextureFromSurface(r, surface4); 
            
                    if (bulletTexture == IntPtr.Zero)
                    {
                        Console.WriteLine("[DEBUG] EROARE! Nu s-a putut crea Textura: " + sdl.GetErrorS());
                    }
                    else
                    {
                        Console.WriteLine("[DEBUG] Textura a fost incarcata PERFECT pe placa video!");
                    }

                    sdl.FreeSurface(surface4);
                }
            }
            fixed (byte* ptr = gameOverImage.Data)
            {
                Surface* surface5 = sdl.CreateRGBSurfaceWithFormatFrom(
                    ptr,
                    gameOverImage.Width,
                    gameOverImage.Height,
                    32,
                    gameOverImage.Width * 4,
                    (uint)PixelFormatEnum.Rgba32
                );

                if (surface5 == null)
                {
                    Console.WriteLine("[DEBUG] EROARE! Nu s-a putut crea Surface-ul: " + sdl.GetErrorS());
                }
                else
                {
                    Console.WriteLine("[DEBUG] Surface creat cu succes.");
            
                    gameOverTexture = (IntPtr)sdl.CreateTextureFromSurface(r, surface5); 
            
                    if (gameOverTexture == IntPtr.Zero)
                    {
                        Console.WriteLine("[DEBUG] EROARE! Nu s-a putut crea Textura: " + sdl.GetErrorS());
                    }
                    else
                    {
                        Console.WriteLine("[DEBUG] Textura a fost incarcata PERFECT pe placa video!");
                    }

                    sdl.FreeSurface(surface5);
                }
            }
            fixed (byte* ptr = wonImage.Data)
            {
                Surface* surface6 = sdl.CreateRGBSurfaceWithFormatFrom(
                    ptr,
                    wonImage.Width,
                    wonImage.Height,
                    32,
                    wonImage.Width * 4,
                    (uint)PixelFormatEnum.Rgba32
                );

                if (surface6 == null)
                {
                    Console.WriteLine("[DEBUG] EROARE! Nu s-a putut crea Surface-ul: " + sdl.GetErrorS());
                }
                else
                {
                    Console.WriteLine("[DEBUG] Surface creat cu succes.");
            
                    wonTexture = (IntPtr)sdl.CreateTextureFromSurface(r, surface6); 
            
                    if (wonTexture == IntPtr.Zero)
                    {
                        Console.WriteLine("[DEBUG] EROARE! Nu s-a putut crea Textura: " + sdl.GetErrorS());
                    }
                    else
                    {
                        Console.WriteLine("[DEBUG] Textura a fost incarcata PERFECT pe placa video!");
                    }

                    sdl.FreeSurface(surface6);
                }
            }
        }
        // end AI-generated
        
        
        bool quit = false;
        bool pastQuitKeyReleased = false;

        /*Projectiles functionality variables*/
        List<Projectil> projectilesLst = new List<Projectil>();
        int projectilesCounter = 7;
        int projectilesFiredCounter = 0;
        int projectilesThatHitBirds = 0;
        Vector2D<int> translateProjectil = new Vector2D<int>(0, -5);
        int enterPressedCounter = 0;
        bool pastEnterReleased = false;
        
        /*Hunter functionality variables*/
        Silk.NET.Maths.Rectangle<int> hunter = new Rectangle<int>(0,1265,200,200);
        Vector2D<int> translateRectPositive = new Vector2D<int>(5,0);
        Vector2D<int> translateRectNegative = new Vector2D<int>(-5,0);
        bool reverse = false;
        bool hasWon = false;
        bool gameOver = false;
        
        Random rnd = new Random();
        List<Bird> birdsLstRectangles = new List<Bird>();
        int birdsCounter = 7;
        
        int min = 50;
        int max = 200;
        
        /*Create random positions for the birds (without collisions)*/
        for (int i = 1; i <= birdsCounter; i++)
        {
            Bird newBird = new Bird();
            int Xposition = rnd.Next(min,i*max);
            min = i * max + 40;
            int Yposition = rnd.Next(200,1000);
            newBird.setShape(new Rectangle<int>(Xposition,Yposition,100,100));
            birdsLstRectangles.Add(newBird);
        }
        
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
                    case (uint)EventType.Windowevent:
                    {
                        switch (ev.Window.Event)
                        {
                            case (byte)WindowEventID.Shown:
                            case (byte)WindowEventID.Exposed:
                            {
                                break;
                            }
                            case (byte)WindowEventID.Hidden:
                            {
                                break;
                            }
                            case (byte)WindowEventID.Moved:
                            {
                                break;
                            }
                            case (byte)WindowEventID.SizeChanged:
                            {
                                break;
                            }
                            case (byte)WindowEventID.Minimized:
                            case (byte)WindowEventID.Maximized:
                            case (byte)WindowEventID.Restored:
                                break;
                            case (byte)WindowEventID.Enter:
                            {
                                break;
                            }
                            case (byte)WindowEventID.Leave:
                            {
                                break;
                            }
                            case (byte)WindowEventID.FocusGained:
                            {
                                break;
                            }
                            case (byte)WindowEventID.FocusLost:
                            {
                                break;
                            }
                            case (byte)WindowEventID.Close:
                            {
                                break;
                            }
                            case (byte)WindowEventID.TakeFocus:
                            {
                                unsafe
                                {
                                    sdl.SetWindowInputFocus(sdl.GetWindowFromID(ev.Window.WindowID));
                                }

                                break;
                            }
                        }

                        break;
                    }

                    case (uint)EventType.Keyup:
                    {
                        break;
                    }

                    case (uint)EventType.Keydown:
                    {
                        Console.WriteLine($"Key down: {(KeyCode)ev.Key.Keysym.Scancode}");
                        break;
                    }
                }
            }
            
            unsafe
            {
                var r = (Renderer *)renderer;

                sdl.SetRenderDrawColor(r, 255, 255, 255, 255);
                sdl.RenderClear(r);
                
                sdl.SetRenderDrawColor(r, 0, 0, 0, 0);
                
                if (backgroundTexture != IntPtr.Zero)
                {
                    var t = (Texture*)backgroundTexture;
                    sdl.SetTextureBlendMode(t, BlendMode.None);
                    sdl.RenderCopy(r, t, null, null);
                }
                
                if (hunterTexture != IntPtr.Zero)
                {
                    var t2 = (Texture*)hunterTexture;
                    sdl.SetTextureBlendMode(t2, BlendMode.Blend);
                    if (reverse)
                    {
                        sdl.RenderCopyEx(
                            r,                      // Your renderer
                            t2,               // The texture you want to draw
                            null,                   // Source rectangle (null = entire image)
                            &hunter,            // Destination rectangle on the screen
                            0.0,                    // Rotation angle in degrees (0 = no rotation)
                            null,                   // Center of rotation (null = center of the image)
                            RendererFlip.Horizontal // THIS FLIPS THE IMAGE HORIZONTALLY!
                        );
                    }
                    else
                    {
                        sdl.RenderCopyEx(
                            r,
                            t2,
                            null,
                            &hunter,
                            0.0,
                            null,
                            RendererFlip.None
                        );
                    }
                }
                //birds
                for (int i = 0; i < birdsLstRectangles.Count; i++)
                {
                    Silk.NET.Maths.Rectangle<int> birdRect =  birdsLstRectangles[i].getShape();
                    if (birdTexture != IntPtr.Zero)
                    {
                        var t3 = (Texture*)birdTexture;
                        sdl.SetTextureBlendMode(t3, BlendMode.Blend);
                        sdl.RenderCopy(r, t3, null, &birdRect);
                    }
                }
                
                /*When Enter is pressed, it will create a new projectil from the current position of the rectangle*/
                
                /*Remark: To detect the pressing of Enter, because we are dealing with frames,
                 it will enter the condition only when Enter is pressed in the current frame, 
                 and it is not pressed in the previous frame*/
                if (keyboardState[(byte)KeyCode.Return] > 0 && pastEnterReleased && projectilesFiredCounter < projectilesCounter && gameOver == false)
                {
                    enterPressedCounter++;

                    Projectil newProjectil = new Projectil();
                    newProjectil.setShape(new Silk.NET.Maths.Rectangle<int>(hunter.Origin.X + 100, hunter.Origin.Y, 80, 80));
                    projectilesLst.Add(newProjectil);
                    projectilesFiredCounter++;
                }

                /*As long as it has not reached the -25 point on Y axis, the rectangle will keep be translated to that position*/
                for (int i = 0; i < projectilesLst.Count; i++)
                { 
                    for (int j = 0; j < birdsLstRectangles.Count; j++)
                    { 
                        if (birdsLstRectangles[j].getShape().Contains(projectilesLst[i].getShape().Origin) ||
                          birdsLstRectangles[j].getShape().Contains(projectilesLst[i].getShape().Max))
                        {
                            Console.WriteLine("Bird was hit! " + i + " " + j);
                            projectilesLst[i].setHitBird(true);
                            birdsLstRectangles[j].setisDead(true);
                        }
                    }
                }

                for (int i = projectilesLst.Count - 1; i >= 0; i--)
                {
                    if (projectilesLst[i].getHitBird())
                    {
                        projectilesLst.RemoveAt(i);
                        continue;
                    }

                    if (projectilesLst[i].getShape().Origin.Y == -25)
                    {
                        gameOver = true;
                        projectilesLst.RemoveAt(i);
                    }
                }
                
                for (int j = birdsLstRectangles.Count - 1; j >= 0; j--)
                {
                    if (birdsLstRectangles[j].getisDead())
                    {
                        birdsLstRectangles.RemoveAt(j);
                    }
                }
                

                for (int i = 0; i < projectilesLst.Count; i++)
                {
                    if (projectilesLst[i].getShape().Origin.Y != -25)
                    {
                        // -25 and not 0, in order to not see the square on the screen
                        Silk.NET.Maths.Rectangle<int> bullet;
                        projectilesLst[i].setShape(projectilesLst[i].getShape().GetTranslated(translateProjectil));
                        bullet = projectilesLst[i].getShape();
                        if (bulletTexture != IntPtr.Zero)
                        {
                            var t4 = (Texture*)bulletTexture;
                            sdl.SetTextureBlendMode(t4, BlendMode.Blend);
                            sdl.RenderCopy(r, t4, null, &bullet);
                        }
                    }
                }
                
                //Show the current number of birds and bullets left
                string title = $"The Adventure | Birds: {birdsLstRectangles.Count} | Bullets left: {birdsCounter - projectilesFiredCounter}";
                sdl.SetWindowTitle((Window*)window, title);

                
                Silk.NET.Maths.Rectangle<int> gameOverMessageRect =
                    new Silk.NET.Maths.Rectangle<int>(280, 200, 1000, 1000);
                Silk.NET.Maths.Rectangle<int> wonMessageRect =
                    new Silk.NET.Maths.Rectangle<int>(280, 200, 1000, 1000);
                
                if (gameOver && gameOverTexture != IntPtr.Zero)
                {
                    Console.WriteLine("Game Over!");
                    var t5 = (Texture*)gameOverTexture;
                    sdl.SetTextureBlendMode(t5, BlendMode.Blend);
                    sdl.RenderCopy(r, t5, null, &gameOverMessageRect);
                }
                
                
                if(birdsLstRectangles.Count == 0 && projectilesLst.Count == 0)
                {
                    hasWon = true;
                    Console.WriteLine("You won!");
                    var t6 = (Texture*)wonTexture;
                    sdl.SetTextureBlendMode(t6, BlendMode.Blend);
                    sdl.RenderCopy(r, t6, null, &wonMessageRect);
                }
                
                /*Remark: Window width and height are 800, but because of the High-DPI Display Effect,
                 the OS doubled the size, to 1600 physical pixels, to see it better*/
                if (hunter.Origin.X == 1400 && (hasWon == false || gameOver == false))
                {
                    reverse = true;
                }
                
                if (hunter.Origin.X == 0 && (hasWon == false || gameOver == false))
                {
                    reverse = false;
                }
                
                /*The rectangle moves in between the edges of the screen.*/
                
                if (hunter.Origin.X != 1400 && !reverse && hasWon == false && gameOver == false)
                {
                    hunter = hunter.GetTranslated(translateRectPositive);
                }

                if (hunter.Origin.X != 0 && reverse && hasWon == false && gameOver == false)
                {
                    hunter = hunter.GetTranslated(translateRectNegative);
                }
                
                sdl.RenderPresent(r);
            }

            if (keyboardState[(byte)KeyCode.Return] == 0)
            {
                pastEnterReleased = true;
            }
            else
            {
                pastEnterReleased = false;
            }

            
            if ((keyboardState[(byte)KeyCode.Q] > 0) && pastQuitKeyReleased)
            {
                Console.WriteLine("Game was stopped.");
                quit = true;
            }
            
            if (keyboardState[(byte)KeyCode.Q] == 0)
            {
                pastQuitKeyReleased = true;
            }
            else
            {
                pastQuitKeyReleased = false;
            }
            
            ++framesRenderedCounter;
            
        }

        unsafe
        {
            if (backgroundTexture != IntPtr.Zero) sdl.DestroyTexture((Texture*)backgroundTexture);
            if (hunterTexture != IntPtr.Zero) sdl.DestroyTexture((Texture*)hunterTexture);
            if (bulletTexture != IntPtr.Zero) sdl.DestroyTexture((Texture*)bulletTexture);
            if (gameOverTexture != IntPtr.Zero) sdl.DestroyTexture((Texture*)gameOverTexture);
            if (wonTexture != IntPtr.Zero) sdl.DestroyTexture((Texture*)wonTexture);
            
            sdl.DestroyWindow((Window*)window);
        }

        sdl.Quit();
    }
}
