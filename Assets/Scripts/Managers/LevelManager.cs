using System;
using Controllers;
using Data.UnityObject;
using Data.ValueObject;
using Enums;
using Signals;
using UnityEngine;
using Zenject;

namespace Managers
{
    public class LevelManager : MonoBehaviour
    {
        #region Self Variables
        #region Injected Variables
        [Inject] private CoreGameSignals CoreGameSignals { get; set; }
        [Inject] private PlayerSignals PlayerSignals { get; set; }
        [Inject] private LevelSignals LevelSignals { get; set; }
        [Inject] private SaveGameCommand _saveCommand { get; set; }
        [Inject] private LoadGameDataCommand _loadCommand { get; set; }
        [Inject] DiContainer Container;
        [Inject] private BountyService Bounties { get; set; }
        [Inject] private PoolSignals Pools { get; set; }
        #endregion
        #region Public Variables


        #endregion

        #region Serialized Variables

        [Space] [SerializeField] private GameObject levelHolder;
        [SerializeField] private ClearActiveLevelCommand levelClearer;

        #endregion

        #region Private Variables

        private const int LevelsPerDesign = 10;

        private int _highestUnlockedLevel;
        private int _currentLevelId;
        private int _levelCount;
        private int _levelDesignCount;

        private int _killedEnemyCount = 0;
        private int _currentLevelEnemyCount;

        private bool _isPlayerDead = false;
        private bool _campaignPlaying;
        #endregion

        #endregion

        private void Awake()
        {
            Init();
        }

        private void Init()
        {
            _levelCount = Resources.LoadAll<GameObject>("Levels").Length;
            _levelDesignCount = Resources.LoadAll<GameObject>("LevelDesign").Length;
            // Existing saves store the highest unlocked level, not the last completed one.
            _highestUnlockedLevel = Mathf.Max(1, _loadCommand.OnLoadGameData<int>(SaveDataEnums.Level));
            _currentLevelId = _highestUnlockedLevel;
        }

        #region Event Subscription
        private void OnEnable()
        {
            SubscribeEvents();
        }

        private void SubscribeEvents()
        {
            CoreGameSignals.onClearActiveLevel += OnClearActiveLevel;
            CoreGameSignals.onNextLevel += OnNextLevel;
            CoreGameSignals.onRestart += OnRestartLevel;
            CoreGameSignals.onPlay += OnPlay;
            LevelSignals.onGetLevelId += OnGetLevelId;
            LevelSignals.onGetCurrentModdedLevel += OnGetLevelId;
            LevelSignals.onEnemyArrived += OnEnemyArrived;
            LevelSignals.onEnemyDied += OnEnemyDie;
            LevelSignals.onGetLevelHolder += OnGetLevelHolder;
            LevelSignals.onPreviousLevelOpened += OnPreviousLevelOpened;

            PlayerSignals.onDie += OnPlayerDie;
        }

        private void UnsubscribeEvents()
        {
            CoreGameSignals.onClearActiveLevel -= OnClearActiveLevel;
            CoreGameSignals.onNextLevel -= OnNextLevel;
            CoreGameSignals.onRestart -= OnRestartLevel;
            CoreGameSignals.onPlay -= OnPlay;
            LevelSignals.onGetLevelId -= OnGetLevelId;
            LevelSignals.onGetCurrentModdedLevel -= OnGetLevelId;
            LevelSignals.onEnemyArrived -= OnEnemyArrived;
            LevelSignals.onEnemyDied -= OnEnemyDie;
            LevelSignals.onGetLevelHolder -= OnGetLevelHolder;
            LevelSignals.onPreviousLevelOpened -= OnPreviousLevelOpened;


            PlayerSignals.onDie -= OnPlayerDie;
        }

        private void OnDisable()
        {
            UnsubscribeEvents();
        }

        #endregion
        private void Start()
        {
            OnInitializeLevel();
        }

