using UnityEngine;
using DimensionRift.Utils;

namespace DimensionRift.Managers
{
    /// <summary>
    /// 오디오 매니저 - BGM, SFX 관리
    /// </summary>
    public class AudioManager : Singleton<AudioManager>
    {
        [Header("오디오 소스")]
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("BGM")]
        [SerializeField] private AudioClip mainMenuBGM;
        [SerializeField] private AudioClip homeBGM;
        [SerializeField] private AudioClip gameBGM;
        [SerializeField] private AudioClip bossBGM;

        [Header("SFX")]
        [SerializeField] private AudioClip hitSound;
        [SerializeField] private AudioClip critSound;
        [SerializeField] private AudioClip deathSound;
        [SerializeField] private AudioClip pickupSound;
        [SerializeField] private AudioClip dashSound;
        [SerializeField] private AudioClip jumpSound;
        [SerializeField] private AudioClip upgradeSound;
        [SerializeField] private AudioClip buttonSound;

        protected override void Awake()
        {
            base.Awake();

            if (bgmSource == null)
            {
                bgmSource = gameObject.AddComponent<AudioSource>();
                bgmSource.loop = true;
                bgmSource.playOnAwake = false;
            }
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.playOnAwake = false;
            }

            ApplyVolumeSettings();
        }

        public void ApplyVolumeSettings()
        {
            var save = SaveSystem.Data;
            bgmSource.volume = save.bgmVolume * save.masterVolume;
            sfxSource.volume = save.sfxVolume * save.masterVolume;
        }

        public void SetMasterVolume(float value)
        {
            SaveSystem.Data.masterVolume = value;
            ApplyVolumeSettings();
            SaveSystem.Save();
        }

        public void SetBGMVolume(float value)
        {
            SaveSystem.Data.bgmVolume = value;
            ApplyVolumeSettings();
            SaveSystem.Save();
        }

        public void SetSFXVolume(float value)
        {
            SaveSystem.Data.sfxVolume = value;
            ApplyVolumeSettings();
            SaveSystem.Save();
        }

        public void PlayBGM(AudioClip clip)
        {
            if (bgmSource.clip == clip && bgmSource.isPlaying) return;
            bgmSource.clip = clip;
            bgmSource.Play();
        }

        public void PlayMainMenuBGM() => PlayBGM(mainMenuBGM);
        public void PlayHomeBGM() => PlayBGM(homeBGM);
        public void PlayGameBGM() => PlayBGM(gameBGM);
        public void PlayBossBGM() => PlayBGM(bossBGM);

        public void PlaySFX(AudioClip clip)
        {
            if (clip != null)
                sfxSource.PlayOneShot(clip);
        }

        public void PlayHitSound() => PlaySFX(hitSound);
        public void PlayCritSound() => PlaySFX(critSound);
        public void PlayDeathSound() => PlaySFX(deathSound);
        public void PlayPickupSound() => PlaySFX(pickupSound);
        public void PlayDashSound() => PlaySFX(dashSound);
        public void PlayJumpSound() => PlaySFX(jumpSound);
        public void PlayUpgradeSound() => PlaySFX(upgradeSound);
        public void PlayButtonSound() => PlaySFX(buttonSound);

        public void StopBGM() => bgmSource.Stop();
    }
}
