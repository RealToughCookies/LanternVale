using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace LanternValeMG.Systems.Hud
{
    public sealed class LuxMeterOverlay
    {
        public int Lux { get; set; }
        public bool Visible { get; set; } = true;

        readonly Texture2D _pixel;
        readonly Rectangle _baseRect;
        readonly int _barWidth;
        readonly int _barHeight;
        readonly int _segments;

        public LuxMeterOverlay(GraphicsDevice gd, int segments = 10, int barWidth = 140, int barHeight = 12, int margin = 12)
        {
            _segments = segments;
            _barWidth = barWidth;
            _barHeight = barHeight;

            _pixel = new Texture2D(gd, 1, 1);
            _pixel.SetData(new[] { Color.White });

            _baseRect = new Rectangle(margin, margin, _barWidth, _barHeight);
        }

        public void Draw(SpriteBatch sb)
        {
            if (!Visible) return;

            DrawRect(sb, _baseRect, Color.Black * 0.35f);
            DrawBorder(sb, _baseRect, 2, Color.Black * 0.65f);

            int filled = MathHelper.Clamp(Lux, 0, _segments);
            int segW = _barWidth / _segments;

            for (int i = 0; i < _segments; i++)
            {
                var segRect = new Rectangle(
                    _baseRect.X + i * segW,
                    _baseRect.Y,
                    (i == _segments - 1) ? _baseRect.Right - (_baseRect.X + i * segW) : segW,
                    _barHeight
                );

                Color c =
                    (i < 3) ? new Color(190, 60, 60) :
                    (i < 5) ? new Color(210, 150, 60) :
                    (i < 7) ? new Color(230, 210, 90) :
                              new Color(245, 240, 170);

                float a = (i < filled) ? 0.95f : 0.25f;
                DrawRect(sb, segRect, c * a);

                if (i > 0) DrawRect(sb, new Rectangle(segRect.X, segRect.Y, 1, segRect.Height), Color.Black * 0.25f);
            }
        }

        void DrawRect(SpriteBatch sb, Rectangle r, Color c) => sb.Draw(_pixel, r, c);

        void DrawBorder(SpriteBatch sb, Rectangle r, int thickness, Color c)
        {
            DrawRect(sb, new Rectangle(r.X, r.Y, r.Width, thickness), c);
            DrawRect(sb, new Rectangle(r.X, r.Y, thickness, r.Height), c);
            DrawRect(sb, new Rectangle(r.Right - thickness, r.Y, thickness, r.Height), c);
            DrawRect(sb, new Rectangle(r.X, r.Bottom - thickness, r.Width, thickness), c);
        }
    }
}
