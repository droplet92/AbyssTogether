using System.Collections;
using System.Collections.Generic;
using AbyssTogether.Keys;
using UnityEngine;

namespace AbyssTogether.Progress
{
    public class AudioService : MonoBehaviour
    {
        public const float FadeSeconds = 1f;

        public static AudioService Instance { get; private set; }

        [SerializeField] private AudioSource openingBGM;
        [SerializeField] private AudioSource battleBGM;
        [SerializeField] private AudioSource nonBattleBGM;
        [SerializeField] private AudioSource clickSound;
        [SerializeField] private AudioSource focusSound;

        private Dictionary<MusicKey, AudioSource> music;

        public void Register()
        {
            if (Instance != null) throw new System.InvalidOperationException("AudioService is already registered.");
            Instance = this;
            DontDestroyOnLoad(gameObject);

            music = new Dictionary<MusicKey, AudioSource>()
            {
                { MusicKey.Opening,     openingBGM },
                { MusicKey.Battle,      battleBGM },
                { MusicKey.NonBattle,   nonBattleBGM },
            };
        }

        public void StartLoops()
        {
            battleBGM.Play();
            nonBattleBGM.Play();
        }

        public void PlayFromStart(MusicKey key)
        {
            music[key].volume = 1f;
            music[key].Play();
        }
        public void CrossFade(MusicKey from, MusicKey to) => StartCoroutine(CrossFade(music[from], music[to]));
        public void StopAll()
        {
            openingBGM.Stop();
            battleBGM.volume = 0f;
            nonBattleBGM.volume = 0f;
        }

        public void Play(SoundKey sound)
        {
            switch (sound)
            {
                case SoundKey.Click: clickSound.Play(); break;
                case SoundKey.Focus: focusSound.Play(); break;
                default: Debug.LogError($"No sound for {sound}"); break;
            }
        }

        private IEnumerator CrossFade(AudioSource fadeOutSource, AudioSource fadeInSource)
        {
            const float duration = FadeSeconds;
            var elapsedTime = 0f;
            var fadeInStart = fadeInSource.volume;
            var fadeOutStart = fadeOutSource.volume;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                var t = elapsedTime / duration;

                fadeInSource.volume = Mathf.Lerp(fadeInStart, 1f, t);
                fadeOutSource.volume = Mathf.Lerp(fadeOutStart, 0f, t);
                yield return null;
            }
            fadeInSource.volume = 1f;
            fadeOutSource.volume = 0f;
        }
    }
}
