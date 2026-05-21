using System;
using Silk.NET.SDL;

namespace NutriQuest;


public static class Program
{
    public static void Main()
    {
        // Setup Graphics
        using GraphicsManager graphics = new GraphicsManager();
        if (!graphics.Initialize())
        {
            Console.WriteLine("Failed to initialize graphics.");
            return;
        }

        graphics.LoadAssets();

        GameWorld world = new GameWorld();
        
        var sdl = graphics.GetSdl();
        var ev = new Event();
        
        bool quit = false;
        bool qWasPressed = false;

        // Main
        while (!quit)
        {
            while (sdl.PollEvent(ref ev) != 0)
            {
                if (ev.Type == (uint)EventType.Quit)
                {
                    quit = true;
                }
                else if (ev.Type == (uint)EventType.Mousebuttondown)
                {
                    if (ev.Button.Button == (byte)MouseButton.Primary)
                    {
                        int mx = ev.Button.X;
                        int my = ev.Button.Y;

                        if (world.State == GameState.MainMenu)
                        {
                            // Play Button
                            if (mx > 300 && mx < 500 && my > 350 && my < 450)
                            {
                                world.StartGame();
                            }
                            // BGM Slider 
                            else if (mx >= 300 && mx <= 500 && my >= 500 && my <= 520)
                            {
                                float newVol = (mx - 300) / 200f; 
                                if (newVol < 0.05f) newVol = 0f; 
                                AudioManager.SetBgmVolume(newVol); 
                            }
                            // SFX Slider
                            else if (mx >= 300 && mx <= 500 && my >= 550 && my <= 570)
                            {
                                AudioManager.SfxVolume = (mx - 300) / 200f; 
                                if (AudioManager.SfxVolume < 0.05f) AudioManager.SfxVolume = 0f; 
                                AudioManager.PlaySfx("assets/projectile.wav"); 
                            }
                        }
                        else if (world.State == GameState.GameOver || world.State == GameState.GameWon)
                        {
                            // Play Again
                            if (mx > 200 && mx < 350 && my > 400 && my < 500)
                            {
                                world.StartGame();
                            }
                            // Main Menu
                            else if (mx > 450 && mx < 600 && my > 400 && my < 500)
                            {
                                world.GoToMainMenu();
                            }
                        }
                        else if (world.State == GameState.Playing)
                        {
                            world.HandleMouseClick(mx, my);
                        }
                    }
                }
            }

            unsafe
            {
                ReadOnlySpan<byte> keyboardState = new(sdl.GetKeyboardState(null), (int)KeyCode.Count);
                world.HandleInput(keyboardState);

                bool qIsPressed = keyboardState[(int)KeyCode.Q] > 0;
                if (qIsPressed && !qWasPressed)
                {
                    world.ToggleWeapon();
                }
                qWasPressed = qIsPressed;
            }

            world.Update();
            graphics.Render(world);
        }

    }
}