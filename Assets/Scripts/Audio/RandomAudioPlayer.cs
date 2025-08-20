using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Buddyco
{
    [RequireComponent(typeof(AudioSource))]
    public class RandomAudioPlayer : MonoBehaviour
    {
        [Serializable]
        public class SoundBank
        {
            public string name;
            public AudioClip[] clips;
        }

        public bool randomizePitch = true;
        private float originalPitch;
        public float pitchRandomRange = 0.2f;
        public float playDelay = 0;
        public SoundBank defaultBank = new SoundBank();

        [HideInInspector]
        public bool playing;
        [HideInInspector]
        public bool canPlay;

        protected AudioSource m_Audiosource;

        public AudioSource audioSource { get { return m_Audiosource; } }
        public AudioClip clip { get; private set; }

        void Awake()
        {
            m_Audiosource = this.GetComponent<AudioSource>();
            originalPitch = m_Audiosource.pitch;
        }

        public void PlayRandomClip()
        {
            clip = InternalPlayRandomClip();
        }

        public void AudioStop()
        {
            if (audioSource != null && audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }

        AudioClip InternalPlayRandomClip()
        {
            if (defaultBank.clips == null || defaultBank.clips.Length == 0)
                return null;

            var clip = defaultBank.clips[Random.Range(0, defaultBank.clips.Length)];
            if (clip == null)
                return null;

            m_Audiosource.pitch = randomizePitch ? Random.Range(1.0f - pitchRandomRange, 1.0f + pitchRandomRange) : originalPitch;
            m_Audiosource.clip = clip;
            m_Audiosource.PlayDelayed(playDelay);

            return clip;
        }
    }
}
