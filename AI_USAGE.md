# AI Usage Declaration

I have used Gemini Model Pro for ideas, debugging, image generation, and display-related functionality.

## 1. Image Uploading and Display Using StbImage

Gemini provided the idea of uploading and displaying images with the StbImage library and generated the following code:

```csharp
//AI-generated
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
```

## Displaying Background, Hunter, and Birds

```csharp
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
```

## Displaying the Bullet

```csharp
//AI-generated
                if (bulletTexture != IntPtr.Zero)
                {
                 var t4 = (Texture*)bulletTexture;
                 sdl.SetTextureBlendMode(t4, BlendMode.Blend);
                 sdl.RenderCopy(r, t4, null, &bullet);
                }
                //end AI-generated
```

## Displaying the Game Over Image

```csharp
//AI-generated
                if (gameOverTexture != IntPtr.Zero)
                {
                var t5 = (Texture*)gameOverTexture;
                sdl.SetTextureBlendMode(t5, BlendMode.Blend);
                sdl.RenderCopy(r, t5, null, &gameOverMessageRect);
                }
                //end AI-generated
```

## Displaying the Victory Image

```csharp
//AI-generated
                if (wonTexture != IntPtr.Zero)
                {
                var t6 = (Texture*)wonTexture;
                sdl.SetTextureBlendMode(t6, BlendMode.Blend);
                sdl.RenderCopy(r, t6, null, &wonMessageRect);
                }
                //end AI-generated
```

## 5. Updating the Window Title

Gemini suggested displaying the number of birds and bullets remaining in the window title and updating it during each iteration of the game loop.

```csharp
//AI-generated
//show the current number of birds and bullets left
string title = $"The Adventure | Birds: {birdsList.Count} | Bullets left: {birdsCounter - projectilesFiredCounter}";
sdl.SetWindowTitle((Window*)window, title);
//end AI-generated
```

## 6. Releasing Textures When No Longer Needed

Gemini also advised cleaning up textures when they are no longer needed.

```csharp
//AI-generated
unsafe
{
    if (backgroundTexture != IntPtr.Zero) sdl.DestroyTexture((Texture*)backgroundTexture);
    if (hunterTexture != IntPtr.Zero) sdl.DestroyTexture((Texture*)hunterTexture);
    if (birdTexture != IntPtr.Zero) sdl.DestroyTexture((Texture*)birdTexture);
    if (bulletTexture != IntPtr.Zero) sdl.DestroyTexture((Texture*)bulletTexture);
    if (gameOverTexture != IntPtr.Zero) sdl.DestroyTexture((Texture*)gameOverTexture);
    if (wonTexture != IntPtr.Zero) sdl.DestroyTexture((Texture*)wonTexture);

    sdl.DestroyWindow((Window*)window);
}
//end AI-generated
```
