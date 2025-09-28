using System;
using System.Diagnostics;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using static LanternValeMG.LightConstants; // for LuxToIntensity/LuxLevel (keep if you have this)
using LanternValeMG.Lighting;   
using Microsoft.Xna.Framework.Input;
using LanternValeMG.Systems.Hud;
using LanternValeMG.Systems.Light;
           // for LightKind enum

namespace LanternValeMG
{
    public class Game1 : Game
    {
        private Microsoft.Xna.Framework.Graphics.SpriteBatch _spriteBatch;
        private GraphicsDeviceManager _graphics;
        private ILightManager _lightManager;

        // Visual helpers
        private Texture2D _whitePixel;
        private Texture2D _lightTex;     // radial falloff texture (we generate it here)

        // Demo lux title
        private int _currentLux = (int)LuxLevel.Campfire; // start at 6
        private float _intensity; // from LuxToIntensity
        private KeyboardState _prevKb;

        // (if you added the HUD earlier)
        private LanternValeMG.Systems.Hud.LuxMeterOverlay _luxHud;
        private int _luxForHud = 0;
        private bool _toggleHud = true;



        // Player marker
        private Vector2 _playerPos = new Vector2(400, 300);

        // Time accumulator (for flicker)
        private float _timeAccum;

        // --- Self-contained lighting (no LightManager) ---
        private readonly List<LVLight> _lights = new();
        private float _ambient = 0.25f;            // 25% visibility at “night” for testing
        private float _secPerInGameMinute = 0.2f;  // test scale: 2h = 24 seconds

        private int _handheldIndex = -1;           // track the single handheld light

        private struct LVLight
        {
            public Vector2 Pos;
            public int Lux;                 // 0..10
            public float BaseRadiusPx;      // pixels
            public float DurationMin;       // -1 = permanent
            public float MinutesRemaining;
            public float Intensity;         // 0..1
            public LightKind Kind;          // Candle/Campfire/.../Handheld

            public bool Permanent => DurationMin < 0f;
            public bool IsAlive => Permanent || MinutesRemaining > 0f;

            public LVLight(Vector2 pos, int lux, float radiusPx, float durationMin, LightKind kind)
            {
                Pos = pos;
                Lux = Math.Clamp(lux, 0, 10);
                BaseRadiusPx = Math.Max(8f, radiusPx);
                DurationMin = durationMin;
                MinutesRemaining = durationMin < 0 ? -1f : durationMin;
                Intensity = 1f;
                Kind = kind;
            }
        }

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            Window.Title = $"LanternVale – Lux {_currentLux}";
        }

        protected override void LoadContent()
        {
               
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _luxHud = new LanternValeMG.Systems.Hud.LuxMeterOverlay(GraphicsDevice);
            _lightManager = new NullLightManager(); // prevents "_lightManager does not exist"


            // 1x1 white
            _whitePixel = new Texture2D(GraphicsDevice, 1, 1);
            _whitePixel.SetData(new[] { Color.White });

            // Generate the radial falloff texture here (no external dependency)
            _lightTex = CreateRadial(GraphicsDevice, 256);

            _intensity = LuxToIntensity(_currentLux);

            // Start with a campfire so you see light immediately
            SpawnCampfire(_playerPos);
        }

