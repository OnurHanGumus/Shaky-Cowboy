using System;

[Serializable]
public enum HapticEnums
{
    Fire = 0,
    Die = 1,
    Click = 2,

    EnemyBodyHit,
    EnemyHeadshot,
    EnemyKilled,
    FinalKill,
    BossFinalKill,
    EnemyFallKill,
    PlayerHit,
    PlayerCriticalHit,
    ReloadStart,
    ReloadComplete,
    ObstacleHit,
    ObstacleDestroyed,
    DryFire,

    BulletTimeActivate,
    BulletTimeExit,
    BulletTimeDepleted,
    FocusReady,

    BountyNotice,
    BountyPosterDrop,
    BountyReady,
    BountyDraw,
    BountyPaidStamp,
    BountyGotAway,
    WeeklyChestClaimed,

    UpgradePurchased,
    UpgradeMaxed,
    UpgradeUnaffordable,
    CampaignWin,
    ToggleSwitch,
}