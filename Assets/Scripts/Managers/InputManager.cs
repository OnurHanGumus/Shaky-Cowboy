using System;
using System.Collections.Generic;
using Data.UnityObject;
using Data.ValueObject;
using Signals;
using UnityEngine;
using UnityEngine.EventSystems;
using Enums;
using Zenject;

namespace Managers
{
    public class InputManager : MonoBehaviour
    {
        #region Self Variables
        #region Inject Variables
        [Inject] private InputSignals InputSignals { get; set; }
        [Inject] private CoreGameSignals CoreGameSignals { get; set; }
        #endregion
        #region Public Variables

        [Header("Data")] public InputData Data;

        #endregion

        #region Serialized Variables

        //[SerializeField] FloatingJoystick joystick; //SimpleJoystick paketi eklenmeli


        #endregion

        #region Private Variables

        private EventSystem _eventSystem;
        private PointerEventData _pointer;
        private readonly List<RaycastResult> _hits = new List<RaycastResult>();
        #endregion

        #endregion


        private void Awake()
        {
            Data = GetInputData();
        }

        private InputData GetInputData() => Resources.Load<CD_Input>("Data/CD_Input").Data;


        #region Event Subscriptions

        private void OnEnable()
        {
            SubscribeEvents();
        }

        private void SubscribeEvents()
        {
            CoreGameSignals.onReset += OnReset;
        }

        private void UnsubscribeEvents()
        {
            CoreGameSignals.onReset -= OnReset;
        }

        private void OnDisable()
        {
            UnsubscribeEvents();
        }

        #endregion

        private void Update()
        {
            bool pressed = Input.GetMouseButtonDown(0);
            bool released = Input.GetMouseButtonUp(0);
            if ((!pressed && !released) || IsPointerOverUIElement())
            {
                return;
            }
            if (pressed)
            {
                InputSignals.onClicked?.Invoke();
            }

            if (released)
            {
                InputSignals.onInputReleased?.Invoke();
            }

        }

        private bool IsPointerOverUIElement()
        {
            var current = EventSystem.current;
            if (current == null)
            {
                return false;
            }
            if (_eventSystem != current)
            {
                _eventSystem = current;
                _pointer = new PointerEventData(current);
            }

            _pointer.Reset();
            _pointer.position = Input.mousePosition;
            current.RaycastAll(_pointer, _hits);
            bool overUI = _hits.Count > 0;
            _hits.Clear();
            return overUI;
        }

        private void OnReset()
        {

        }
    }
}
