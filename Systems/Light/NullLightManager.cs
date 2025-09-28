// NullLightManager.cs
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace LanternValeMG.Systems.Light
{
    public sealed class NullLightManager : ILightManager
    {
        public void Draw(SpriteBatch spriteBatch) { /* no-op */ }
        public int GetLuxAt(Vector2 worldPos) => 0;
    }
}
