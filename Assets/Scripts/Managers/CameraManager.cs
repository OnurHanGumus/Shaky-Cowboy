using Cinemachine;
using Enums;
using Signals;
using UnityEngine;
using Zenject;

namespace Managers
{
    public class CameraManager : MonoBehaviour
    {
        #region Self Variables
        #region Inject Variables
        [Inject] CoreGameSignals CoreGameSignals { get; set; }
        [Inject] LevelSignals LevelSignals { get; set; }
        [Inject] PlayerSignals PlayerSignals { get; set; }
        #endregion
        #region Public Variables

        public CameraStatesEnum CameraStateController
        {
            get => _cameraStateValue;
            set
            {
                _cameraStateValue = value;
                SetCameraStates();
            }
        }

        #endregion
        #region Serialized Variables
        [SerializeField] private CinemachineVirtualCamera deadCam;
        #endregion

        #region Private Variables

        private CameraStatesEnum _cameraStateValue = CameraStatesEnum.Initial;
        private Animator _camAnimator;
        private CinemachineBrain _brain;
        private bool _originalIgnoreTime;
        private float _kickTime = -1f;
        private float _finishTime = -1f;

        #endregion

        #endregion

        private void Awake()
        {
            GetReferences();
        }

        private void GetReferences()
        {
            _camAnimator = GetComponent<Animator>();
            _brain = Camera.main.GetComponent<CinemachineBrain>();
            _originalIgnoreTime = _brain.m_IgnoreTimeScale;
        }

        #region Event Subscriptions
        private void OnEnable()
        {
            SubscribeEvents();
        }

        private void SubscribeEvents()
        {
            CoreGameSignals.onPlay += OnPlay;
            CoreGameSignals.onRestart += OnReset;
            CoreGameSignals.onStorePanelClicked += Store;
            CoreGameSignals.onStorePanelClosed += StoreClosed;
            LevelSignals.onLastEnemyDied += OnLastEnemyDie;
            PlayerSignals.onShoot += Kick;
            CinemachineCore.CameraUpdatedEvent.AddListener(ApplyImpulse);
        }

        private void UnsubscribeEvents()
        {
            CoreGameSignals.onPlay -= OnPlay;
            CoreGameSignals.onRestart -= OnReset;
            CoreGameSignals.onStorePanelClicked -= Store;
            CoreGameSignals.onStorePanelClosed -= StoreClosed;
            LevelSignals.onLastEnemyDied -= OnLastEnemyDie;
            PlayerSignals.onShoot -= Kick;
            CinemachineCore.CameraUpdatedEvent.RemoveListener(ApplyImpulse);
            if (_brain) _brain.m_IgnoreTimeScale = _originalIgnoreTime;
        }

        private void OnDisable()
        {
            UnsubscribeEvents();
        }

        #endregion
        private void Kick() => _kickTime = Time.unscaledTime;

        // Apply after Cinemachine computes the base pose so offsets never accumulate.
        private void ApplyImpulse(CinemachineBrain brain)
        {
            if (brain != _brain) return;
            var cam = brain.OutputCamera;
            float kick = (Time.unscaledTime - _kickTime) / 0.14f;
            if (kick < 1f)
            {
                float pulse = Mathf.Sin(2f * Mathf.PI * kick) * (1f - kick);
                cam.transform.localRotation *= Quaternion.Euler(-0.42f * pulse, 0.18f * pulse, 0f);
            }
            float finish = (Time.unscaledTime - _finishTime) / 0.72f;
            if (finish < 1f)
                cam.fieldOfView -= 6f * Mathf.Sin(Mathf.PI * finish);
        }

        private void SetCameraStates()
        {
            _camAnimator.Play(CameraStateController.ToString());
        }

        private void OnPlay()
        {
            CameraStateController = CameraStatesEnum.Play;
        }

        private void OnLastEnemyDie(Transform diedEnemy)
        {
            _finishTime = Time.unscaledTime;
            _brain.m_IgnoreTimeScale = true;
            deadCam.Follow = diedEnemy;
            CameraStateController = CameraStatesEnum.Dead;
        }

        private void OnReset()
        {
            _kickTime = _finishTime = -1f;
            _brain.m_IgnoreTimeScale = _originalIgnoreTime;
            CameraStateController = CameraStatesEnum.Initial;
        }

        private void Store()
        {
            CameraStateController = CameraStatesEnum.Store;
        }

        private void StoreClosed()
        {
            CameraStateController = CameraStatesEnum.Initial;
        }
    }
}
