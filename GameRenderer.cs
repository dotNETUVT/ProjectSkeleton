using Silk.NET.SDL;

using StbImageSharp;

namespace TheAdventure;

public unsafe sealed class GameRenderer : IDisposable
{
    private readonly Sdl _sdl;
    private readonly Camera _camera;
    private Renderer* _renderer;
    private bool _disposed;

   
    private int _textureId;
    private readonly Dictionary<int, TextureInfo> _textures = new();
    public int ViewportWidth { get; }
    public int ViewportHeight { get; }

    public GameRenderer(Sdl sdl, GameWindow window)
    {
        _sdl = sdl;
        _renderer = (Renderer*)window.CreateRenderer();

        ViewportWidth = window.Width;
        ViewportHeight = window.Height;

        _camera = new Camera(ViewportWidth, ViewportHeight);

        _sdl.RenderSetVSync(_renderer, 1);
        _sdl.SetRenderDrawBlendMode(_renderer, BlendMode.Blend);
    }

    public void SetDrawColor(byte r, byte g, byte b, byte a)
    {
        ThrowIfDisposed();
        _sdl.SetRenderDrawColor(_renderer, r, g, b, a);
    }

    public void ClearScreen()
    {
        ThrowIfDisposed();
        _sdl.RenderClear(_renderer);
    }

    public void PresentFrame()
    {
        ThrowIfDisposed();
        _sdl.RenderPresent(_renderer);
    }

    public void SetWorldBounds(int x, int y, int width, int height)
    {
        _camera.SetWorldBounds(x, y, width, height);
    }

    public void CameraLookAt(int x, int y)
    {
        _camera.LookAt(x, y);
    }

    public (int X, int Y) ToScreenCoordinates(int worldX, int worldY)
    {
        return _camera.ToScreenCoordinates(worldX, worldY);
    }

    public (int X, int Y) ToWorldCoordinates(int screenX, int screenY)
    {
        return _camera.ToWorldCoordinates(screenX, screenY);
    }

    public void DrawLine(int startX, int startY, int endX, int endY)
    {
        ThrowIfDisposed();
        _sdl.RenderDrawLine(_renderer, startX, startY, endX, endY);
    }

    public void DrawWorldLine(int startX, int startY, int endX, int endY)
    {
        ThrowIfDisposed();

        var screenStart = _camera.ToScreenCoordinates(startX, startY);
        var screenEnd = _camera.ToScreenCoordinates(endX, endY);

        _sdl.RenderDrawLine(_renderer, screenStart.X, screenStart.Y, screenEnd.X, screenEnd.Y);
    }

    public void FillRectangle(int x, int y, int width, int height)
    {
        ThrowIfDisposed();

        var screenPosition = _camera.ToScreenCoordinates(x, y);

        for (var currentY = screenPosition.Y; currentY < screenPosition.Y + height; currentY++)
        {
            _sdl.RenderDrawLine(
                _renderer,
                screenPosition.X,
                currentY,
                screenPosition.X + width,
                currentY
            );
        }
    }

