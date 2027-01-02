using Controllers;
using Enums;
using Signals;
using UnityEngine;
using Data.UnityObject;
using Data.ValueObject;
using Zenject;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using System;
using TMPro;

namespace Managers
{
    public class UIManager : MonoBehaviour
    {
        #region Self Variables
        #region Injected Variables
        [Inject] private CoreGameSignals _coreGameSignals { get; set; }
        [Inject] private UISignals _uISignals { get; set; }
        [Inject] private BountyService _bounties { get; set; }
        [Inject] private AudioSignals _audio { get; set; }
        [Inject] private IHaptic _haptic { get; set; }
        private BountyBoard _board;
        #endregion
        #region Public Variables
        #region Array struct
        public Dictionary<ScoreTypeEnums, TextMeshProUGUI> TextDictionary;

        [Serializable]
        public struct TextObjects
        {
            public ScoreTypeEnums ScoreType;
            public TextMeshProUGUI Text;
        }
        [SerializeField] TextObjects[] textInspectorDictionary;
        #endregion
        #endregion
        #region Serialized Variables

        [SerializeField] private UIPanelActivenessController uiPanelController;
        [SerializeField] private LevelPanelController levelPanelController;

        #endregion
        #region Private Variables

        private UIData _data;
        private bool _isStorePanelOpened = false;

        #endregion
        #endregion

        #region Event Subscriptions
        private void Awake()
        {
            Init();
        }

        private void Start()
        {
            _board = GetComponent<BountyBoard>();
            _board.Setup(this, _bounties, _coreGameSignals, _uISignals, _audio, _haptic);
        }

        private void Init()
        {
            _data = GetData();
            TextDictionary = new Dictionary<ScoreTypeEnums, TextMeshProUGUI>();
            foreach (var i in textInspectorDictionary)
            {
                TextDictionary.Add(i.ScoreType, i.Text);
            }
        }

        private UIData GetData() => Resources.Load<CD_UI>("Data/CD_UI").Data;
        private void OnEnable()
        {
            SubscribeEvents();
        }

        private void SubscribeEvents()
        {
            _uISignals.onOpenPanel += OnOpenPanel;
            _uISignals.onClosePanel += OnClosePanel;
            _coreGameSignals.onPlay += OnPlay;
            _coreGameSignals.onLevelFailed += OnLevelFailed;
            _coreGameSignals.onLevelSuccessful += OnLevelSuccessful;
            _coreGameSignals.onLevelSuccessful += levelPanelController.OnLevelSuccessful;
            _coreGameSignals.onRestart += levelPanelController.OnRestartLevel;
        }

        private void UnsubscribeEvents()
        {
            _uISignals.onOpenPanel -= OnOpenPanel;
            _uISignals.onClosePanel -= OnClosePanel;
            _coreGameSignals.onPlay -= OnPlay;
            _coreGameSignals.onLevelFailed -= OnLevelFailed;
            _coreGameSignals.onLevelSuccessful -= OnLevelSuccessful;
            _coreGameSignals.onLevelSuccessful -= levelPanelController.OnLevelSuccessful;
            _coreGameSignals.onRestart -= levelPanelController.OnRestartLevel;
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            UnsubscribeEvents();
        }

        #endregion

        private void OnOpenPanel(UIPanels panelParam)
        {
            uiPanelController.OpenMenu(panelParam);
        }

        private void OnClosePanel(UIPanels panelParam)
        {
            uiPanelController.CloseMenu(panelParam);
        }

        private void OnPlay()
        {
            _uISignals.onClosePanel?.Invoke(UIPanels.StartPanel);
            _uISignals.onOpenPanel?.Invoke(UIPanels.LevelPanel);
        }

        private void OnLevelFailed()
        {
            _uISignals.onClosePanel?.Invoke(UIPanels.LevelPanel);
            if (_bounties.InHunt) _board.Finish(false);
            else _uISignals.onOpenPanel(UIPanels.FailPanel);
            //gameOverPanelController.ShowThePanel();
        }

        private void OnLevelSuccessful()
        {
            _uISignals.onClosePanel?.Invoke(UIPanels.LevelPanel);
            if (_bounties.InHunt) _board.Finish(true);
            else
            {
                _uISignals.onOpenPanel(UIPanels.WinPanel);
                StartCoroutine(PlayCampaignWinHaptic());
            }
        }

        private IEnumerator PlayCampaignWinHaptic()
        {
            yield return new WaitForSecondsRealtime(0.5f);
            _haptic.CheckBeforePlay(HapticEnums.CampaignWin);
        }

        internal bool InTown => uiPanelController.Panel(UIPanels.StartPanel).GetComponent<CanvasGroup>().blocksRaycasts
            && !uiPanelController.Panel(UIPanels.StorePanel).GetComponent<CanvasGroup>().blocksRaycasts
            && !uiPanelController.Panel(UIPanels.OptionsPanel).GetComponent<CanvasGroup>().blocksRaycasts
            && !uiPanelController.Panel(UIPanels.SourcesPanel).GetComponent<CanvasGroup>().blocksRaycasts;

        public void Play()
        {
            _haptic.CheckBeforePlay(HapticEnums.Click);
            _coreGameSignals.onPlay?.Invoke();
            _uISignals.onClosePanel?.Invoke(UIPanels.StorePanel);
            _uISignals.onClosePanel?.Invoke(UIPanels.StartPanel);
        }

        public void NextLevel()
        {
            StopAllCoroutines();
            _haptic.CheckBeforePlay(HapticEnums.Click);
            _coreGameSignals.onNextLevel?.Invoke();
            _uISignals.onClosePanel?.Invoke(UIPanels.WinPanel);
            _uISignals.onOpenPanel?.Invoke(UIPanels.StartPanel);
        }

        public void RestartLevel()
        {
            StopAllCoroutines();
            _haptic.CheckBeforePlay(HapticEnums.Click);
            if (_bounties.InHunt)
            {
                _board.RestartHunt();
                return;
            }
            _coreGameSignals.onRestart?.Invoke();
            _uISignals.onClosePanel?.Invoke(UIPanels.FailPanel);
            _uISignals.onClosePanel?.Invoke(UIPanels.LevelPanel);
            _uISignals.onOpenPanel?.Invoke(UIPanels.StartPanel);

        }

        public void HighScoreButton()
        {
            _haptic.CheckBeforePlay(HapticEnums.Click);
            _uISignals.onClosePanel?.Invoke(UIPanels.StartPanel);
        }

        public void BulletTimeButton()
        {
            _coreGameSignals.onBulletTimeActivated?.Invoke();
        }

        public void OptionsButton()
        {
            _haptic.CheckBeforePlay(HapticEnums.Click);
            _uISignals.onOpenPanel?.Invoke(UIPanels.OptionsPanel);
            //Debug.Log("Clicked");
        }

        public void StoreButton()
        {
            _haptic.CheckBeforePlay(HapticEnums.Click);
            if (!_isStorePanelOpened)
            {
                _uISignals.onOpenPanel?.Invoke(UIPanels.StorePanel);
            }
            else
            {
                _uISignals.onClosePanel?.Invoke(UIPanels.StorePanel);
            }
            _isStorePanelOpened = !_isStorePanelOpened;

        }
    }
}
