using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace LanternValeMG.Lighting
{
    public sealed class LightManager
    {
        private readonly List<LightSource> _lights = new();
        private RenderTarget2D _lightTarget;
        private Texture2D _radialTex;
        private readonly GraphicsDevice _gd;

        // Seconds per in-game minute (test-friendly; 0.2 => 2h lasts 24s)
        public float SecondsPerInGameMinute { get; set; } = 0.2f;

        public float AmbientMultiplier { get; set; } = 0.10f; // very dark default

        public LightManager(GraphicsDevice gd)
        {
            _gd = gd;
        }

        public void EnsureTargets(int width, int height)
        {
            if (_lightTarget == null || _lightTarget.Width != width || _lightTarget.Height != height)
            {
                _lightTarget?.Dispose();
                _lightTarget = new RenderTarget2D(_gd, width, height, false, SurfaceFormat.Color, DepthFormat.None);
            }

            if (_radialTex == null)
            {
                _radialTex = GradientTexture.CreateRadial(_gd, 256);
            }
        }

        public void Add(LightSource light) => _lights.Add(light);

        public void Update(GameTime gameTime)
        {
            for (int i = _lights.Count - 1; i >= 0; i--)
            {
                var l = _lights[i];
                l.Update(gameTime, SecondsPerInGameMinute);
                if (!l.IsAlive) _lights.RemoveAt(i);
            }
        }

        // Render the lightmap (white where lit, ambient gray elsewhere)
        public void RenderLightMap(SpriteBatch sb, int screenW, int screenH)
        {
            EnsureTargets(screenW, screenH);

            _gd.SetRenderTarget(_lightTarget);
            _gd.Clear(new Color(AmbientMultiplier, AmbientMultiplier, AmbientMultiplier)); // ambient

            sb.Begin(SpriteSortMode.Deferred, BlendState.Additive); // additive to build brighter zones

            foreach (var l in _lights)
            {
                if (!l.IsAlive) continue;
                float radius = l.CurrentRadiusPx();
                float scale = (radius * 2f) / _radialTex.Width; // texture is diameter-scaled
                // intensity tint drives brightness
                var color = new Color(l.Intensity, l.Intensity, l.Intensity);
                sb.Draw(_radialTex,
                        position: l.Position,
                        sourceRectangle: null,
                        color: color,
                        rotation: 0f,
                        origin: new Vector2(_radialTex.Width / 2f, _radialTex.Height / 2f),
                        scale: scale,
                        effects: SpriteEffects.None,
                        layerDepth: 0f);
            }

            sb.End();

            _gd.SetRenderTarget(null);
        }

        // Multiply the lightmap over the scene
        private static readonly BlendState Multiply = new BlendState
        {
            ColorBlendFunction = BlendFunction.Add,
            ColorSourceBlend = Blend.DestinationColor, // src = lightMap, dest = scene => src * dest
            ColorDestinationBlend = Blend.Zero,
            AlphaBlendFunction = BlendFunction.Add,
            AlphaSourceBlend = Blend.One,
            AlphaDestinationBlend = Blend.Zero
        };

        public void DrawComposite(SpriteBatch sb, Texture2D lightTexture)
        {
            sb.Begin(SpriteSortMode.Immediate, Multiply);
            sb.Draw(lightTexture, Vector2.Zero, Color.White);
            sb.End();
        }

        public Texture2D LightTexture => _lightTarget;
    }
}
