using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;

//Fundal: grid de 16*16 tiles fiecare 24px, marginile folosesc map_sides, pentru sus si jos sunt rotite (n-am avut sprite-uri pentru
//sus si jos :) ). Interiorul foloseste cateva sprite-uri (map filling) asezate aleator.
public sealed class Map
{
    public const int TileSize = 24;
    public const int Width = 16;
    public const int Height = 16;

    private readonly Textures _textures;
    private readonly Random _rng;
    
    private readonly Cell[,] _cells = new Cell[Width, Height];

    public Map(Textures textures, Random rng)
    {
        _textures = textures;
        _rng = rng;
        Generate();
    }

    public void Generate()
    {
        var fills  = _textures.MapFillings;
        var lefts  = _textures.MapSideLefts;
        var rights = _textures.MapSideRights;

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (y == 0)
                {
                    //randul de sus, roteste 90 de grade
                    _cells[x, y] = new Cell(lefts[_rng.Next(lefts.Length)], 90);
                }
                else if (y == Height - 1)
                {
                    //rand jos, roteste 270 de grade
                    _cells[x, y] = new Cell(lefts[_rng.Next(lefts.Length)], 270);
                }
                else if (x == 0)
                {
                    // rrand stanga
                    _cells[x, y] = new Cell(lefts[_rng.Next(lefts.Length)], 0);
                }
                else if (x == Width - 1)
                {
                    // rand dreapta
                    _cells[x, y] = new Cell(rights[_rng.Next(rights.Length)], 0);
                }
                else
                {
                    // interior.
                    _cells[x, y] = new Cell(fills[_rng.Next(fills.Length)], 0);
                }
            }
        }
    }

    public unsafe void Draw(Sdl sdl, Renderer* renderer)
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                var cell = _cells[x, y];
                var dst = new Rectangle<int>(x * TileSize, y * TileSize, TileSize, TileSize);

                if (cell.Angle == 0)
                {
                    sdl.RenderCopy(renderer, cell.Texture.Handle, (Rectangle<int>*)null, &dst);
                }
                else
                {
                    sdl.RenderCopyEx(
                        renderer,
                        cell.Texture.Handle,
                        (Rectangle<int>*)null,
                        &dst,
                        cell.Angle,
                        (Point*)null,
                        RendererFlip.None);
                }
            }
        }
    }

    private readonly struct Cell
    {
        public readonly Texture Texture;
        public readonly double Angle;
        public Cell(Texture texture, double angle) { Texture = texture; Angle = angle; }
    }
}
