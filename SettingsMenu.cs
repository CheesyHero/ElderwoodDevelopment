
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [Header("Display")]
    public TMP_Dropdown displayModeDropdown;
    public TMP_Dropdown resolutionDropdown;
    public Toggle vSyncToggle;
    public TMP_Dropdown frameRateDropdown;

    [Header("Audio")]
    public AudioMixer audioMixer;
    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;

    [Header("Gameplay")]
    public TMP_Dropdown battleSpeedDropdown;
    public TMP_Dropdown dialogueSpeedDropdown;
    public Toggle skipSeenDialogueToggle;

    [Header("Accessibility")]
    public Toggle screenShakeToggle;
    public Toggle reducedFlashingToggle;
    public Toggle slowdownToggle;

    // Available to other gameplay scripts.
    public static float BattleSpeed { get; private set; } = 1f;
    public static float DialogueCharacterDelay { get; private set; } = 0.03f;
    public static bool SkipSeenDialogue { get; private set; }
    public static bool ScreenShakeEnabled { get; private set; } = true;
    public static bool ReducedFlashing { get; private set; }
    public static bool SlowdownOnHitEnabled { get; private set; }

    private readonly List<Resolution> resolutions = new();

    private Resolution nativeResolution;

    private int displayMode;
    private int resolutionIndex;
    private int frameRateIndex;
    private int battleSpeedIndex;
    private int dialogueSpeedIndex;

    private bool vSync;
    private bool skipSeenDialogue;
    private bool screenShake;
    private bool reducedFlashing;
    private bool slowdown;

    private float masterVolume;
    private float musicVolume;
    private float sfxVolume;

    private const string Prefix = "Settings.";

    private void Awake()
    {
        nativeResolution = Screen.currentResolution;

        BuildResolutionList();
        LoadSettings();
        RefreshUI();
        ApplyAllSettings();
    }

    // --------------------------------------------------
    // RESOLUTION
    // --------------------------------------------------

    private void BuildResolutionList()
    {
        resolutions.Clear();
        resolutionDropdown.ClearOptions();

        HashSet<string> seen = new();

        foreach (Resolution resolution in Screen.resolutions)
        {
            string key = $"{resolution.width}x{resolution.height}";
            if (seen.Add(key))
                resolutions.Add(resolution);
        }

        // Include native resolution even if not reported.
        string nativeKey = $"{nativeResolution.width}x{nativeResolution.height}";

        if (seen.Add(nativeKey))
            resolutions.Add(nativeResolution);

        resolutions.Sort((a, b) =>
        {
            int widthCompare = a.width.CompareTo(b.width);
            return widthCompare != 0
                ? widthCompare
                : a.height.CompareTo(b.height);
        });

        List<string> options = new();

        foreach (Resolution resolution in resolutions)
        {
            bool native = resolution.width == nativeResolution.width &&
                          resolution.height == nativeResolution.height;

            options.Add($"{resolution.width} x {resolution.height}" +
                        (native ? " (Native)" : ""));
        }

        resolutionDropdown.AddOptions(options);
    }

    public void SetDisplayMode(int index)
    {
        displayMode = Mathf.Clamp(index, 0, 2);
        ApplyResolution();
        SaveSettings();
    }

    public void SetResolution(int index)
    {
        resolutionIndex = Mathf.Clamp(index, 0, resolutions.Count - 1);
        ApplyResolution();
        SaveSettings();
    }

    private void ApplyResolution()
    {
        FullScreenMode mode = displayMode switch
        {
            0 => FullScreenMode.ExclusiveFullScreen,
            1 => FullScreenMode.FullScreenWindow,
            2 => FullScreenMode.Windowed,
            _ => FullScreenMode.FullScreenWindow
        };

        Resolution resolution = resolutions[resolutionIndex];

        // Borderless always uses the desktop's native resolution.
        // Preserve the selected resolution for the other modes.
        if (mode == FullScreenMode.FullScreenWindow)
            resolution = nativeResolution;

        Screen.SetResolution(resolution.width, resolution.height, mode);
    }

    // --------------------------------------------------
    // VSYNC / FRAME RATE
    // --------------------------------------------------

    public void SetVSync(bool enabled)
    {
        vSync = enabled;
        ApplyFrameRate();
        SaveSettings();
    }

    public void SetFrameRate(int index)
    {
        frameRateIndex = Mathf.Clamp(index, 0, 3);
        ApplyFrameRate();
        SaveSettings();
    }

    private void ApplyFrameRate()
    {
        QualitySettings.vSyncCount = vSync ? 1 : 0;

        Application.targetFrameRate = vSync
            ? -1
            : frameRateIndex switch
            {
                0 => 30,
                1 => 60,
                2 => 120,
                _ => -1
            };

        frameRateDropdown.interactable = !vSync;
    }

    // --------------------------------------------------
    // AUDIO
    // --------------------------------------------------

    public void SetMasterVolume(float value)
    {
        masterVolume = Mathf.Clamp01(value);
        ApplyVolume("MasterVolume", masterVolume);
        SaveSettings();
    }

    public void SetMusicVolume(float value)
    {
        musicVolume = Mathf.Clamp01(value);
        ApplyVolume("MusicVolume", musicVolume);
        SaveSettings();
    }

    public void SetSFXVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
        ApplyVolume("SFXVolume", sfxVolume);
        SaveSettings();
    }

    private void ApplyVolume(string parameter, float value)
    {
        ApplyVolume(audioMixer, parameter, value);
    }

    private static void ApplyVolume(AudioMixer mixer, string parameter, float value)
    {
        value = Mathf.Clamp01(value);

        float decibels = value <= 0f ? -80f : Mathf.Log10(value) * 20f;

        mixer.SetFloat(parameter, decibels);
    }

    private void ApplyAudio()
    {
        ApplyVolume("MasterVolume", masterVolume);
        ApplyVolume("MusicVolume", musicVolume);
        ApplyVolume("SFXVolume", sfxVolume);
    }

    // --------------------------------------------------
    // GAMEPLAY
    // --------------------------------------------------

    public void SetBattleSpeed(int index)
    {
        battleSpeedIndex = Mathf.Clamp(index, 0, 2);

        BattleSpeed = battleSpeedIndex switch
        {
            0 => 1f,
            1 => 1.5f,
            2 => 2f,
            _ => 1f
        };

        SaveSettings();
    }

    public void SetDialogueSpeed(int index)
    {
        dialogueSpeedIndex = Mathf.Clamp(index, 0, 2);

        DialogueCharacterDelay = dialogueSpeedIndex switch
        {
            0 => 0.06f,
            1 => 0.03f,
            2 => 0f,
            _ => 0.03f
        };

        SaveSettings();
    }

    public void SetSkipSeenDialogue(bool enabled)
    {
        skipSeenDialogue = enabled;
        SkipSeenDialogue = enabled;
        SaveSettings();
    }

    // --------------------------------------------------
    // ACCESSIBILITY
    // --------------------------------------------------

    public void SetScreenShake(bool enabled)
    {
        screenShake = enabled;
        ScreenShakeEnabled = enabled;
        SaveSettings();
    }

    public void SetReducedFlashing(bool enabled)
    {
        reducedFlashing = enabled;
        ReducedFlashing = enabled;
        SaveSettings();
    }

    public void SetSlowdownOnHit(bool enabled)
    {
        slowdown = enabled;
        SlowdownOnHitEnabled = enabled;
        SaveSettings();
    }


    // --------------------------------------------------
    // SAVE / LOAD
    // --------------------------------------------------

    public void SaveSettings()
    {
        PlayerPrefs.SetInt(Prefix + "DisplayMode", displayMode);

        Resolution selected = resolutions[resolutionIndex];
        PlayerPrefs.SetInt(Prefix + "ResolutionWidth", selected.width);
        PlayerPrefs.SetInt(Prefix + "ResolutionHeight", selected.height);

        PlayerPrefs.SetInt(Prefix + "VSync", vSync ? 1 : 0);
        PlayerPrefs.SetInt(Prefix + "FrameRate", frameRateIndex);

        PlayerPrefs.SetFloat(Prefix + "Master", masterVolume);
        PlayerPrefs.SetFloat(Prefix + "Music", musicVolume);
        PlayerPrefs.SetFloat(Prefix + "SFX", sfxVolume);

        PlayerPrefs.SetInt(Prefix + "BattleSpeed", battleSpeedIndex);
        PlayerPrefs.SetInt(Prefix + "DialogueSpeed", dialogueSpeedIndex);
        PlayerPrefs.SetInt(Prefix + "SkipSeen", skipSeenDialogue ? 1 : 0);

        PlayerPrefs.SetInt(Prefix + "ScreenShake", screenShake ? 1 : 0);
        PlayerPrefs.SetInt(Prefix + "ReducedFlashing", reducedFlashing ? 1 : 0);
        PlayerPrefs.SetInt(Prefix + "Slowdown", slowdown ? 1 : 0);

        PlayerPrefs.Save();
    }

    public void LoadSettings()
    {
        displayMode = Mathf.Clamp(
            PlayerPrefs.GetInt(Prefix + "DisplayMode", 1), 0, 2);

        int width = PlayerPrefs.GetInt(
            Prefix + "ResolutionWidth", nativeResolution.width);

        int height = PlayerPrefs.GetInt(
            Prefix + "ResolutionHeight", nativeResolution.height);

        // Default to native if the saved resolution is unavailable.
        resolutionIndex = FindResolutionIndex(
            nativeResolution.width, nativeResolution.height);

        for (int i = 0; i < resolutions.Count; i++)
        {
            if (resolutions[i].width == width &&
                resolutions[i].height == height)
            {
                resolutionIndex = i;
                break;
            }
        }

        vSync = PlayerPrefs.GetInt(Prefix + "VSync", 1) == 1;
        frameRateIndex = Mathf.Clamp(
            PlayerPrefs.GetInt(Prefix + "FrameRate", 1), 0, 3);

        masterVolume = Mathf.Clamp01(
            PlayerPrefs.GetFloat(Prefix + "Master", 1f));
        musicVolume = Mathf.Clamp01(
            PlayerPrefs.GetFloat(Prefix + "Music", 1f));
        sfxVolume = Mathf.Clamp01(
            PlayerPrefs.GetFloat(Prefix + "SFX", 1f));

        battleSpeedIndex = Mathf.Clamp(
            PlayerPrefs.GetInt(Prefix + "BattleSpeed", 0), 0, 2);
        dialogueSpeedIndex = Mathf.Clamp(
            PlayerPrefs.GetInt(Prefix + "DialogueSpeed", 1), 0, 2);

        skipSeenDialogue = PlayerPrefs.GetInt(Prefix + "SkipSeen", 0) == 1;
        screenShake = PlayerPrefs.GetInt(Prefix + "ScreenShake", 1) == 1;
        reducedFlashing = PlayerPrefs.GetInt(Prefix + "ReducedFlashing", 0) == 1;
        slowdown = PlayerPrefs.GetInt(Prefix + "Slowdown", 0) == 1;

    }

    private int FindResolutionIndex(int width, int height)
    {
        for (int i = 0; i < resolutions.Count; i++)
        {
            if (resolutions[i].width == width &&
                resolutions[i].height == height)
                return i;
        }

        return 0;
    }

    // --------------------------------------------------
    // APPLY / REFRESH
    // --------------------------------------------------

    public void ApplyAllSettings()
    {
        ApplyResolution();
        ApplyFrameRate();
        ApplyAudio();

        SetBattleSpeed(battleSpeedIndex);
        SetDialogueSpeed(dialogueSpeedIndex);
        SetSkipSeenDialogue(skipSeenDialogue);
        SetScreenShake(screenShake);
        SetReducedFlashing(reducedFlashing);
        SetSlowdownOnHit(slowdown);
    }

    public void RefreshUI()
    {
        displayModeDropdown.SetValueWithoutNotify(displayMode);
        resolutionDropdown.SetValueWithoutNotify(resolutionIndex);
        vSyncToggle.SetIsOnWithoutNotify(vSync);
        frameRateDropdown.SetValueWithoutNotify(frameRateIndex);

        masterVolumeSlider.SetValueWithoutNotify(masterVolume);
        musicVolumeSlider.SetValueWithoutNotify(musicVolume);
        sfxVolumeSlider.SetValueWithoutNotify(sfxVolume);

        battleSpeedDropdown.SetValueWithoutNotify(battleSpeedIndex);
        dialogueSpeedDropdown.SetValueWithoutNotify(dialogueSpeedIndex);
        skipSeenDialogueToggle.SetIsOnWithoutNotify(skipSeenDialogue);

        screenShakeToggle.SetIsOnWithoutNotify(screenShake);
        reducedFlashingToggle.SetIsOnWithoutNotify(reducedFlashing);
        slowdownToggle.SetIsOnWithoutNotify(slowdown);

        frameRateDropdown.interactable = !vSync;
    }

    // --------------------------------------------------
    // RESTORE DEFAULTS
    // --------------------------------------------------

    public void RestoreDefaults()
    {
        displayMode = 1;
        resolutionIndex = FindResolutionIndex(
            nativeResolution.width, nativeResolution.height);

        vSync = true;
        frameRateIndex = 1;

        masterVolume = 1f;
        musicVolume = 1f;
        sfxVolume = 1f;

        battleSpeedIndex = 0;
        dialogueSpeedIndex = 1;
        skipSeenDialogue = false;

        screenShake = true;
        reducedFlashing = false;
        slowdown = true;

        ApplyAllSettings();
        RefreshUI();
        SaveSettings();
    }

    public void SaveQuit()
    {
        GameManager.SaveGame(SceneManager.GetActiveScene().buildIndex);
        SceneChanger.ChangeScenes(0);
    }
    public void GiveUp()
    { 
        SceneChanger.ChangeScenes(18);

        PlayerStats.AbandonRun();
    }

    public static void LoadPlayerPrefs()
    {
        AudioMixer mixer = Resources.Load<AudioMixer>("Main");

        // Display
        int display = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "DisplayMode", 1), 0, 2);

        FullScreenMode mode = display switch
        {
            0 => FullScreenMode.ExclusiveFullScreen,
            1 => FullScreenMode.FullScreenWindow,
            _ => FullScreenMode.Windowed
        };

        Resolution native = Screen.currentResolution;

        int width = PlayerPrefs.GetInt(Prefix + "ResolutionWidth", native.width);
        int height = PlayerPrefs.GetInt(Prefix + "ResolutionHeight", native.height);

        if (mode == FullScreenMode.FullScreenWindow)
        {
            width = native.width;
            height = native.height;
        }

        Screen.SetResolution(width, height, mode);

        // Frame Rate
        bool sync = PlayerPrefs.GetInt(Prefix + "VSync", 1) == 1;
        int frameRate = PlayerPrefs.GetInt(Prefix + "FrameRate", 1);

        QualitySettings.vSyncCount = sync ? 1 : 0;

        Application.targetFrameRate = sync ? -1 : frameRate switch
        {
            0 => 30,
            1 => 60,
            2 => 120,
            _ => -1
        };

        // Audio
        ApplyVolume(mixer, "MasterVolume", PlayerPrefs.GetFloat(Prefix + "Master", 1f));
        ApplyVolume(mixer, "MusicVolume", PlayerPrefs.GetFloat(Prefix + "Music", 1f));
        ApplyVolume(mixer, "SFXVolume", PlayerPrefs.GetFloat(Prefix + "SFX", 1f));

        // Gameplay
        BattleSpeed = PlayerPrefs.GetInt(Prefix + "BattleSpeed", 0) switch
        {
            1 => 1.5f,
            2 => 2f,
            _ => 1f
        };

        DialogueCharacterDelay = PlayerPrefs.GetInt(Prefix + "DialogueSpeed", 1) switch
        {
            0 => 0.06f,
            2 => 0f,
            _ => 0.03f
        };

        SkipSeenDialogue = PlayerPrefs.GetInt(Prefix + "SkipSeen", 0) == 1;

        // Accessibility
        ScreenShakeEnabled = PlayerPrefs.GetInt(Prefix + "ScreenShake", 1) == 1;
        ReducedFlashing = PlayerPrefs.GetInt(Prefix + "ReducedFlashing", 0) == 1;
        SlowdownOnHitEnabled = PlayerPrefs.GetInt(Prefix + "Slowdown", 0) == 1;
    }
}
