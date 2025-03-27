using System;
using DG.Tweening;
using UnityEngine;

namespace _Scripts.Audio
{
    public class AudioList : MonoBehaviour
    {
        private enum SourceType
        {
            Music
        }
        
        public enum Music
        {
            Main
        }

        #region variables
        
        public static AudioList Instance;
        [SerializeField] private AudioSource audioSourceOneShot;
        
        [Header("Music")]
        [SerializeField] private AudioSource musicAudioSource0;
        [SerializeField] private AudioSource musicAudioSource1;
        [SerializeField] private float fadeMusicDuration = 2;
        private bool _playMusicOn1, _notMusicFirstCall;
        private float _targetMusicVolume;
        private AudioSource _currentMusicSource;

        [Header("Global")]
        [SerializeField] private AudioClip mainTheme;
        [SerializeField] [Range(0, 1)] private float mainVolume;

        [Header("UI")]
        public AudioClip uiClick;
        [Range(0, 1)] public float uiClickVolume;

        [Header("Player")]
        public AudioClip flowerThrow;
        [Range(0, 1)] public float flowerThrowVolume;
        public AudioClip plantingBud;
        [Range(0, 1)] public float plantingBudVolume;
        
        #endregion
        
        private void Awake()
        {
            if (Instance != null && Instance != this) Destroy(gameObject);
            else
            {
                Instance = this;
                //DontDestroyOnLoad(gameObject);
            }
        }
        
        public void StartMusic(Music music, bool loop)
        {
            if (_notMusicFirstCall) FadeOut(SourceType.Music);
            else _notMusicFirstCall = true;

            _currentMusicSource = _playMusicOn1? musicAudioSource1 : musicAudioSource0;
            _playMusicOn1 = !_playMusicOn1;
        
            switch (music)
            {
                case Music.Main:
                    _currentMusicSource.clip = mainTheme;
                    _targetMusicVolume = mainVolume;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(music), music, null);
            }
            _currentMusicSource.loop = loop;
            _currentMusicSource.Play();
        
            FadeIn(SourceType.Music);
        }

        public void StopMusic()
        {
            FadeOut(SourceType.Music);
        }

        public void PlayOneShot(AudioClip clip, float volumeScale)
        {
            audioSourceOneShot.PlayOneShot(clip,volumeScale);
        }

        private void FadeIn(SourceType type)
        {
            switch (type)
            {
                case SourceType.Music:
                    _currentMusicSource.DOFade(_targetMusicVolume, fadeMusicDuration);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }

        private void FadeOut(SourceType type)
        {
            switch (type)
            {
                case SourceType.Music:
                    _currentMusicSource.DOFade(0, fadeMusicDuration);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }
    }
}
