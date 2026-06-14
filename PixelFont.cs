using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;



public static unsafe class PixelFont
{
   
    private static readonly int[][,] PixelsForDigits = new int[][,]
    {
        new int[,] { {1,1,1}, {1,0,1}, {1,0,1}, {1,0,1}, {1,1,1} }, // 0
        new int[,] { {0,1,0}, {0,1,0}, {0,1,0}, {0,1,0}, {0,1,0} }, // 1
        new int[,] { {1,1,1}, {0,0,1}, {1,1,1}, {1,0,0}, {1,1,1} }, // 2
        new int[,] { {1,1,1}, {0,0,1}, {1,1,1}, {0,0,1}, {1,1,1} }, // 3
        new int[,] { {1,0,1}, {1,0,1}, {1,1,1}, {0,0,1}, {0,0,1} }, // 4
        new int[,] { {1,1,1}, {1,0,0}, {1,1,1}, {0,0,1}, {1,1,1} }, // 5
        new int[,] { {1,1,1}, {1,0,0}, {1,1,1}, {1,0,1}, {1,1,1} }, // 6
        new int[,] { {1,1,1}, {0,0,1}, {0,0,1}, {0,0,1}, {0,0,1} }, // 7
        new int[,] { {1,1,1}, {1,0,1}, {1,1,1}, {1,0,1}, {1,1,1} }, // 8
        new int[,] { {1,1,1}, {1,0,1}, {1,1,1}, {0,0,1}, {1,1,1} }  // 9
    };

    // AI-generated

    public static void DrawText(Sdl sdl, Renderer* renderer, string text, int startX, int startY, int pixelSize)
    {
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] >= '0' && text[i] <= '9')
            {
                int digit = text[i] - '0';
                int xPosition = startX + (i * (3 * pixelSize + pixelSize)); 

                DrawDigit(sdl, renderer, digit, xPosition, startY, pixelSize);
            }
        }
    }

    private static void DrawDigit(Sdl sdl, Renderer* renderer, int digit, int startX, int startY, int pixelSize)
    {
        var grid = PixelsForDigits[digit];

        for (int r = 0; r < 5; r++)
        {
            for (int c = 0; c < 3; c++)
            {
                if (grid[r, c] == 1)
                {
                    var pixelRect = new Rectangle<int>(
                        new Vector2D<int>(startX + (c * pixelSize), startY + (r * pixelSize)),
                        new Vector2D<int>(pixelSize, pixelSize)
                    );
                    sdl.RenderFillRect(renderer, ref pixelRect);
                }
            }
        }
    }

    // AI-generated
}

