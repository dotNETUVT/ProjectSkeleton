using System.Text.RegularExpressions;
using Silk.NET.SDL;

namespace TheAdventure;

public sealed unsafe class CardTextureCache : IDisposable
{
    private readonly Sdl _sdl;
    private readonly Renderer* _renderer;

    private readonly Dictionary<string, string> _frontPathByKey = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, nint> _frontTextureByKey = new(StringComparer.OrdinalIgnoreCase);

    private string? _backPath;
    private nint _backTexture;

    private bool _scanned;

    private static readonly Regex CardFrontRegex = new(
        @"card[_\-\s]*(?<suit>hearts|diamonds|clubs|spades)[_\-\s]*(?<rank>a|0?[2-9]|10|j|q|k)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled
    );

    public CardTextureCache(Sdl sdl, Renderer* renderer)
    {
        _sdl = sdl;
        _renderer = renderer;
    }

    public void Dispose()
    {
        foreach (var tex in _frontTextureByKey.Values)
        {
            if (tex != 0)
            {
                _sdl.DestroyTexture((Texture*)tex);
            }
        }

        _frontTextureByKey.Clear();

        if (_backTexture != 0)
        {
            _sdl.DestroyTexture((Texture*)_backTexture);
            _backTexture = 0;
        }
    }

    public Texture* GetFrontTextureOrNull(Card card)
    {
        EnsureScanned();

        string key = GetKey(card);

        if (_frontTextureByKey.TryGetValue(key, out nint cachedTex))
        {
            return cachedTex == 0 ? null : (Texture*)cachedTex;
        }

        if (!_frontPathByKey.TryGetValue(key, out string? path))
        {
            _frontTextureByKey[key] = 0;
            return null;
        }

        var tex = TextureLoader.LoadPngAsTextureOrNull(_sdl, _renderer, path);
        _frontTextureByKey[key] = (nint)tex;
        return tex;
    }

    public Texture* GetBackTextureOrNull()
    {
        EnsureScanned();

        if (_backTexture != 0)
        {
            return (Texture*)_backTexture;
        }

        if (_backPath == null)
        {
            return null;
        }

        var tex = TextureLoader.LoadPngAsTextureOrNull(_sdl, _renderer, _backPath);
        _backTexture = (nint)tex;
        return tex;
    }

    private void EnsureScanned()
    {
        if (_scanned)
            return;

        _scanned = true;

        string? assetsDir = FindAssetsDirectory();
        if (assetsDir == null)
            return;

        IEnumerable<string> pngFiles;
        try
        {
            pngFiles = Directory.EnumerateFiles(assetsDir, "*.png", SearchOption.AllDirectories);
        }
        catch
        {
            return;
        }

        foreach (string file in pngFiles)
        {
            var name = Path.GetFileNameWithoutExtension(file);
            if (string.IsNullOrWhiteSpace(name))
                continue;

            if (_backPath == null)
            {
                if (name.Equals("card_back", StringComparison.OrdinalIgnoreCase) ||
                    name.Contains("card_back", StringComparison.OrdinalIgnoreCase) ||
                    (name.Contains("back", StringComparison.OrdinalIgnoreCase) && name.Contains("card", StringComparison.OrdinalIgnoreCase)))
                {
                    _backPath = file;
                }
            }

            var m = CardFrontRegex.Match(name);
            if (!m.Success)
                continue;

            var suitStr = m.Groups["suit"].Value;
            var rankStr = m.Groups["rank"].Value;

            if (!TryParseSuit(suitStr, out Suit suit) || !TryParseRank(rankStr, out Rank rank))
                continue;

            var key = GetKey(new Card(rank, suit));
            _frontPathByKey.TryAdd(key, file);
        }
    }

    private static string GetKey(Card card)
    {
        char suit = card.Suit switch
        {
            Suit.Hearts => 'H',
            Suit.Diamonds => 'D',
            Suit.Clubs => 'C',
            Suit.Spades => 'S',
            _ => '?'
        };

        string rank = card.Rank switch
        {
            Rank.Ace => "A",
            Rank.Jack => "J",
            Rank.Queen => "Q",
            Rank.King => "K",
            Rank.Ten => "10",
            _ => ((int)card.Rank).ToString()
        };

        return $"{suit}-{rank}";
    }

    private static bool TryParseSuit(string s, out Suit suit)
    {
        if (s.Equals("hearts", StringComparison.OrdinalIgnoreCase)) { suit = Suit.Hearts; return true; }
        if (s.Equals("diamonds", StringComparison.OrdinalIgnoreCase)) { suit = Suit.Diamonds; return true; }
        if (s.Equals("clubs", StringComparison.OrdinalIgnoreCase)) { suit = Suit.Clubs; return true; }
        if (s.Equals("spades", StringComparison.OrdinalIgnoreCase)) { suit = Suit.Spades; return true; }

        suit = default;
        return false;
    }

    private static bool TryParseRank(string s, out Rank rank)
    {
        if (s.Equals("a", StringComparison.OrdinalIgnoreCase)) { rank = Rank.Ace; return true; }
        if (s.Equals("j", StringComparison.OrdinalIgnoreCase)) { rank = Rank.Jack; return true; }
        if (s.Equals("q", StringComparison.OrdinalIgnoreCase)) { rank = Rank.Queen; return true; }
        if (s.Equals("k", StringComparison.OrdinalIgnoreCase)) { rank = Rank.King; return true; }

        if (int.TryParse(s, out int v) && v is >= 2 and <= 10)
        {
            rank = (Rank)v;
            return true;
        }

        rank = default;
        return false;
    }

    private string? FindAssetsDirectory()
    {
        string baseDir = AppContext.BaseDirectory;
        string p1 = Path.Combine(baseDir, "assets");
        if (Directory.Exists(p1))
            return p1;

        string p2 = Path.Combine(Directory.GetCurrentDirectory(), "assets");
        if (Directory.Exists(p2))
            return p2;

        return null;
    }
}
