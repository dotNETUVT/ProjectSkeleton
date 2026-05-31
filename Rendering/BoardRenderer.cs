using Silk.NET.Maths;
using Silk.NET.SDL;
using Snake.Game;

namespace Snake.Rendering;

public class BoardRenderer
{
    private readonly Sdl sdl;
    private readonly IntPtr window;
    private readonly IntPtr renderer;
    private readonly TextRenderer textRenderer;

    public BoardRenderer(Sdl sdl)
    {
        this.sdl = sdl;

        // create the window
        unsafe
        {
            this.window = (IntPtr)sdl.CreateWindow(
                    "Snake", Sdl.WindowposUndefined, Sdl.WindowposUndefined, 800, 900,
                    (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi
                );
        }

        if (this.window == IntPtr.Zero)
        {
            var ex = sdl.GetErrorAsException();
            if (ex != null)
            {
                throw ex;
            }

            throw new Exception("Failed to create window.");
        }
        unsafe
        {
            // only allow scaling up, not down
            // this is so the bottom text actually fits (and the game looks good)
            sdl.SetWindowMinimumSize((Window*)window, 800, 900);
        }

        // initialize the renderer
        unsafe
        {
            this.renderer = (IntPtr)sdl.CreateRenderer((Window*)window, -1, (uint)RendererFlags.Accelerated);
            sdl.RenderSetVSync((Renderer*)renderer, 1);
        }

        if (this.renderer == IntPtr.Zero)
        {
            var ex = sdl.GetErrorAsException();
            if (ex != null)
            {
                throw ex;
            }

            throw new Exception("Failed to create renderer.");
        }

        // initialize the text renderer
        this.textRenderer = new TextRenderer(sdl, renderer);
    }

    public void Render(GameState state, int highScore)
    {
        unsafe
        {
            var r = (Renderer*)this.renderer;
            var w = (Window*)this.window;

            // render the bg
            Color bc = MatrixColors.background;
            sdl.SetRenderDrawColor(r, bc.R, bc.G, bc.B, bc.A);
            sdl.RenderClear(r);

            // render the board
            int rows = state.Board.GetLength(0);
            int cols = state.Board.GetLength(1);

            // auto compute size
            int wWidth = 0;
            int wHeight = 0;
            sdl.GetWindowSize(w, &wWidth, &wHeight);
            wHeight -= 100; // leave 100 px for the score display
            int maxColSize = wWidth / cols;
            int maxRowSize = wHeight / rows;
            int slotSize = Math.Min(maxColSize, maxRowSize);
            int gapSize = (int)(slotSize * 0.2);
            int drawSize = slotSize - gapSize;

            // compute offsets
            int xOffset = (wWidth - (cols * slotSize)) / 2;
            int yOffset = (wHeight - (rows * slotSize)) / 2;

            // render the board
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    // pick a color
                    int cell = state.Board[row, col];
                    Color c = MatrixColors.background;
                    switch (cell)
                    {
                        case -1: // -1 denotes food
                            c = MatrixColors.food;
                            break;
                        case 0: // 0 is dead snake / empty cell
                            c = MatrixColors.cell;
                            break;
                        default: // > 0 means its snake
                            c = MatrixColors.snake;
                            break;
                    }

                    int left = col * slotSize + xOffset + gapSize / 2;
                    int top = row * slotSize + yOffset + gapSize / 2;
                    int right = left + drawSize;
                    int bottom = top + drawSize;

                    Rectangle<int> rect = Rectangle.FromLTRB(left, top, right, bottom);

                    sdl.SetRenderDrawColor(r, c.R, c.G, c.B, c.A);
                    sdl.RenderFillRect(r, ref rect);
                }
            }

            // render the score
            textRenderer.DrawLeftAligned("Score: " + state.Score, xOffset + gapSize / 2, wHeight + 18);
            textRenderer.DrawRightAligned("Best: " + highScore, wWidth - xOffset - gapSize / 2, wHeight + 18);

            sdl.RenderPresent(r);
        }
    }

    public void Quit()
    {
        textRenderer.Quit();
        unsafe
        {
            sdl.DestroyWindow((Window*)this.window);
        }
    }
}
