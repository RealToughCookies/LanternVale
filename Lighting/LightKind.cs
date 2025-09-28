namespace LanternValeMG // <- keep whatever your project uses
{
    public enum LightKind
    {
        Unknown = 0,

        // Canonical kinds
        Flare = 1,
        Candle = 2,
        Brazier = 3,
        Post = 4,
        Campfire = 5,
        HandheldLantern = 6,
        BioluminescentMushroom = 7,

        // Aliases (backward compatibility)
        Handheld = HandheldLantern,              // <-- fixes your errors
        Lantern = HandheldLantern,
        LanternPost = Post,
        Mushroom = BioluminescentMushroom
    }
}
