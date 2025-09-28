using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace LanternValeMG
{
    public static class GradientTexture
    {
        // Creates a radial gradient (white center -> black edge) for additive lightmap
        public static Texture2D CreateRadial(GraphicsDevice gd, int diameter)
        {
            int w = diameter;
            int h = diameter;
            var tex = new Texture2D(gd, w, h, false, SurfaceFormat.Color);
            var data = new Color[w * h];
            Vector2 c = new Vector2(w - 1, h - 1) * 0.5f;
            float r = w * 0.5f;

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), c) / r; // 0..1
                // smooth falloff: 1 at center, 0 at edge
                float v = MathHelper.Clamp(1f - SmoothStep(0f, 1f, d), 0f, 1f);
                data[y * w + x] = new Color(v, v, v, v);
            }

            tex.SetData(data);
            return tex;
        }

        private static float SmoothStep(float a, float b, float t)
        {
            t = MathHelper.Clamp((t - a) / (b - a), 0f, 1f);
            return t * t * (3f - 2f * t);
        }
    }
}
