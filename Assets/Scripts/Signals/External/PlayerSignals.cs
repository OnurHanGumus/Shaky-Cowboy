using Components.Enemies;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using Enums;

namespace Signals
{
    [UsedImplicitly]
    public class PlayerSignals
    {
        public UnityAction<Vector3> onPlayerMove;
        public UnityAction<IAttackable> onEnemyShooted;
        public UnityAction onShoot;
        public UnityAction<int> onHeadshot;
        // Remaining rounds, cylinder capacity, reload duration in game seconds.
        public UnityAction<int, int, float> onAmmoChanged;
        public UnityAction<float, StickmanBodyPartEnums> onHitted = delegate { };
        public UnityAction<StickmanBodyPartEnums> onDie = delegate { };
        public UnityAction onReload;
        public UnityAction onReloaded;

    }
}
