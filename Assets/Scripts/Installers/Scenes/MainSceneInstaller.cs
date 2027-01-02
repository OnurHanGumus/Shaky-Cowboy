using Zenject;
using UnityEngine;
using Data.MetaData;
using Signals;
using System;

namespace Installers.Scenes
{
    public class MainSceneInstaller : MonoInstaller<MainSceneInstaller>
    {
        private BulletSettings _bulletSettings;
        private BulletTimeSettings _bulletTimeSettings;
        private TumbleweedSpawnSettings _tumblewoodSpawnSettings;
        private CoreGameSignals _coreGameSignals { get; set; }
        private LevelSignals _levelSignals { get; set; }
        [SerializeField] private EnemyShootDelaySettings _shootDelaySettings;
        [SerializeField] private GameOptions _gameOptions;
        [SerializeField] private PlayerSettings _playerSettings;
        [SerializeField] private PlayerSettings _playerDefaultSettings;
        [SerializeField] private ApprovementPanelSettings _approvementPanelSettings;
        [SerializeField] private HapticSettings _hapticSettings;

        [SerializeField] private UpgradeSettings _upgradeSettings;

        public override void InstallBindings()
        {
            BindComponents();
            BindSettings();
        }

        void BindComponents()
        {
            _coreGameSignals = new CoreGameSignals();
            Container.BindInstance(_coreGameSignals).AsSingle();

            _levelSignals = new LevelSignals();
            Container.BindInstance(_levelSignals).AsSingle();
            Container.BindInstance(_shootDelaySettings).AsSingle();
            Container.BindInstance(_gameOptions).AsSingle();
            Container.BindInstance(_playerSettings).AsTransient();
            Container.BindInstance(_playerDefaultSettings).WithId("PlayerDefaultSettings").AsTransient();
            Container.BindInstance(_approvementPanelSettings).AsSingle();
            Container.BindInstance(_upgradeSettings).AsSingle();
            Container.BindInstance(_hapticSettings).AsSingle();

            Container.Bind<InputSignals>().AsSingle();
            Container.Bind<UISignals>().AsSingle();
            Container.Bind<ScoreSignals>().AsSingle();
            Container.Bind<BountyService>().AsSingle();
            Container.Bind<SaveSignals>().AsSingle();
            Container.Bind<PoolSignals>().AsSingle();
            Container.Bind<AudioSignals>().AsSingle();
            Container.Bind<PlayerSignals>().AsSingle();
            Container.Bind<RevolverSignals>().AsSingle();
            Container.Bind<AdSignals>().AsSingle();

            Container.Bind<GameSaves>().AsSingle();
            Container.Bind<LoadGameDataCommand>().AsSingle();
            Container.Bind<SaveGameCommand>().AsSingle();
            Container.Bind<EnumCastCommand>().AsSingle();
            Container.Bind<ApproveModel>().AsSingle();
            Container.Bind<ApprovementInternalSignals>().AsSingle();

            Container.BindInterfacesAndSelfTo<TumbleweedSpawnManager>().AsSingle();
            Container.BindInterfacesAndSelfTo<HapticManager>().AsSingle();
            Container.BindInterfacesAndSelfTo<AdConsentManager>().AsSingle();

            Container.Bind(typeof(UpgradeControllerBase), typeof(IInitializable)).To<HealthUpgradeController>().AsSingle();
            Container.Bind(typeof(UpgradeControllerBase), typeof(IInitializable)).To<ReloadSpeedUpgradeController>().AsSingle();
            Container.Bind(typeof(UpgradeControllerBase), typeof(IInitializable)).To<MagazineCapacityUpgradeController>().AsSingle();
            Container.Bind(typeof(UpgradeControllerBase), typeof(IInitializable)).To<DamageMultiplierUpgradeController>().AsSingle();
            Container.Bind(typeof(UpgradeControllerBase), typeof(IInitializable)).To<FocusUpgradeController>().AsSingle();
            Container.Bind(typeof(IInitializable), typeof(IApprovement), typeof(IDisposable)).To<ApproveController>().AsSingle();
        }

        private void BindSettings()
        {
            _bulletSettings = Resources.Load<BulletSettings>("Data/MetaData/BulletSettings");
            Container.BindInstance(_bulletSettings).AsSingle();

            _bulletTimeSettings = Resources.Load<BulletTimeSettings>("Data/MetaData/BulletTimeSettings");
            Container.BindInstance(_bulletTimeSettings).AsSingle();

            _tumblewoodSpawnSettings = Resources.Load<TumbleweedSpawnSettings>("Data/MetaData/TumbleweedSpawnSettings");
            Container.BindInstance(_tumblewoodSpawnSettings).AsSingle();
        }
    }
}
