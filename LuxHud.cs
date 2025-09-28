using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace LanternValeMG;

public sealed class LuxHud
{
    private readonly Texture2D _px;
    private readonly int _barWidth = 200;
    private readonly int _barHeight = 12;
    private readonly int _segments = 10;
    private readonly int _gap = 2;

    public LuxHud(GraphicsDevice gd)
    {
        _px = Primitives.MakePixel(gd);
    }

    public void Draw(SpriteBatch sb, int lux, Rectangle viewport)
    {
        var x = 12;
        var y = 12;
        var segW = (_barWidth - (_gap * (_segments - 1))) / _segments;

        for (int i = 0; i < _segments; i++)
        {
            var filled = i < lux;
            Color col;
            if (i >= 9) col = new Color(255,255,255);
            else if (i >= 7) col = new Color(255,170,64);
            else if (i >= 5) col = new Color(220,180,64);
            else col = new Color(110,110,120);

            if (!filled) col *= 0.25f;

            var rx = x + i * (segW + _gap);
            sb.FillRect(_px, new Rectangle(rx, y, segW, _barHeight), col);
        }

        sb.FillRect(_px, new Rectangle(x, y + _barHeight + 3, _barWidth, 2), new Color(80,80,90));
    }
}