    public void DrawRectangle(int x, int y, int width, int height)
    {
        ThrowIfDisposed();

        var screenPosition = _camera.ToScreenCoordinates(x, y);

        var left = screenPosition.X;
        var right = screenPosition.X + width;
        var top = screenPosition.Y;
        var bottom = screenPosition.Y + height;

        _sdl.RenderDrawLine(_renderer, left, top, right, top);
        _sdl.RenderDrawLine(_renderer, left, bottom, right, bottom);
        _sdl.RenderDrawLine(_renderer, left, top, left, bottom);
        _sdl.RenderDrawLine(_renderer, right, top, right, bottom);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        foreach (var texture in _textures.Values)
        {
            if (texture.Pointer != IntPtr.Zero)
            {
                _sdl.DestroyTexture((Texture*)texture.Pointer);
            }
        }

        _textures.Clear();


        if (_renderer != null)
        {
            _sdl.DestroyRenderer(_renderer);
            _renderer = null;
        }

        _disposed = true;
        GC.SuppressFinalize(this);
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(GameRenderer));
        }
    }

    ~GameRenderer()
    {
        if (_renderer != null)
        {
            _sdl.DestroyRenderer(_renderer);
            _renderer = null;
        }
    }


    private sealed class TextureInfo
    {
        public TextureInfo(IntPtr pointer, int width, int height)
        {
            Pointer = pointer;
            Width = width;
            Height = height;
        }

        public IntPtr Pointer { get; }
        public int Width { get; }
        public int Height { get; }
    }
    
    public int LoadTexture(string fileName)
    {
        ThrowIfDisposed();

        using var stream = File.OpenRead(fileName);
        var image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);

        fixed (byte* data = image.Data)
        {
            var imageSurface = _sdl.CreateRGBSurfaceWithFormatFrom(
                data,
                image.Width,
                image.Height,
                32,
                image.Width * 4,
                (uint)PixelFormatEnum.Rgba32
            );

            if (imageSurface == null)
            {
                throw new InvalidOperationException("Failed to create surface from image data.");
            }

            var imageTexture = _sdl.CreateTextureFromSurface(_renderer, imageSurface);

            _sdl.FreeSurface(imageSurface);

            if (imageTexture == null)
            {
                throw new InvalidOperationException("Failed to create texture from surface.");
            }

            var textureId = _textureId;
            _textures[textureId] = new TextureInfo((IntPtr)imageTexture, image.Width, image.Height);
            _textureId++;

            return textureId;
        }
    }

    public int GetTextureWidth(int textureId)
{
    if (!_textures.TryGetValue(textureId, out var texture))
    {
        throw new InvalidOperationException($"Texture {textureId} was not loaded.");
    }

    return texture.Width;
}

public int GetTextureHeight(int textureId)
{
    if (!_textures.TryGetValue(textureId, out var texture))
    {
        throw new InvalidOperationException($"Texture {textureId} was not loaded.");
    }

    return texture.Height;
}

    public void RenderTexture(
    int textureId,
    int sourceX,
    int sourceY,
    int sourceWidth,
    int sourceHeight,
    int destinationX,
    int destinationY,
    int destinationWidth,
    int destinationHeight,
    RendererFlip flip = RendererFlip.None)
    {
        ThrowIfDisposed();

        if (!_textures.TryGetValue(textureId, out var texture))
        {
            return;
        }

        var screenPosition = _camera.ToScreenCoordinates(destinationX, destinationY);

        var sourceRectangle = new Silk.NET.Maths.Rectangle<int>(
            sourceX,
            sourceY,
            sourceWidth,
            sourceHeight
        );

        var destinationRectangle = new Silk.NET.Maths.Rectangle<int>(
            screenPosition.X,
            screenPosition.Y,
            destinationWidth,
            destinationHeight
        );

        var center = new Silk.NET.Maths.Vector2D<int>(destinationWidth / 2, destinationHeight / 2);

        _sdl.RenderCopyEx(
        _renderer,
        (Texture*)texture.Pointer,
        in sourceRectangle,
        in destinationRectangle,
        0,
        null,
        flip
    );
    }

    public void RenderTextureOnScreen(
    int textureId,
    int sourceX,
    int sourceY,
    int sourceWidth,
    int sourceHeight,
    int destinationX,
    int destinationY,
    int destinationWidth,
    int destinationHeight,
    RendererFlip flip = RendererFlip.None)
    {
        ThrowIfDisposed();

        if (!_textures.TryGetValue(textureId, out var texture))
        {
            return;
        }

        var sourceRectangle = new Silk.NET.Maths.Rectangle<int>(
            sourceX,
            sourceY,
            sourceWidth,
            sourceHeight
        );

        var destinationRectangle = new Silk.NET.Maths.Rectangle<int>(
            destinationX,
            destinationY,
            destinationWidth,
            destinationHeight
        );

        _sdl.RenderCopyEx(
            _renderer,
            (Texture*)texture.Pointer,
            in sourceRectangle,
            in destinationRectangle,
            0,
            null,
            flip
        );
    }

}