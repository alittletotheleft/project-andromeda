using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Mixer Configuration")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Exposed Parameter Names")]
    [SerializeField] private string masterParam = "MasterVolume";
    [SerializeField] private string musicParam  = "MusicVolume";
    [SerializeField] private string sfxParam    = "SFXVolume";
    [SerializeField] private string voiceParam    = "VoiceVolume";

    private const string MasterPrefKey = "Pref_MasterVolume";
    private const string MusicPrefKey  = "Pref_MusicVolume";
    private const string SFXPrefKey    = "Pref_SFXVolume";
    private const string VoicePrefKey    = "Pref_VoiceVolume";

    public float MasterVolume { get; private set; }
    public float MusicVolume { get; private set; }
    public float SFXVolume { get; private set; }
    public float VoiceVolume { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        // Optional: keep across scene loads if AudioManager is in core scene
        // DontDestroyOnLoad(gameObject);

        LoadSavedVolumes();
    }

    private void LoadSavedVolumes()
    {
        MasterVolume = PlayerPrefs.GetFloat(MasterPrefKey, 0.75f);
        MusicVolume  = PlayerPrefs.GetFloat(MusicPrefKey,  0.75f);
        SFXVolume    = PlayerPrefs.GetFloat(SFXPrefKey,    0.75f);
        VoiceVolume    = PlayerPrefs.GetFloat(VoicePrefKey,    0.75f);

        ApplyVolume(masterParam, MasterVolume);
        ApplyVolume(musicParam,  MusicVolume);
        ApplyVolume(sfxParam,    SFXVolume);
        ApplyVolume(voiceParam,  VoiceVolume);
    }

    public void SetMasterVolume(float linearValue)
    {
        MasterVolume = Mathf.Clamp01(linearValue);
        ApplyVolume(masterParam, MasterVolume);
        PlayerPrefs.SetFloat(MasterPrefKey, MasterVolume);
    }

    public void SetMusicVolume(float linearValue)
    {
        MusicVolume = Mathf.Clamp01(linearValue);
        ApplyVolume(musicParam, MusicVolume);
        PlayerPrefs.SetFloat(MusicPrefKey, MusicVolume);
    }

    public void SetSFXVolume(float linearValue)
    {
        SFXVolume = Mathf.Clamp01(linearValue);
        ApplyVolume(sfxParam, SFXVolume);
        PlayerPrefs.SetFloat(SFXPrefKey, SFXVolume);
    }
    
    public void SetVoiceVolume(float linearValue)
    {
        VoiceVolume = Mathf.Clamp01(linearValue);
        ApplyVolume(voiceParam, VoiceVolume);
        PlayerPrefs.SetFloat(VoicePrefKey, VoiceVolume);
    }

    private void ApplyVolume(string paramName, float linearValue)
    {
        if (audioMixer == null) return;

        // Convert linear 0.0001 - 1.0 to -80dB - 0dB
        // Using 0.0001f prevents Log10(0) which is -Infinity
        float dB = (linearValue > 0.0001f) ? Mathf.Log10(linearValue) * 20f : -80f;
        audioMixer.SetFloat(paramName, dB);
    }
}