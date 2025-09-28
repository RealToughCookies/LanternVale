namespace LanternValeMG.Systems.Combat
{
    public static class AccuracyModel
    {
        // Returns a multiplier (0..1). Apply to hit chance, aim cone, or spread.
        // Lux bands (0..10): 4/3/2/1/0 => -5/-10/-20/-30/-40%
        public static float GetAccuracyMultiplierFromLux(int lux0to10)
        {
            int l = System.Math.Clamp(lux0to10, 0, 10);
            return l switch
            {
                >= 5 => 1.00f, // safe/bright: no penalty
                4    => 0.95f,
                3    => 0.90f,
                2    => 0.80f,
                1    => 0.70f,
                _    => 0.60f, // 0 lux
            };
        }
    }
}
