namespace LanternValeMG;

public static class LightConstants
{
    public static float LuxToIntensity(int lux) => System.Math.Clamp(lux, 0, 10) / 10f;

    public enum LuxLevel
    {
        Mushroom = 2,
        Candle   = 4,
        Handheld = 5,
        Campfire = 6,
        Post     = 6,
        Brazier  = 7,
        Flare    = 9
    }
}
