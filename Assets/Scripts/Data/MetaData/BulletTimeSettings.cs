using UnityEngine;

namespace Data.MetaData
{
    [CreateAssetMenu(fileName = "BulletTimeSettings", menuName = "MySettings/BulletTimeSettings", order = 0)]
    public class BulletTimeSettings : ScriptableObject
    {
        [Header("Bullet Time")]
        [Range(0.05f, 1f)] public float BulletTimeTimeScale = 0.2f;
        [Min(0f)] public float Delay = 0.03f;
        [Min(0.001f)] public float IncreaseAmountOfEveryDelay = 0.1f;

        [Header("Focus Meter")]
        [Range(0f, 1f)] public float StartingFocus = 1f;
        [Range(0f, 1f)] public float MinActivationFocus = 0.25f;
        [Min(0f)] public float RegenPerSecond = 0.05f;
        [Min(0f)] public float RegenDelayAfterExit = 0.6f;
        [Range(0f, 1f)] public float HitRefill = 0.1f;
        [Range(0f, 1f)] public float HeadshotBonusRefill = 0.15f;
        [Range(0f, 1f)] public float KillRefill = 0.15f;
        [Range(0f, 1f)] public float ActiveRefillMultiplier = 0.5f;
    }
}
