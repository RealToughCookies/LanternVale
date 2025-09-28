using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace LanternValeMG;

public enum LightType { Flare, Candle, Campfire, Brazier, Post, Mushroom }

public sealed class LightSource
{
    public Vector2 Position;
    public int Lux;
    public float Radius;           // pixels from center to edge
    public float RemainingSeconds; // <0 == permanent

    public bool IsPermanent => RemainingSeconds < 0f;
    public bool Alive => IsPermanent || RemainingSeconds > 0f;

    public LightSource(Vector2 pos, int lux, float radius, float seconds)
    {
        Position = pos; Lux = lux; Radius = radius; RemainingSeconds = seconds;
    }

    public void Update(GameTime gt)
    {
        if (!IsPermanent)
            RemainingSeconds -= (float)gt.ElapsedGameTime.TotalSeconds;
    }
}

public sealed class LightManager
{
    private readonly List<LightSource> _sources = new();
    public IReadOnlyList<LightSource> Sources => _sources;

    public void Clear() => _sources.Clear();

    public void Update(GameTime gt)
    {
        foreach (var s in _sources) s.Update(gt);
        _sources.RemoveAll(s => !s.Alive);
    }

    public void Spawn(LightType type, Vector2 pos)
    {
        // Debug-duration mapping: 1 in-game min ≈ 1s
        var (lux, radius, seconds) = type switch
        {
            LightType.Flare    => (9, 256f, 15f),   // 15 in-game minutes
            LightType.Candle   => (4, 128f, 120f),  // 2 in-game hours
            LightType.Campfire => (6, 256f, 300f),  // 5 in-game hours
            LightType.Brazier  => (7, 256f, -1f),   // permanent
            LightType.Post     => (6, 220f, -1f),   // permanent
            LightType.Mushroom => (2, 96f,  -1f),   // permanent
            _ => (5, 128f, 60f)
        };
        _sources.Add(new LightSource(pos, lux, radius, seconds));
    }

    public void Draw(SpriteBatch sb, Texture2D lightTex)
    {
        var origin = new Vector2(lightTex.Width / 2f, lightTex.Height / 2f);
        foreach (var s in _sources)
        {
            float intensity = LightConstants.LuxToIntensity(s.Lux);
            float scale = s.Radius / (lightTex.Width / 2f); // convert radius→sprite scale
            sb.Draw(lightTex, s.Position, null, Color.White * intensity, 0f, origin, scale, SpriteEffects.None, 0f);
        }
    }
}
