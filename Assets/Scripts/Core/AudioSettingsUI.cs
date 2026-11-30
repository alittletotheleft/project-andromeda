using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    [Header("Sliders")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider voiceSlider;

    private void Start()
    {
        InitializeSliders();
    }

    private void OnEnable()
    {
        InitializeSliders();
    }

    private void InitializeSliders()
    {
        if (AudioManager.Instance == null) return;

        // Configure Master Slider
        if (masterSlider != null)
        {
            masterSlider.minValue = 0.0001f;
            masterSlider.maxValue = 1f;
            masterSlider.value = AudioManager.Instance.MasterVolume;
            masterSlider.onValueChanged.RemoveListener(OnMasterSliderChanged);
            masterSlider.onValueChanged.AddListener(OnMasterSliderChanged);
        }

        // Configure Music Slider
        if (musicSlider != null)
        {
            musicSlider.minValue = 0.0001f;
            musicSlider.maxValue = 1f;
            musicSlider.value = AudioManager.Instance.MusicVolume;
            musicSlider.onValueChanged.RemoveListener(OnMusicSliderChanged);
            musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);
        }

        // Configure SFX Slider
        if (sfxSlider != null)
        {
            sfxSlider.minValue = 0.0001f;
            sfxSlider.maxValue = 1f;
            sfxSlider.value = AudioManager.Instance.SFXVolume;
            sfxSlider.onValueChanged.RemoveListener(OnSFXSliderChanged);
            sfxSlider.onValueChanged.AddListener(OnSFXSliderChanged);
        }
        
        // Configure Voice Slider
        if (voiceSlider != null)
        {
            voiceSlider.minValue = 0.0001f;
            voiceSlider.maxValue = 1f;
            voiceSlider.value = AudioManager.Instance.VoiceVolume;
            voiceSlider.onValueChanged.RemoveListener(OnVoiceSliderChanged);
            voiceSlider.onValueChanged.AddListener(OnVoiceSliderChanged);
        }
    }

    private void OnMasterSliderChanged(float val)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetMasterVolume(val);
    }

    private void OnMusicSliderChanged(float val)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetMusicVolume(val);
    }

    private void OnSFXSliderChanged(float val)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSFXVolume(val);
    }
    
    private void OnVoiceSliderChanged(float val)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetVoiceVolume(val);
    }
}