        protected override void Update(GameTime gameTime)
        {
            var kb = Keyboard.GetState();

            var k = Keyboard.GetState();
            if (k.IsKeyDown(Keys.F1)) _toggleHud = true;
            if (k.IsKeyDown(Keys.F2)) _toggleHud = false;
            if (_luxHud != null) _luxHud.Visible = _toggleHud;

            if (k.IsKeyDown(Keys.F3)) _luxForHud = System.Math.Max(0, _luxForHud - 1);
            if (k.IsKeyDown(Keys.F4)) _luxForHud = System.Math.Min(10, _luxForHud + 1);

            if (kb.IsKeyDown(Keys.Escape)) Exit();

            // Title lux toggles (demo only)
            if (Pressed(kb, Keys.F)) SetLux((int)LuxLevel.Flare);
            if (Pressed(kb, Keys.C)) SetLux((int)LuxLevel.Campfire);
            if (Pressed(kb, Keys.H)) SetLux((int)LuxLevel.Handheld);
            if (Pressed(kb, Keys.N)) SetLux((int)LuxLevel.Candle);
            if (Pressed(kb, Keys.M)) SetLux((int)LuxLevel.Mushroom);

            // Spawn lights at mouse (supports number row + numpad)
            var mouse = Mouse.GetState();
            var mousePos = new Vector2(mouse.X, mouse.Y);

            bool PressedAny(Keys a, Keys b) => Pressed(kb, a) || Pressed(kb, b);

            if (PressedAny(Keys.D1, Keys.NumPad1)) SpawnCandle(mousePos);
            if (PressedAny(Keys.D2, Keys.NumPad2)) SpawnCampfire(mousePos);
            if (PressedAny(Keys.D3, Keys.NumPad3)) SpawnBrazier(mousePos);
            if (PressedAny(Keys.D4, Keys.NumPad4)) SpawnPost(mousePos);
            if (PressedAny(Keys.D5, Keys.NumPad5)) SpawnMushroom(mousePos);
            if (PressedAny(Keys.D6, Keys.NumPad6)) SpawnFlare(mousePos);
            if (Pressed(kb, Keys.Back)) _lights.Clear();

            // Toggle handheld (single instance, follows player)
            if (Pressed(kb, Keys.H)) ToggleHandheld();

            // Move the little player marker
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            float speed = 220f * dt;
            if (kb.IsKeyDown(Keys.W)) _playerPos.Y -= speed;
            if (kb.IsKeyDown(Keys.S)) _playerPos.Y += speed;
            if (kb.IsKeyDown(Keys.A)) _playerPos.X -= speed;
            if (kb.IsKeyDown(Keys.D)) _playerPos.X += speed;

            // Update lights (lifetimes + flicker)
            _timeAccum += dt;
            UpdateLights(dt);

            _prevKb = kb;
            base.Update(gameTime);
        }

        private void UpdateLights(float dt)
        {
            for (int i = _lights.Count - 1; i >= 0; i--)
            {
                var l = _lights[i];

                // Lifetime
                if (!l.Permanent)
                {
                    l.MinutesRemaining = Math.Max(0f, l.MinutesRemaining - dt / Math.Max(0.001f, _secPerInGameMinute));
                }

                // Base intensity: map lux 0..10 => 0.5..1.0
                float baseIntensity = MathHelper.Lerp(0.5f, 1.0f, l.Lux / 10f);

                // Flicker in last 20% of life (time-limited only)
                if (!l.Permanent && l.MinutesRemaining <= (l.DurationMin * 0.20f))
                {
                    float t = _timeAccum; // seconds since start
                    float flicker = (float)(0.85
                                    + Math.Sin(t * 6.3f) * 0.08
                                    + Math.Sin(t * 3.7f) * 0.05);
                    l.Intensity = MathHelper.Clamp(baseIntensity * flicker, 0.3f, 1.1f);
                }
                else
                {
                    l.Intensity = baseIntensity;
                }

                // Remove expired
                if (!l.Permanent && l.MinutesRemaining <= 0f)
                {
                    _lights.RemoveAt(i);
                }
                else
                {
                    _lights[i] = l;
                }
            }

            // Ensure handheld (if any) follows the player
            if (_handheldIndex >= 0 && _handheldIndex < _lights.Count)
            {
                var h = _lights[_handheldIndex];
                if (h.Kind == LightKind.Handheld)
                {
                    h.Pos = _playerPos;
                    _lights[_handheldIndex] = h;
                }
                else
                {
                    _handheldIndex = -1; // safety if list changed
                }
            }
        }

        // --- Spawners ---
        private void SpawnCandle   (Vector2 pos) => _lights.Add(new LVLight(pos, 4, 240f, 120f, LightKind.Candle));   // 2h
        private void SpawnCampfire (Vector2 pos) => _lights.Add(new LVLight(pos, 6, 360f, 300f, LightKind.Campfire)); // 5h
        private void SpawnBrazier  (Vector2 pos) => _lights.Add(new LVLight(pos, 7, 420f,  -1f, LightKind.Brazier));  // perm
        private void SpawnPost     (Vector2 pos) => _lights.Add(new LVLight(pos, 6, 360f,  -1f, LightKind.Post));     // perm
        private void SpawnMushroom (Vector2 pos) => _lights.Add(new LVLight(pos, 2, 160f,  -1f, LightKind.Mushroom)); // ∞
        private void SpawnFlare    (Vector2 pos) => _lights.Add(new LVLight(pos, 9, 380f,  15f, LightKind.Flare));    // 15m

