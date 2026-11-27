using System;
using System.IO;
using System.Runtime.InteropServices;
using AOT;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Video;

namespace AbyssTogether.View
{
    public class IntroVideoScreen : MonoBehaviour
    {
        private const string IntroFileName = "intro.mp4";

        [SerializeField] private VideoPlayer introPlayer;
        [SerializeField] private TMP_Text startPrompt;

        public event Action Finished;

        private bool isStarted = false;
        private bool isFinished = false;
        private int startFrame;

#if UNITY_WEBGL && !UNITY_EDITOR
        private static IntroVideoScreen instance;

        [DllImport("__Internal")]
        private static extern void RegisterFirstInput(Action callback);

        [MonoPInvokeCallback(typeof(Action))]
        private static void OnFirstInput()
        {
            instance.StartIntro();
        }
#endif

        public void Initialize()
        {
            introPlayer.prepareCompleted += _ => TryPlay();
            introPlayer.loopPointReached += _ => Finish();
            introPlayer.errorReceived += (_, message) => SkipBroken(message);
        }
        public void Play()
        {
            introPlayer.url = Path.Combine(Application.streamingAssetsPath, IntroFileName);
            introPlayer.Prepare();

    #if UNITY_WEBGL && !UNITY_EDITOR
            instance = this;
            startPrompt.gameObject.SetActive(true);
            startPrompt.DOFade(0.2f, 0.8f).SetLoops(-1, LoopType.Yoyo);
            RegisterFirstInput(OnFirstInput);
    #else
            StartIntro();
    #endif
        }
        void Update() => SkipOnInput();

        private void SkipOnInput()
        {
            if (!introPlayer.isPlaying) return;
            if (Time.frameCount <= startFrame + 1) return;
            if (!Input.anyKeyDown) return;  // also true for mouse buttons
            Finish();
        }

        private void StartIntro()
        {
            isStarted = true;
            startFrame = Time.frameCount;
            HideStartPrompt();
            TryPlay();
        }
        private void TryPlay()
        {
            if (isStarted && introPlayer.isPrepared)
                introPlayer.Play();
        }
        private void HideStartPrompt()
        {
            startPrompt.DOKill();
            startPrompt.gameObject.SetActive(false);
        }
        private void SkipBroken(string message)
        {
            Debug.LogWarning($"Intro video failed, skipping it: {message}");
            Finish();
        }

        private void Finish()
        {
            if (isFinished) return;

            isFinished = true;
            HideStartPrompt();
            introPlayer.gameObject.SetActive(false);
            Finished?.Invoke();
        }
    }
}
