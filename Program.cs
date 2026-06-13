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
        /*custom window size*/
        int windowWidth = 800;
        int windowHeight = 800;
        unsafe
        {
            window = (IntPtr)sdl.CreateWindow(
                "Birds Hunt", Sdl.WindowposUndefined, Sdl.WindowposUndefined, windowWidth, windowHeight,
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
        // AI-generated for loading the images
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
                    Console.WriteLine("Cannot load background surface: " + sdl.GetErrorS());
                }
                else
                {
                    Console.WriteLine("Background surface was created successfully!");
            
                    backgroundTexture = (IntPtr)sdl.CreateTextureFromSurface(r, surface); 
            
                    if (backgroundTexture == IntPtr.Zero)
                    {
                        Console.WriteLine("Background texture creation failed: " + sdl.GetErrorS());
                    }
                    else
                    {
                        Console.WriteLine("Background texture was created successfully!");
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
                    Console.WriteLine("Cannot load hunter surface: " + sdl.GetErrorS());
                }
                else
                {
                    Console.WriteLine("Hunter surface was created successfully!");
            
                    hunterTexture = (IntPtr)sdl.CreateTextureFromSurface(r, surface2); 
            
                    if (hunterTexture == IntPtr.Zero)
                    {
                        Console.WriteLine("Hunter texture creation failed: " + sdl.GetErrorS());
                    }
                    else
                    {
                        Console.WriteLine("Hunter texture was created successfully!");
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
                    Console.WriteLine("Cannot load bird surface: " + sdl.GetErrorS());
                }
                else
                {
                    Console.WriteLine("Bird surface was created successfully!");
            
                    birdTexture = (IntPtr)sdl.CreateTextureFromSurface(r, surface3); 
            
                    if (birdTexture == IntPtr.Zero)
                    {
                        Console.WriteLine("Bird texture creation failed: " + sdl.GetErrorS());
                    }
                    else
                    {
                        Console.WriteLine("Bird texture was created successfully!");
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
                    Console.WriteLine("Cannot load bullet surface: " + sdl.GetErrorS());
                }
                else
                {
                    Console.WriteLine("Bullet surface was created successfully!");
            
                    bulletTexture = (IntPtr)sdl.CreateTextureFromSurface(r, surface4); 
            
                    if (bulletTexture == IntPtr.Zero)
                    {
                        Console.WriteLine("Bullet texture creation failed: " + sdl.GetErrorS());
                    }
                    else
                    {
                        Console.WriteLine("Bullet texture was created successfully!");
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
                    Console.WriteLine("Cannot load gameOver surface: " + sdl.GetErrorS());
                }
                else
                {
                    Console.WriteLine("gameOver surface was created successfully!");
            
                    gameOverTexture = (IntPtr)sdl.CreateTextureFromSurface(r, surface5); 
            
                    if (gameOverTexture == IntPtr.Zero)
                    {
                        Console.WriteLine("gameOver texture creation failed: " + sdl.GetErrorS());
                    }
                    else
                    {
                        Console.WriteLine("gameOver texture was created successfully!");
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
                    Console.WriteLine("Cannot load won surface: " + sdl.GetErrorS());
                }
                else
                {
                    Console.WriteLine("Won surface was created successfully!");
            
                    wonTexture = (IntPtr)sdl.CreateTextureFromSurface(r, surface6); 
            
                    if (wonTexture == IntPtr.Zero)
                    {
                        Console.WriteLine("Won texture creation failed: " + sdl.GetErrorS());
                    }
                    else
                    {
                        Console.WriteLine("Won texture was created successfully!");
                    }

                    sdl.FreeSurface(surface6);
                }
            }
        }
        // end AI-generated
        
        
        bool quit = false;
        bool pastQuitKeyReleased = false;
        bool hasWon = false;
        bool gameOver = false;

        /*Bullets functionality variables*/
        List<Bullet> bulletsList = new List<Bullet>();
        int bulletsCounter = 7;
        int bulletsFiredCounter = 0;
        Vector2D<int> translateBullet = new Vector2D<int>(0, -5);
        int enterPressedCounter = 0;
        bool pastEnterReleased = false;
        
        /*Hunter functionality variables*/
        Rectangle<int> hunter = new Rectangle<int>(0,1265,200,200);
        Vector2D<int> translateHunterPositive = new Vector2D<int>(5,0);
        Vector2D<int> translateHunterNegative = new Vector2D<int>(-5,0);
        bool reverse = false;
        
        /*Birds functionality variables*/
        Random rnd = new Random();
        List<Bird> birdsList = new List<Bird>();
        int birdsCounter = 7;
        
        int min = 50;
        int max = 200;
        
        /*Create random positions for the birds (without collisions)*/
        for (int i = 1; i <= birdsCounter; i++)
        {
            Bird newBird = new Bird();
            int xposition = rnd.Next(min,i*max);
            min = i * max + 40;
            int yposition = rnd.Next(200,1000);
            newBird.SetShape(new Rectangle<int>(xposition,yposition,100,100));
            birdsList.Add(newBird);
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
                
                //AI-generated for displaying the image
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
                    // flip the hunter image horizontally once it touches the corners of the screen
                    if (reverse)
                    {
                        sdl.RenderCopyEx(
                            r,             
                            t2,           
                            null,                  
                            &hunter,           
                            0.0,               
                            null,                
                            RendererFlip.Horizontal 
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
                
                
                //display the birds
                for (int i = 0; i < birdsList.Count; i++)
                {
                    Rectangle<int> birdRect =  birdsList[i].GetShape();
                    if (birdTexture != IntPtr.Zero)
                    {
                        var t3 = (Texture*)birdTexture;
                        sdl.SetTextureBlendMode(t3, BlendMode.Blend);
                        sdl.RenderCopy(r, t3, null, &birdRect);
                    }
                }
                //end AI-generated
                
                /* If Enter is pressed and the bullets limit is not reached
                 * and the game is not over, it will create a new bullet from 
                 * the current position of the hunter
                 * 
                 * Remark: To detect the pressing of Enter, because we are dealing with frames,
                 * it will enter the condition only when Enter is pressed in the current frame, 
                 * and it is not pressed in the previous frame
                 */
                if (keyboardState[(byte)KeyCode.Return] > 0 && pastEnterReleased && bulletsFiredCounter < bulletsCounter && gameOver == false)
                {
                    enterPressedCounter++;

                    Bullet newBullet = new Bullet();
                    newBullet.SetShape(new Rectangle<int>(hunter.Origin.X + 100, hunter.Origin.Y, 80, 80));
                    bulletsList.Add(newBullet);
                    bulletsFiredCounter++;
                }
                
                /* Check for every bullet if it overlapped with every bird
                 * If a bird and a bullet overlapped, then mark them as hit and dead
                 */
                for (int i = 0; i < bulletsList.Count; i++)
                { 
                    for (int j = 0; j < birdsList.Count; j++)
                    { 
                        if (birdsList[j].GetShape().Contains(bulletsList[i].GetShape().Origin) ||
                          birdsList[j].GetShape().Contains(bulletsList[i].GetShape().Max))
                        {
                            Console.WriteLine("Bird was hit! " + i + " " + j);
                            bulletsList[i].SetHitBird(true);
                            birdsList[j].SetisDead(true);
                        }
                    }
                }

                /*delete the projectiles that hit a bird or the projectiles that exited the screen*/
                for (int i = bulletsList.Count - 1; i >= 0; i--)
                {
                    if (bulletsList[i].GetHitBird())
                    {
                        bulletsList.RemoveAt(i);
                        continue;
                    }
                    /*If a bullet has exited the screen, it means that it didn't hit any bird.
                     And because the number of bullets is equal to the number of birds, 
                     there are not enough bullets to hit all the birds on the screen.
                     That's why gameOver is set to true, to mark that the game is over.
                     */
                    if (bulletsList[i].GetShape().Origin.Y == -25)
                    {
                        gameOver = true;
                        bulletsList.RemoveAt(i);
                    }
                }
                
                /*delete the dead birds*/
                for (int j = birdsList.Count - 1; j >= 0; j--)
                {
                    if (birdsList[j].GetisDead())
                    {
                        birdsList.RemoveAt(j);
                    }
                }
                

                /*Display the bullets
                 * 
                 * As long as the bullet has not reached the -25 point on Y axis,
                 * it will keep be translated to that position.
                 */
                for (int i = 0; i < bulletsList.Count; i++)
                {
                    if (bulletsList[i].GetShape().Origin.Y != -25) // -25 was chosen to not see the bullet on the screen
                    {
                        Rectangle<int> bullet;
                        bulletsList[i].SetShape(bulletsList[i].GetShape().GetTranslated(translateBullet));
                        bullet = bulletsList[i].GetShape();
                        //AI-generated
                        if (bulletTexture != IntPtr.Zero)
                        {
                            var t4 = (Texture*)bulletTexture;
                            sdl.SetTextureBlendMode(t4, BlendMode.Blend);
                            sdl.RenderCopy(r, t4, null, &bullet);
                        }
                        //end AI-generated
                    }
                }
                
                //AI-generated
                
                //show the current number of birds and bullets left
                string title = $"Birds Hunter | Birds left: {birdsList.Count} | Bullets left: {birdsCounter - bulletsFiredCounter}";
                sdl.SetWindowTitle((Window*)window, title);
                //end AI-generated

                
                Rectangle<int> gameOverMessageRect =
                    new Rectangle<int>(280, 200, 1000, 1000);
                Rectangle<int> wonMessageRect =
                    new Rectangle<int>(280, 200, 1000, 1000);
                
                /*display the Game Over image*/
                if (gameOver && gameOverTexture != IntPtr.Zero)
                {
                    Console.WriteLine("Game Over!");
                    //AI-generated
                    if (gameOverTexture != IntPtr.Zero)
                    {
                        var t5 = (Texture*)gameOverTexture;
                        sdl.SetTextureBlendMode(t5, BlendMode.Blend);
                        sdl.RenderCopy(r, t5, null, &gameOverMessageRect);
                    }
                    //end AI-generated
                }
                
                /*If there are 0 bullets and birds left, the Won image will be displayed on the screen*/
                if(birdsList.Count == 0 && bulletsList.Count == 0)
                {
                    hasWon = true;
                    Console.WriteLine("You won!");
                    //AI-generated
                    if (wonTexture != IntPtr.Zero)
                    {
                        var t6 = (Texture*)wonTexture;
                        sdl.SetTextureBlendMode(t6, BlendMode.Blend);
                        sdl.RenderCopy(r, t6, null, &wonMessageRect);
                    }
                    //end AI-generated
                }
                
                /* When the hunter image hits the edges of the screen, change the value of reverse,
                 * in order to be translated in the opposite direction on the X axis.
                 * 
                 * Remark: Window width and height are 800, but because of the High-DPI Display Effect,
                 * the OS doubled the size, to 1600 physical pixels, to see it better
                 */
                if (hunter.Origin.X == 1400 && (hasWon == false || gameOver == false))
                {
                    reverse = true;
                }
                
                if (hunter.Origin.X == 0 && (hasWon == false || gameOver == false))
                {
                    reverse = false;
                }
                
                /*The hunter moves in between the edges of the screen.*/
                
                if (hunter.Origin.X != 1400 && !reverse && hasWon == false && gameOver == false)
                {
                    hunter = hunter.GetTranslated(translateHunterPositive);
                }

                if (hunter.Origin.X != 0 && reverse && hasWon == false && gameOver == false)
                {
                    hunter = hunter.GetTranslated(translateHunterNegative);
                }
                
                sdl.RenderPresent(r);
            }

            /* set the pastEnterReleased if the Return key was pressed
             * this variable helps to detect that the Return key was pressed once
             */
            
            if (keyboardState[(byte)KeyCode.Return] == 0)
            {
                pastEnterReleased = true;
            }
            else
            {
                pastEnterReleased = false;
            }

            /* if q is pressed, the game will be stopped.
             * A message regarding q is not displayed on the screen, 
             * in order to have a clean view. (+ it is intuitive)
             * 
             */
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
        
        /*free the textures*/
        //AI-generated
        unsafe
        {
            if (backgroundTexture != IntPtr.Zero) sdl.DestroyTexture((Texture*)backgroundTexture);
            if (hunterTexture != IntPtr.Zero) sdl.DestroyTexture((Texture*)hunterTexture);
            if (birdTexture != IntPtr.Zero) sdl.DestroyTexture((Texture*)birdTexture);
            if (bulletTexture != IntPtr.Zero) sdl.DestroyTexture((Texture*)bulletTexture);
            if (gameOverTexture != IntPtr.Zero) sdl.DestroyTexture((Texture*)gameOverTexture);
            if(wonTexture != IntPtr.Zero) sdl.DestroyTexture((Texture*)wonTexture);
            
            sdl.DestroyWindow((Window*)window);
        }
        //end AI-generated

        sdl.Quit();
    }
}