        private void OnNextLevel()
        {
            _currentLevelId = _highestUnlockedLevel;
            CoreGameSignals.onRestart?.Invoke();
        }

        private void OnPreviousLevelOpened(int levelId)
        {
            _currentLevelId = levelId;
            CoreGameSignals.onRestart?.Invoke();
        }

        private void OnPlay()
        {
            _campaignPlaying = !Bounties.InHunt;
            if (_campaignPlaying) Bounties.CampaignStarted();
        }

        private void OnRestartLevel()
        {
            _campaignPlaying = false;
            CoreGameSignals.onClearActiveLevel?.Invoke();
            CoreGameSignals.onReset?.Invoke();
            _killedEnemyCount = 0;
            _currentLevelEnemyCount = 0;
            _isPlayerDead = false;
            CoreGameSignals.onLevelInitialize?.Invoke();
            OnInitializeLevel();

        }

        private int OnGetLevelId()
        {
            // Keep progress across loops, but prefab and enemy data IDs are one-based.
            return (_currentLevelId - 1) % _levelCount + 1;
        }

        private int GetLevelDesignId()
        {
            return ((OnGetLevelId() - 1) / LevelsPerDesign) % _levelDesignCount + 1;
        }

        private void OnInitializeLevel()
        {
            // A single, unobstructed duelist. Never replace the selected campaign ID.
            int layout = Bounties.InHunt ? 1 : OnGetLevelId();
            int design = Bounties.InHunt ? (Bounties.Active.Location - 1) % _levelDesignCount + 1 : GetLevelDesignId();
            GameObject level = Container.InstantiatePrefabResource("Levels/" + layout);
            level.transform.parent = levelHolder.transform;
            level.transform.localPosition = Vector3.zero;
            GameObject levelDesign = Container.InstantiatePrefabResource("LevelDesign/" + design);
            levelDesign.transform.parent = levelHolder.transform;
            levelDesign.transform.localPosition = Vector3.zero;
            if (Bounties.InHunt)
            {
                var actor = level.GetComponentInChildren<EnemyManager>();
                actor.gameObject.AddComponent<BountyBoss>().Setup(Bounties.Active, CoreGameSignals, PlayerSignals, Pools);
            }
            else if (Bounties.Unlocked)
            {
                Bounties.Refresh();
                foreach (var actor in level.GetComponentsInChildren<EnemyManager>())
                    actor.gameObject.AddComponent<GangOutfit>().Setup(Bounties);
            }
            LevelSignals.onLevelLoaded?.Invoke(level);

        }

        private void OnClearActiveLevel()
        {
            levelClearer.ClearActiveLevel(levelHolder.transform);
        }

        private void OnEnemyArrived()
        {
            ++_currentLevelEnemyCount;
        }

        private void OnEnemyDie(Transform diedEnemy)
        {
            if (_isPlayerDead)
            {
                return;
            }

            // Credit the death itself, including the first enemy of a failed two-enemy duel.
            if (_campaignPlaying) Bounties.RecordKill();
            ++_killedEnemyCount;
            if (_killedEnemyCount == _currentLevelEnemyCount)
            {
                _campaignPlaying = false;
                if (Bounties.InHunt)
                    Bounties.Complete(diedEnemy.GetComponent<BountyBoss>().ObjectiveMet);
                else if (_currentLevelId == _highestUnlockedLevel)
                {
                    _highestUnlockedLevel++;
                    _saveCommand.OnSaveData(SaveDataEnums.Level, _highestUnlockedLevel);
                    Bounties.CampaignUnlocked(_highestUnlockedLevel);
                }

                CoreGameSignals.onLevelSuccessful?.Invoke();
                LevelSignals.onLastEnemyDied?.Invoke(diedEnemy);
            }
        }

        private void OnPlayerDie(StickmanBodyPartEnums bodyPart)
        {
            _isPlayerDead = true;
        }

        private Transform OnGetLevelHolder()
        {
            return levelHolder.transform;
        }
    }
}
