using Silk.NET.Maths;
using Silk.NET.SDL;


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
        
        bool quit = false;
        bool pastQuitKeyReleased = false;

        /*Projectiles functionality variables*/
        List<Silk.NET.Maths.Rectangle<int>> projectilesLst = new List<Silk.NET.Maths.Rectangle<int>>();
        Vector2D<int> translateProjectil = new Vector2D<int>(0, -5);
        int enterPressedCounter = 0;
        bool pastEnterReleased = false;
        
        /*Rectangle functionality variables*/
        Silk.NET.Maths.Rectangle<int> rect = new Rectangle<int>(0,500,200,50);
        Vector2D<int> translateRectPositive = new Vector2D<int>(5,0);
        Vector2D<int> translateRectNegative = new Vector2D<int>(-5,0);
        bool reverse = false;
        
        Random rnd = new Random();
        List<Silk.NET.Maths.Rectangle<int>> birdsLstRectangles = new List<Silk.NET.Maths.Rectangle<int>>();
        List<Silk.NET.Maths.Rectangle<int>> birdsLstSquares = new List<Silk.NET.Maths.Rectangle<int>>();
        Silk.NET.Maths.Rectangle<int> newBirdRect;
        Silk.NET.Maths.Rectangle<int> newBirdSquare;
        int birdsCounter = 7;
        int min = 1;
        int max = 200;
        bool[] birdsHitArray= new bool[birdsCounter];
        int birdsHitCounter = 0;
        
        /*Create random positions for the birds (without collisions)*/
        for (int i = 1; i <= birdsCounter; i++)
        {
            int Xposition = rnd.Next(min,i*max);
            min = i * max + 20;
            int Yposition = rnd.Next(20,400);
            newBirdRect = new Rectangle<int>(Xposition,Yposition,60,7);
            newBirdSquare = new Rectangle<int>(Xposition + 26,Yposition + 5,7,7);
            birdsLstRectangles.Add(newBirdRect);
            birdsLstSquares.Add(newBirdSquare);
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
                
                //birds
                for (int i = 0; i < birdsLstRectangles.Count; i++)
                {
                    Silk.NET.Maths.Rectangle<int> birdRect =  birdsLstRectangles[i];
                    Silk.NET.Maths.Rectangle<int> birdSquare =  birdsLstSquares[i];
                    sdl.RenderFillRect(r,&birdRect);
                    sdl.RenderDrawRect(r,&birdRect);
                    sdl.RenderFillRect(r,&birdSquare);
                    sdl.RenderDrawRect(r,&birdSquare);
                }
                
                /*When Enter is pressed, it will create a new projectil from the current position of the rectangle*/
                
                /*Remark: To detect the pressing of Enter, because we are dealing with frames,
                 it will enter the condition only when Enter is pressed in the current frame, 
                 and it is not pressed in the previous frame*/
                if (keyboardState[(byte)KeyCode.Return] > 0 && pastEnterReleased && projectilesLst.Count < 7)
                {
                    enterPressedCounter++;
                    
                    Silk.NET.Maths.Rectangle<int> newProjectil =
                        new Silk.NET.Maths.Rectangle<int>(rect.Origin.X + 100, 500, 25, 25);
                    projectilesLst.Add(newProjectil);
                }

                /*As long as it has not reached the -25 point on Y axis, the rectangle will keep be translated to that position*/
                for (int i = 0; i < projectilesLst.Count; i++)
                {
                    Silk.NET.Maths.Rectangle<int> rect1;
                    if (projectilesLst[i].Origin.Y != -25) // -25 in order to not see the square
                    {
                        for (int j = 0; j < birdsLstRectangles.Count; j++)
                        {
                            if (birdsLstRectangles[j].Contains(projectilesLst[i].Origin) ||
                                birdsLstSquares[j].Contains(projectilesLst[i].Origin) || 
                                birdsLstRectangles[j].Contains(projectilesLst[i].Max) ||
                                birdsLstSquares[j].Contains(projectilesLst[i].Max))
                            {
                                Console.WriteLine("Projectil hit the bird");
                                //birdsLstRectangles.Remove(birdsLstRectangles[j]);
                                //birdsLstSquares.Remove(birdsLstSquares[j]);
                                //projectilesLst.Remove(projectilesLst[i]);
                                sdl.SetRenderDrawColor(r, 255, 255, 255, 255);
                                sdl.RenderFillRect(r,&rect1);
                                sdl.RenderDrawRect(r,&rect1);
                                birdsHitArray[j] =  true;
                            }
                        }
                        /*Fac pasarile albe pana se termina for-ul exterior si dupa le sterg pe cele care au fost atinse*/
                        for (int z = 0; z < birdsHitArray.Length; z++)
                        {
                            if (birdsHitArray[z])
                            {
                                sdl.SetRenderDrawColor(r, 255, 255, 255, 255);
                                sdl.RenderFillRect(r,&rect1);
                                sdl.RenderDrawRect(r,&rect1);
                            }
                            else
                            {
                                projectilesLst[i] = projectilesLst[i].GetTranslated(translateProjectil);
                                                    rect1 =  projectilesLst[i];
                    
                    sdl.RenderFillRect(r,&rect1);
                    sdl.RenderDrawRect(r,&rect1);
                            }
                        }
                    }
                }
                
                /*Remark: Window width and height are 800, but because of the High-DPI Display Effect,
                 the OS doubled the size, to 1600 physical pixels, to see it better*/
                if (rect.Origin.X == 1400)
                {
                    reverse = true;
                }
                
                if (rect.Origin.X == 0)
                {
                    reverse = false;
                }
                
                /*The rectangle moves in between the edges of the screen.*/
                if (rect.Origin.X != 1400 && !reverse)
                {
                    rect = rect.GetTranslated(translateRectPositive);
                }

                if (rect.Origin.X != 0 && reverse)
                {
                    rect = rect.GetTranslated(translateRectNegative);
                }
                
                sdl.RenderFillRect(r,&rect);
                sdl.RenderDrawRect(r,&rect);
                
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
            sdl.DestroyWindow((Window*)window);
        }

        sdl.Quit();
    }
}
