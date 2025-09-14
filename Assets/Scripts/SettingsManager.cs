using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsController : MonoBehaviour
{
    [Header("Audio Mixer")]
    public AudioMixer audioMixer;             // Assign your MainAudioMixer
    public string bgVolumeParam = "BGVolume"; // Exposed parameter for background music
    public string charVolumeParam = "CharVolume"; // Exposed parameter for character sounds

    [Header("UI Elements")]
    public Slider volumeSlider;       // Master volume slider
    public Button muteButton;         // Mute button
    public Toggle generalSoundToggle; // General sound on/off (character audio)
    public Toggle bgSoundToggle;      // Background music on/off
    public Dropdown resolutionDropdown; // Screen resolution dropdown

    private bool isMuted = false;
    private float masterVolume = 1f;

    private Resolution[] resolutions;

    private void Start()
    {
        // --- Audio UI Setup ---
        volumeSlider.onValueChanged.AddListener(SetMasterVolume);
        muteButton.onClick.AddListener(ToggleMute); // Button click
        generalSoundToggle.onValueChanged.AddListener(ToggleGeneralSound);
        bgSoundToggle.onValueChanged.AddListener(ToggleBackgroundMusic);

        // --- Resolution Dropdown Setup ---
        resolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();
        int currentResolutionIndex = 0;
        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + " x " + resolutions[i].height;
            resolutionDropdown.options.Add(new Dropdown.OptionData(option));

            if (resolutions[i].width == Screen.currentResolution.width &&
                resolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
            }
        }
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();
        resolutionDropdown.onValueChanged.AddListener(SetResolution);
    }

    // ---------------- Audio Controls ----------------
    public void SetMasterVolume(float value)
    {
        masterVolume = value;
        if (!isMuted)
        {
            audioMixer.SetFloat(bgVolumeParam, Mathf.Log10(value) * 20);
            audioMixer.SetFloat(charVolumeParam, Mathf.Log10(value) * 20);
        }
    }

    // Mute button toggles on/off
    public void ToggleMute()
    {
        isMuted = !isMuted;
        float vol = isMuted ? -80f : Mathf.Log10(masterVolume) * 20;
        audioMixer.SetFloat(bgVolumeParam, vol);
        audioMixer.SetFloat(charVolumeParam, vol);
    }

    public void ToggleGeneralSound(bool on)
    {
        audioMixer.SetFloat(charVolumeParam, on ? Mathf.Log10(masterVolume) * 20 : -80f);
    }

    public void ToggleBackgroundMusic(bool on)
    {
        audioMixer.SetFloat(bgVolumeParam, on ? Mathf.Log10(masterVolume) * 20 : -80f);
    }

    // ---------------- Resolution ----------------
    public void SetResolution(int resolutionIndex)
    {
        Resolution res = resolutions[resolutionIndex];
        Screen.SetResolution(res.width, res.height, Screen.fullScreen);
    }
}
