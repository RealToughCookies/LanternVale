using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace LanternValeMG;

public static class Primitives
{
    public static Texture2D MakePixel(GraphicsDevice gd)
    {
        var tex = new Texture2D(gd, 1, 1);
        tex.SetData(new[] { Color.White });
        return tex;
    }

    public static void FillRect(this SpriteBatch sb, Texture2D px, Rectangle r, Color c)
        => sb.Draw(px, r, c);
}
