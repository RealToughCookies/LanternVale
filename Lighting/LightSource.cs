using System;
using Microsoft.Xna.Framework;

namespace LanternValeMG.Lighting
{
    public sealed class LightSource
    {
        public LightKind Kind { get; }
        // World position provider (handheld follows player)
        private readonly Func<Vector2> _positionGetter;
        public Vector2 Position => _positionGetter?.Invoke() ?? _position;

        private Vector2 _position;

        // Lux strength on our 0–10 scale
        public int Lux { get; }

        // Base radius in pixels (scaled by lux)
        public float BaseRadiusPx { get; }

        // Duration in *in-game minutes*. -1 = permanent
        public float DurationMinutes { get; }
        public float MinutesRemaining { get; private set; }

        // Flicker starts at last 20% of life
        public float FlickerStartFraction { get; } = 0.20f;

        // Whether this light is considered permanent (braziers later) or time-limited
        public bool IsPermanent => DurationMinutes < 0f;

        // Intensity multiplier (0–1); flickers near end-of-life
        public float Intensity { get; private set; } = 1f;

        // Factory helpers
        public static LightSource Candle(Vector2 pos) =>
            new LightSource(LightKind.Candle, pos, null, lux:4, baseRadiusPx:240f, durationMinutes:120f); // 2h

        public static LightSource Campfire(Vector2 pos) =>
            new LightSource(LightKind.Campfire, pos, null, lux:6, baseRadiusPx:360f, durationMinutes:300f); // 5h

        public static LightSource Handheld(Func<Vector2> follow) =>
            new LightSource(LightKind.Handheld, Vector2.Zero, follow, lux:5, baseRadiusPx:300f, durationMinutes:300f); // 5h

        private LightSource(LightKind kind, Vector2 pos, Func<Vector2> follow, int lux, float baseRadiusPx, float durationMinutes)
        {
            Kind = kind;
            _position = pos;
            _positionGetter = follow;
            Lux = Math.Clamp(lux, 0, 10);
            BaseRadiusPx = Math.Max(8f, baseRadiusPx);
            DurationMinutes = durationMinutes;
            MinutesRemaining = durationMinutes;
        }

        // minuteScale: real seconds per in-game minute  (e.g., 0.2 => 2h = 24s; great for tests)
        public void Update(GameTime gt, float minuteScale)
        {
            if (!IsPermanent && MinutesRemaining > 0f)
            {
                float dt = (float)gt.ElapsedGameTime.TotalSeconds;
                MinutesRemaining = Math.Max(0f, MinutesRemaining - dt / Math.Max(0.001f, minuteScale));

                float lifeFrac = DurationMinutes <= 0f ? 1f : MathHelper.Clamp(MinutesRemaining / DurationMinutes, 0f, 1f);
                // Base intensity from lux (simple: 0.5..1.0 scale)
                float baseIntensity = MathHelper.Lerp(0.5f, 1.0f, Lux / 10f);

                // Flicker when near the end of life
                if (lifeFrac <= FlickerStartFraction && !IsPermanent)
                {
                    float t = (float)gt.TotalGameTime.TotalSeconds * 20f; // fast flicker
                    float jitter = (float)(Math.Sin(t * 1.3f) * 0.07f + Math.Sin(t * 0.77f) * 0.05f);
                    Intensity = MathHelper.Clamp(baseIntensity * (0.8f + 0.2f * (float)Math.Abs(Math.Sin(t))) + jitter, 0.3f, 1.1f);
                }
                else
                {
                    Intensity = baseIntensity;
                }
            }
            else
            {
                // Permanent or expired
                Intensity = IsPermanent ? MathHelper.Lerp(0.5f, 1.0f, Lux / 10f) : 0f;
            }
        }

        public bool IsAlive => IsPermanent || MinutesRemaining > 0f;

        public float CurrentRadiusPx()
        {
            // Small breathing with intensity (keeps overlap union feel)
            return BaseRadiusPx * MathHelper.Clamp(0.9f + 0.2f * (Intensity - 0.5f), 0.75f, 1.2f);
        }
    }
}
