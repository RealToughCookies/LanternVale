using System;
using System.Collections.Generic;

namespace LanternValeMG
{
    /// <summary>
    /// Immutable definition for a light source kind.
    /// DurationMinutes: null => permanent.
    /// </summary>
    public sealed class LightDef
    {
        public LightKind Kind { get; }
        public int Lux { get; }               // 0–10 scale
        public float RadiusTiles { get; }     // default visual/game radius in tiles
        public int? DurationMinutes { get; }  // in-game minutes; null => permanent
        public bool Portable { get; }         // carried / tossable by player?
        public string Notes { get; }

        public LightDef(LightKind kind, int lux, float radiusTiles, int? durationMinutes, bool portable, string notes = "")
        {
            Kind = kind;
            Lux = lux;
            RadiusTiles = radiusTiles;
            DurationMinutes = durationMinutes;
            Portable = portable;
            Notes = notes ?? "";
        }
    }

    /// <summary>
    /// Canonical light balance table (no magic numbers in code).
    /// </summary>
    public static class LightCatalog
    {
        private static readonly Dictionary<LightKind, LightDef> _defs = new()
        {
            // Lux mapping locked by design:
            // Flare 9 / 15m; Candle 4 / 2h; Brazier 7 / permanent; Post 6 / permanent;
            // Handheld 5 / 5h; Shrooms 2 / infinite; Campfire 6 / 5h.

            { LightKind.Flare, new LightDef(
                kind: LightKind.Flare,
                lux: 9,
                radiusTiles: 8f,
                durationMinutes: 15,
                portable: true,
                notes: "Tossable; brief blind on some mobs") },

            { LightKind.Candle, new LightDef(
                kind: LightKind.Candle,
                lux: 4,
                radiusTiles: 3.5f,
                durationMinutes: 120,
                portable: true,
                notes: "Cheap filler light") },

            { LightKind.Brazier, new LightDef(
                kind: LightKind.Brazier,
                lux: 7,
                radiusTiles: 7f,
                durationMinutes: null, // permanent
                portable: false,
                notes: "Dungeon checkpoint; some elites can dampen") },

            { LightKind.Post, new LightDef(
                kind: LightKind.Post,
                lux: 6,
                radiusTiles: 6.5f,
                durationMinutes: null, // permanent (fuel system is meta)
                portable: false,
                notes: "Road/town network node") },

            { LightKind.Campfire, new LightDef(
                kind: LightKind.Campfire,
                lux: 6,
                radiusTiles: 6f,
                durationMinutes: 300, // 5h
                portable: false,
                notes: "Rest/cook anchor; end-of-life flicker") },

            { LightKind.HandheldLantern, new LightDef(
                kind: LightKind.HandheldLantern,
                lux: 5,
                radiusTiles: 5.5f,
                durationMinutes: 300, // 5h
                portable: true,
                notes: "Player-carried mobile light") },

            { LightKind.BioluminescentMushroom, new LightDef(
                kind: LightKind.BioluminescentMushroom,
                lux: 2,
                radiusTiles: 2.5f,
                durationMinutes: null, // ambient/infinite
                portable: false,
                notes: "Ambient, very dim; decorative") },
        };

        /// <summary>Get definition (falls back to Candle if unknown).</summary>
        public static LightDef Get(LightKind kind)
            => _defs.TryGetValue(kind, out var def) ? def : _defs[LightKind.Candle];

        /// <summary>Convenience accessors.</summary>
        public static int Lux(this LightKind kind) => Get(kind).Lux;
        public static float RadiusTiles(this LightKind kind) => Get(kind).RadiusTiles;
        public static int? DurationMinutes(this LightKind kind) => Get(kind).DurationMinutes;
        public static bool IsPortable(this LightKind kind) => Get(kind).Portable;
        public static bool IsPermanent(this LightKind kind) => Get(kind).DurationMinutes is null;
    }
}