        // Handheld (Lux 5, 5 in-game hours), follows player, single instance
        private void SpawnHandheld()
        {
            if (_handheldIndex >= 0 && _handheldIndex < _lights.Count && _lights[_handheldIndex].Kind == LightKind.Handheld)
            {
                var h = _lights[_handheldIndex];
                h.MinutesRemaining = 300f;  // refresh 5h
                h.Pos = _playerPos;
                _lights[_handheldIndex] = h;
                return;
            }
            _lights.Add(new LVLight(_playerPos, 5, 300f, 300f, LightKind.Handheld));
            _handheldIndex = _lights.Count - 1;
        }

        private void ToggleHandheld()
        {
            // Off → On
            if (_handheldIndex < 0 || _handheldIndex >= _lights.Count || _lights[_handheldIndex].Kind != LightKind.Handheld)
            {
                SpawnHandheld();
                return;
            }
            // On → Off
            _lights.RemoveAt(_handheldIndex);
            _handheldIndex = -1;
        }

        // --- Draw ---

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // 1) World (grid + player)
            _spriteBatch.Begin();
            DrawGrid();
            _lightManager?.Draw(_spriteBatch);
            _luxHud?.Draw(_spriteBatch);
            if (_luxHud != null)
            {
                _luxHud.Lux = _luxForHud;
                _luxHud.Draw(_spriteBatch);
            }
            _spriteBatch.Draw(_whitePixel, new Rectangle((int)_playerPos.X - 4, (int)_playerPos.Y - 4, 8, 8), Color.Lime);
            _spriteBatch.End();

            // 2) Night overlay (semi-transparent black)
            _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend);
            var vp = GraphicsDevice.Viewport;
            _spriteBatch.Draw(_whitePixel, new Rectangle(0, 0, vp.Width, vp.Height), new Color(0, 0, 0, (int)(255 * (1f - _ambient))));
            _spriteBatch.End();

            // 3) Lights (additive so they brighten the night overlay)
            _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive);
            Texture2D radial = _lightTex ?? CreateRadial(GraphicsDevice, 256);

            foreach (var l in _lights)
            {
                if (!l.IsAlive) continue;

                float intensity = l.Intensity; // 0..1
                float radius = l.BaseRadiusPx * MathHelper.Clamp(0.9f + 0.2f * (intensity - 0.5f), 0.75f, 1.2f);
                float scale = (radius * 2f) / radial.Width;

                // Additive: brighter center, fades outward
                var tint = new Color(intensity, intensity, intensity, intensity);

                _spriteBatch.Draw(
                    radial,
                    l.Pos,
                    null,
                    tint,
                    0f,
                    new Vector2(radial.Width * 0.5f, radial.Height * 0.5f),
                    scale,
                    SpriteEffects.None,
                    0f
                );
            }
            _spriteBatch.End();

            base.Draw(gameTime);
        }

        private void DrawGrid()
        {
            var vp = GraphicsDevice.Viewport;
            int step = 64;
            Color c = new Color(50, 50, 50);
            for (int x = 0; x < vp.Width; x += step)
                _spriteBatch.Draw(_whitePixel, new Rectangle(x, 0, 1, vp.Height), c);
            for (int y = 0; y < vp.Height; y += step)
                _spriteBatch.Draw(_whitePixel, new Rectangle(0, y, vp.Width, 1), c);
        }

        // Utility: quick radial if you don't have a helper
        private static Texture2D CreateRadial(GraphicsDevice gd, int diameter)
        {
            int w = diameter, h = diameter;
            var tex = new Texture2D(gd, w, h, false, SurfaceFormat.Color);
            var data = new Color[w * h];
            Vector2 c = new Vector2((w - 1) * 0.5f, (h - 1) * 0.5f);
            float r = w * 0.5f;

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), c) / r; // 0..1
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

        // Helpers
        private void SetLux(int lux)
        {
            _currentLux = lux;
            _intensity = LuxToIntensity(lux);
            Window.Title = $"LanternVale – Lux {lux}";
        }

        protected override void Initialize()
        {
            // --- LightCatalog sanity check (runs once at startup) ---
            var kind = LightKind.Post;
            int lux = kind.Lux();                  // 6
            float r  = kind.RadiusTiles();         // 6.5
            bool perma = kind.IsPermanent();       // true
            int? mins = LightCatalog.Get(kind).DurationMinutes; // null => permanent
            Debug.WriteLine($"[LightTest] {kind} lux={lux} r={r} perma={perma} mins={(mins?.ToString() ?? "permanent")}");

            base.Initialize();
        }

        private bool Pressed(KeyboardState kb, Keys k) => kb.IsKeyDown(k) && !_prevKb.IsKeyDown(k);
    }
}
