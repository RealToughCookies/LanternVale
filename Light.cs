using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace LanternValeMG;

public static class Light
{
    public static Texture2D MakeRadialTexture(GraphicsDevice gd, int size)
    {
        var tex = new Texture2D(gd, size, size);
        var data = new Color[size * size];
        var center = new Vector2(size / 2f, size / 2f);
        float maxDist = size / 2f;

        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dx = x - center.X;
            float dy = y - center.Y;
            float d = (float)System.Math.Sqrt(dx * dx + dy * dy);
            float t = MathHelper.Clamp(1f - (d / maxDist), 0f, 1f);
            float a = t * t; // smoother penumbra
            data[y * size + x] = new Color(1f, 1f, 1f, a);
        }

        tex.SetData(data);
        return tex;
    }
}
