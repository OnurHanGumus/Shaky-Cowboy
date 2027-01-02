using System;

[Serializable]
public enum SaveDataEnums
{
    Level,
    Money,

    HealthUpgrade,
    DamageMultiplierUpgrade,
    ReloadSpeedUpgrade,
    MagazineCapacityUpgrade,

    Music,
    GraphicsQuality,
    BountyClaims,
    BountyWins,
    // Preserve serialized IDs from previous versions.
    BountyWeek = 11,
    BountyWeekWins,
    LegendaryClaim,
    LegendaryHats,
    BountySchedule = 16,
    FocusUpgrade = 17,
    Haptics = 18,
}
