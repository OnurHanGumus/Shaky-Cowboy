using Controllers;
using Enums;
using Signals;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Managers
{
    public class AudioManager : MonoBehaviour
    {
        #region Self Variables
        #region Injected Variables
        [Inject] private AudioSignals AudioSignals { get; set; }
        [Inject] private PlayerSignals PlayerSignals { get; set; }
        private AudioClip _headshot;
        #endregion

        #region Serialized Variables
        [SerializeField] private List<AudioSource> sources;
        [SerializeField] private List<AudioClip> sounds;

        #endregion

        #endregion

        #region Event Subscriptions

        private void OnEnable()
        {
            _headshot = Resources.Load<AudioClip>("Headshot");
            SubscribeEvents();
        }

        private void SubscribeEvents()
        {
            AudioSignals.onPlaySound += OnPlaySound;
            PlayerSignals.onHeadshot += PlayHeadshot;
        }

        private void UnsubscribeEvents()
        {
            AudioSignals.onPlaySound -= OnPlaySound;
            PlayerSignals.onHeadshot -= PlayHeadshot;
        }

        private void OnDisable()
        {
            UnsubscribeEvents();
        }

        #endregion

        private void PlayHeadshot(int bonus)
        {
            // Layer the metallic accent over the impact even during overlapping gunfire.
            if (_headshot && sources.Count > 0) sources[0].PlayOneShot(_headshot, 0.8f);
        }

        private void OnPlaySound(AudioSoundEnums id)
        {
            foreach (var i in sources)
            {
                if (i.isPlaying)
                {
                    continue;
                }
                else
                {
                    i.PlayOneShot(sounds[(int)id]);
                    break;
                }
            }
        }
        public void ButtonClickSound()
        {
            OnPlaySound(AudioSoundEnums.Click);
        }
    }
}
