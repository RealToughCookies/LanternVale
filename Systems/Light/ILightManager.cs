// ILightManager.cs
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace LanternValeMG.Systems.Light
{
    public interface ILightManager
    {
        void Draw(SpriteBatch spriteBatch);
        int GetLuxAt(Vector2 worldPos);
    }
}
