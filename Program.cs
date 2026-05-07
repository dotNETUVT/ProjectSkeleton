using System.Diagnostics;
using System.Drawing;
using Silk.NET.Maths;
using Silk.NET.SDL;
using Rectangle = Silk.NET.Maths.Rectangle;


namespace TheAdventure;

public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());

        UInt64 framesRenderedCounter = 0;
        var timer = new Stopwatch();

        ReadOnlySpan<byte> keyboardState;
        unsafe
        {
            keyboardState = new(sdl.GetKeyboardState(null), (int)KeyCode.Count);
        }

        Span<byte> mouseButtonStates = stackalloc byte[(int)MouseButton.Count];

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
                "The Adventure", Sdl.WindowposUndefined, Sdl.WindowposUndefined, window_width, window_height,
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

        var startX = 100;
        var startY = 100;
        var endX = 200;
        var endY = 200;
        bool quit = false;
        
        int rectangleCounter = 0;
        bool reverse = false;

        List<Silk.NET.Maths.Rectangle<int>> lst = new List<Silk.NET.Maths.Rectangle<int>>();
        int enterPressedCounter = 0;
        int pastEnterPressedCounter = 0;
        
        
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

                    case (uint)EventType.Fingermotion:
                    {
                        break;
                    }

                    case (uint)EventType.Mousemotion:
                    {
                        if (keyboardState[(byte)KeyCode.LShift] > 0)
                        {
                            endX = ev.Motion.X;
                            endY = ev.Motion.Y;
                        }
                        else
                        {
                            startX = ev.Motion.X;
                            startY = ev.Motion.Y;
                        }

                        break;
                    }

                    case (uint)EventType.Fingerdown:
                    {
                        mouseButtonStates[(byte)MouseButton.Primary] = 1;
                        break;
                    }
                    case (uint)EventType.Mousebuttondown:
                    {
                        mouseButtonStates[ev.Button.Button] = 1;
                        break;
                    }

                    case (uint)EventType.Fingerup:
                    {
                        mouseButtonStates[(byte)MouseButton.Primary] = 0;
                        break;
                    }

                    case (uint)EventType.Mousebuttonup:
                    {
                        mouseButtonStates[ev.Button.Button] = 0;
                        break;
                    }

                    case (uint)EventType.Mousewheel:
                    {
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

            var elapsed = timer.Elapsed;
            timer.Restart();

            // game.render(renderer, RenderEvent{ elapsed, framesRenderedCounter++ });
            unsafe
            {
                var r = (Renderer *)renderer;

                sdl.SetRenderDrawColor(r, 255, 255, 255, 255);
                sdl.RenderClear(r);

                //sdl.SetRenderDrawColor(r, 255, 0, 0, 255);
                //sdl.RenderDrawLine(r, startX, startY, endX, endY);
                
                sdl.SetRenderDrawColor(r, 0, 0, 0, 0);
                
                //birds
                Silk.NET.Maths.Rectangle<int> birdRect1 = new Rectangle<int>(100,250,80,10);
                Silk.NET.Maths.Rectangle<int> birdSquare1 = new Rectangle<int>(135,260,10,10);
                sdl.RenderFillRect(r,&birdRect1);
                sdl.RenderDrawRect(r,&birdRect1);
                sdl.RenderFillRect(r,&birdSquare1);
                sdl.RenderDrawRect(r,&birdSquare1);
                
                Silk.NET.Maths.Rectangle<int> birdRect2 = new Rectangle<int>(375,300,80,10);
                Silk.NET.Maths.Rectangle<int> birdSquare2 = new Rectangle<int>(410,310,10,10);
                sdl.RenderFillRect(r,&birdRect2);
                sdl.RenderDrawRect(r,&birdRect2);
                sdl.RenderFillRect(r,&birdSquare2);
                sdl.RenderDrawRect(r,&birdSquare2);
                
                Silk.NET.Maths.Rectangle<int> birdRect3 = new Rectangle<int>(675,100,80,10);
                Silk.NET.Maths.Rectangle<int> birdSquare3 = new Rectangle<int>(710,110,10,10);
                sdl.RenderFillRect(r,&birdRect3);
                sdl.RenderDrawRect(r,&birdRect3);
                sdl.RenderFillRect(r,&birdSquare3);
                sdl.RenderDrawRect(r,&birdSquare3);
                
                Silk.NET.Maths.Rectangle<int> birdRect4 = new Rectangle<int>(775,180,80,10);
                Silk.NET.Maths.Rectangle<int> birdSquare4 = new Rectangle<int>(810,190,10,10);
                sdl.RenderFillRect(r,&birdRect4);
                sdl.RenderDrawRect(r,&birdRect4);
                sdl.RenderFillRect(r,&birdSquare4);
                sdl.RenderDrawRect(r,&birdSquare4);
                
                Silk.NET.Maths.Rectangle<int> birdRect5 = new Rectangle<int>(775,180,80,10);
                Silk.NET.Maths.Rectangle<int> birdSquare5 = new Rectangle<int>(810,190,10,10);
                sdl.RenderFillRect(r,&birdRect5);
                sdl.RenderDrawRect(r,&birdRect5);
                sdl.RenderFillRect(r,&birdSquare5);
                sdl.RenderDrawRect(r,&birdSquare5);
                
                Silk.NET.Maths.Rectangle<int> birdRect6 = new Rectangle<int>(1075,200,80,10);
                Silk.NET.Maths.Rectangle<int> birdSquare6 = new Rectangle<int>(1110,210,10,10);
                sdl.RenderFillRect(r,&birdRect6);
                sdl.RenderDrawRect(r,&birdRect6);
                sdl.RenderFillRect(r,&birdSquare6);
                sdl.RenderDrawRect(r,&birdSquare6);
                
                
                if ((keyboardState[(byte)KeyCode.Return] > 0 && pastEnterPressedCounter == 1) && lst.Count < 2)
                {
                    enterPressedCounter++;
                    if (lst.Count == 0 && enterPressedCounter == 1)
                    {
                        Silk.NET.Maths.Rectangle<int> newProjectil =
                            new Silk.NET.Maths.Rectangle<int>(2 * rectangleCounter, 500, 25, 25);
                        lst.Add(newProjectil);
                    }

                    if (lst.Count == 1 && enterPressedCounter == 2)
                    {
                        Silk.NET.Maths.Rectangle<int> newProjectil =
                            new Silk.NET.Maths.Rectangle<int>(2 * rectangleCounter, 500, 25, 25);
                        lst.Add(newProjectil);
                    }
                }
                
                
                //Console.WriteLine(lst.Count);
                if (enterPressedCounter == 1)
                {
                    Console.WriteLine(enterPressedCounter);
                    Vector2D<int> translateV = new Vector2D<int>(0, -1);

                    if (lst[0].Origin.Y != 0)
                    {
                        lst[0] = lst[0].GetTranslated(translateV);
                    }

                    Silk.NET.Maths.Rectangle<int> rect1 =  lst[0];
                    
                    sdl.RenderFillRect(r,&rect1);
                    sdl.RenderDrawRect(r,&rect1);
                    
                }
                if (enterPressedCounter == 2)
                {
                    Console.WriteLine(enterPressedCounter);
                    Vector2D<int> translateV = new Vector2D<int>(0, -1);

                    if (lst[0].Origin.Y != 0 || lst[1].Origin.Y != 0)
                    {
                        lst[0] = lst[0].GetTranslated(translateV);
                        lst[1] = lst[1].GetTranslated(translateV);
                    }

                    Silk.NET.Maths.Rectangle<int> rect1 =  lst[0];
                    Silk.NET.Maths.Rectangle<int> rect2 =  lst[1];
                    
                    sdl.RenderFillRect(r,&rect1);
                    sdl.RenderDrawRect(r,&rect1);
                    sdl.RenderFillRect(r,&rect2);
                    sdl.RenderDrawRect(r,&rect2);
                    
                }
                /*if (newX != oldX)
                {
                    sdl.RenderDrawRect(r,&smallSquare1);
                    oldX = newX;
                }
                else
                { // while ptr fiecare proiectil creat anterior 
                    if (smallSquareCounter == 250)
                    {
                        smallSquareCounter = 0;
                    }
                    if (smallSquareCounter < 250)
                    {
                        // sterge patratul vechi
                        sdl.SetRenderDrawColor(r, 255, 255, 255, 0);
                        sdl.RenderDrawRect(r,&smallSquare1); 
                        // deseneaza dreptunghiul pe pozitia urmatoare
                        sdl.SetRenderDrawColor(r, 0, 0, 0, 0);
                        Silk.NET.Maths.Rectangle<int> smallSquareNew1 = new Rectangle<int>(0 + 2 * projectiles[projectilesCounter,0],500-4*smallSquareCounter,25,25);
                        sdl.RenderFillRect(r,&smallSquareNew1);
                        sdl.RenderDrawRect(r,&smallSquareNew1);
                        smallSquareCounter++;
                    }
                }*/
                
                
                //Vector2D<float> translateV = new Vector2D<float>(0.0, 20.0);
                //projectil1 = projectil1.GetTranslated(translateV);
                
                //Vector2D<float> scaleV = new Vector2D<float>(2.0);
                //projectil1 = projectil1.GetScaled(scaleV,projectil1.Center);
                
                //Vector2D<float> scaleV1 = new Vector2D<float>(2,2);
                //projectil1 = projectil1.GetScaled(scaleV1,projectil1.Origin);
                
                //Vector2D<float> newSize = new Vector2D<float>(600, 600);
                //projectil1 = new Rectangle<float>(projectil1.Origin, newSize);
                
                
                //sdl.RenderFillRect(r,&projectil1);
                //sdl.RenderDrawRect(r,&projectil1);
                

                
                Silk.NET.Maths.Rectangle<int> rect = new Rectangle<int>(0,500,200,50);
                sdl.RenderDrawRect(r,&rect);
                if (rectangleCounter == 700)
                {
                    reverse = true;
                }

                if (rectangleCounter == 0)
                {
                    reverse = false;
                }
                if(!reverse && rectangleCounter < 700)
                {
                    // sterge dreptunghiul vechi
                    sdl.SetRenderDrawColor(r, 255, 255, 255, 0);
                    sdl.RenderDrawRect(r,&rect);
                    // deseneaza dreptunghiul pe pozitia urmatoare
                    sdl.SetRenderDrawColor(r, 0, 0, 0, 0);
                    Silk.NET.Maths.Rectangle<int> rect1 = new Rectangle<int>(0+2 *rectangleCounter,500,200,50);
                    sdl.RenderFillRect(r,&rect1);
                    sdl.RenderDrawRect(r,&rect1);
                    rectangleCounter++;
                }else if(reverse && rectangleCounter > 0){
                    // sterge dreptunghiul vechi
                    sdl.SetRenderDrawColor(r, 255, 255, 255, 0);
                    sdl.RenderDrawRect(r,&rect);
                    // deseneaza dreptunghiul pe pozitia urmatoare
                    sdl.SetRenderDrawColor(r, 0, 0, 0, 0);
                    Silk.NET.Maths.Rectangle<int> rect1 = new Rectangle<int>(0+2*rectangleCounter,500,200,50);
                    sdl.RenderFillRect(r,&rect1);
                    sdl.RenderDrawRect(r,&rect1);
                    rectangleCounter--;
                }
                
                sdl.RenderPresent(r);
            }

            if ((keyboardState[(byte)KeyCode.Return] == 0))
            {
                pastEnterPressedCounter = 1;
            }
            else
            {
                pastEnterPressedCounter = 0;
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
