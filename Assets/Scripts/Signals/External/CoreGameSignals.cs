using System;
using UnityEngine;
using UnityEngine.Events;

public class CoreGameSignals
{
    public UnityAction onLevelInitialize = delegate { };
    public UnityAction onClearActiveLevel = delegate { };
    public UnityAction onLevelFailed = delegate { };
    public UnityAction onLevelSuccessful = delegate { };
    public UnityAction onNextLevel = delegate { };
    public UnityAction onRestart = delegate { };
    public UnityAction onPlay = delegate { };
    public UnityAction onReset = delegate { };
    public UnityAction onStorePanelClicked = delegate { };
    public UnityAction onStorePanelClosed = delegate { };
    public UnityAction<UpgradeEnums,int> onUpgradePurchased = delegate { };
    public UnityAction<UpgradeEnums> onUpgradePurchasedEnded = delegate { };
    public UnityAction onBulletTimeActivated = delegate { };
    public UnityAction onBulletTimeAnimationCompleted = delegate { };
    public UnityAction<FocusState> onBulletTimeFocusChanged = delegate { };
    public Func<bool> isBulletTimeActivated = delegate { return false; };
    public readonly struct FocusState
    {
        public readonly float Fill;
        public readonly float Threshold;
        public readonly bool IsActive;
        public readonly bool CanActivate;
        public readonly bool Refilled;

        public FocusState(float fill, float threshold, bool isActive, bool canActivate, bool refilled)
        {
            Fill = fill;
            Threshold = threshold;
            IsActive = isActive;
            CanActivate = canActivate;
            Refilled = refilled;
        }
    }
    public readonly struct InputUpdate
    {
        public readonly Vector3 TerrainPos;

        public InputUpdate(Vector3 terrainPos)
        {
            TerrainPos = terrainPos;
        }
    }
}