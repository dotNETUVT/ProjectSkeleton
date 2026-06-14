using Silk.NET.SDL;

namespace TheAdventure;

public class Background : IGameObject
{
    public int X { get; set; } = 0;
    public int Y { get; set; } = 0;
    private readonly (int x, int y, int size)[] _stars;
    private readonly Random _random = new Random(42);

    public Background()
    {
        _stars = new (int, int, int)[150];
        for (int i = 0; i < _stars.Length; i++)
        {
            _stars[i] = (
                _random.Next(0, 800),
                _random.Next(0, 800),
                _random.Next(1, 3)
            );
        }
    }

    public int BigStarsCount => _stars.Count(s => s.size > 1);

    // AI-generated
    public unsafe void Render(Sdl sdl, Renderer* renderer)
    {
        var bigStars = _stars.Where(s => s.size > 1);
        var smallStars = _stars.Where(s => s.size == 1);

        sdl.SetRenderDrawColor(renderer, 200, 200, 200, 255);
        foreach (var (x, y, size) in smallStars)
            sdl.RenderDrawPoint(renderer, x, y);

        sdl.SetRenderDrawColor(renderer, 255, 255, 255, 255);
        foreach (var (x, y, size) in bigStars)
            for (int i = 0; i < size; i++)
                sdl.RenderDrawPoint(renderer, x + i, y + i);
    }
    // end AI-generated

}