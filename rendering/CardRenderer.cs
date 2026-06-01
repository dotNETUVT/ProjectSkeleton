using Silk.NET.SDL;

namespace TheAdventure;

public sealed class CardRenderer : IRenderable
{
    private readonly Card _card;
    private readonly int _x;
    private readonly int _y;
    public const int CardWidth = 50;
    public const int CardHeight = 75;

    public CardRenderer(Card card, int x, int y)
    {
        _card = card;
        _x = x;
        _y = y;
    }

    public void Render(SdlWrapper wrapper, int windowWidth, int windowHeight)
    {
        if (!_card.FaceUp)
        {
            wrapper.FillRect(_x, _y, CardWidth, CardHeight, 30, 125, 180);
            wrapper.DrawRect(_x, _y, CardWidth, CardHeight, 0, 0, 0);
            return;
        }

        wrapper.FillRect(_x, _y, CardWidth, CardHeight, 255, 255, 255);
        wrapper.DrawRect(_x, _y, CardWidth, CardHeight, 0, 0, 0);
        byte cr = _card.IsRed ? (byte)200 : (byte)20;
        byte cg = (byte)20;
        byte cb = (byte)20;
        PixelText.RenderText(wrapper, _card.RLabel, _x + 3, _y + 3, cr, cg, cb);
        PixelText.RenderText(wrapper, _card.SLabel, _x + 16, _y + 28, cr, cg, cb);
    }
}