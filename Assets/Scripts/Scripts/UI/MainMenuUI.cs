using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DimensionRift.Managers;

namespace DimensionRift.UI
{
    /// <summary>
    /// 메인 메뉴 UI 컨트롤러
    ///
    /// [차원의 균열]
    /// 게임시작
    /// 설정
    /// 게임종료
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        [Header("메인 메뉴")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private Button startButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;

        [Header("설정 패널")]
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Slider bgmVolumeSlider;
        [SerializeField] private Slider sfxVolumeSlider;
        [SerializeField] private Button settingsBackButton;

        private void Start()
        {
            // 메인 메뉴 활성화
            mainMenuPanel?.SetActive(true);
            settingsPanel?.SetActive(false);

            // 제목 설정
            if (titleText != null)
                titleText.text = "차원의 균열";

            // 버튼 이벤트 등록
            startButton?.onClick.AddListener(OnStartClicked);
            settingsButton?.onClick.AddListener(OnSettingsClicked);
            quitButton?.onClick.AddListener(OnQuitClicked);
            settingsBackButton?.onClick.AddListener(OnSettingsBackClicked);

            // 슬라이더 초기값 및 이벤트
            var save = Utils.SaveSystem.Data;
            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.value = save.masterVolume;
                masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
            }
            if (bgmVolumeSlider != null)
            {
                bgmVolumeSlider.value = save.bgmVolume;
                bgmVolumeSlider.onValueChanged.AddListener(OnBGMVolumeChanged);
            }
            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.value = save.sfxVolume;
                sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
            }

            // BGM 재생
            AudioManager.Instance?.PlayMainMenuBGM();
        }

        private void OnStartClicked()
        {
            AudioManager.Instance?.PlayButtonSound();
            GameManager.Instance?.LoadHome();
        }

        private void OnSettingsClicked()
        {
            AudioManager.Instance?.PlayButtonSound();
            mainMenuPanel?.SetActive(false);
            settingsPanel?.SetActive(true);
        }

        private void OnQuitClicked()
        {
            AudioManager.Instance?.PlayButtonSound();
            GameManager.Instance?.QuitGame();
        }

        private void OnSettingsBackClicked()
        {
            AudioManager.Instance?.PlayButtonSound();
            settingsPanel?.SetActive(false);
            mainMenuPanel?.SetActive(true);
        }

        private void OnMasterVolumeChanged(float value) =>
            AudioManager.Instance?.SetMasterVolume(value);

        private void OnBGMVolumeChanged(float value) =>
            AudioManager.Instance?.SetBGMVolume(value);

        private void OnSFXVolumeChanged(float value) =>
            AudioManager.Instance?.SetSFXVolume(value);
    }
}
