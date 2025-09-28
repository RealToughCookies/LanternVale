namespace LanternValeMG;

public static class LuxRules
{
    // accuracy penalty as NEGATIVE percent (e.g., -0.10f = -10%)
    public static float AccuracyPenalty(int lux) => lux switch
    {
        <= 0 => -0.40f,
        1    => -0.30f,
        2    => -0.20f,
        3    => -0.10f,
        4    => -0.05f,
        _    =>  0.00f
    };

    // movement speed multiplier (1.0 = normal)
    public static float MoveMultiplier(int lux) => lux switch
    {
        <= 0 => 0.70f,
        1 or 2 => 0.80f,
        _ => 1.00f
    };

    public static bool IsSafe(int lux) => lux >= 5;   // no standard spawns
    public static bool IsStrong(int lux) => lux >= 7; // monsters flee/burn
    public static bool IsBlinding(int lux) => lux >= 9;
}
