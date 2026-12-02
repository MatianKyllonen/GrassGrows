using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public Animator fader;
    public Animator menuPanel;
    public Animator settingsPanel;
    private bool isSettingsOpen = false;
    public Button settingsButton;
    public Button realSettingsButton;

    public AudioClip BeginSFX;

    [Header("Master / First Mixer")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider slider;
    [SerializeField] private string parameterName = "MasterVolume";

    [Header("Music / SFX Mixer")]
    [SerializeField] private AudioMixer musicMixer;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private string parameterName2 = "SfxVolume";

    void Start()
    {
        fader.SetTrigger("FadeEnd");

        slider.enabled = false;
        musicSlider.enabled = false;
        settingsButton.enabled = false;

        // Initialize both sliders with saved values (0–100) and hook up listeners
        SetupSlider(audioMixer, slider, parameterName);
        SetupSlider(musicMixer, musicSlider, parameterName2);
    }

    private void SetupSlider(AudioMixer targetMixer, Slider targetSlider, string paramName)
    {
        if (targetMixer == null || targetSlider == null) return;

        // Enforce 0–100 range on the UI slider
        targetSlider.minValue = 0f;
        targetSlider.maxValue = 100f;

        // Load saved volume (defaults to 75 out of 100)
        float savedVolume = PlayerPrefs.GetFloat(paramName, 75f);

        // Reset old 0–1 PlayerPrefs data if present so it doesn't start nearly muted
        if (savedVolume > 0f && savedVolume <= 1f)
        {
            savedVolume = 75f;
        }

        targetSlider.value = savedVolume;
        SetMixerVolume(targetMixer, paramName, savedVolume);

        // Listen for slider changes
        targetSlider.onValueChanged.AddListener((value) => SetMixerVolume(targetMixer, paramName, value));
    }

    private void SetMixerVolume(AudioMixer targetMixer, string paramName, float sliderValue)
    {
        // Convert 0–100 slider value to a 0.0001–1 normalized range
        float normalizedValue = Mathf.Clamp(sliderValue / 100f, 0.0001f, 1f);
        float dB = Mathf.Log10(normalizedValue) * 20f;

        targetMixer.SetFloat(paramName, dB);
        PlayerPrefs.SetFloat(paramName, sliderValue);
    }

    public void StartGame()
    {
        StartCoroutine(StartGameDelay());
    }

    public void ToggleSettings()
    {
        if (isSettingsOpen)
        {
            slider.enabled = false;
            musicSlider.enabled = false;
            settingsButton.enabled = false;


            isSettingsOpen = false;
            settingsPanel.SetTrigger("Dissapear");
            EventSystem.current.SetSelectedGameObject(realSettingsButton.gameObject);
        }
        else
        {
            slider.enabled = true;
            musicSlider.enabled = true;
            settingsButton.enabled = true;


            isSettingsOpen = true;
            settingsPanel.SetTrigger("Appear");

        }

    }

    public IEnumerator StartGameDelay()
    {
        AudioManager.Instance.PlaySound(BeginSFX, 1f);
        MusicManager.Instance.PlayGameOverMusic(0.5f, 5f);
        yield return new WaitForSeconds(0.15f);
        
        fader.SetTrigger("FadeStart");
        yield return new WaitForSeconds(1.2f);
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
        StartCoroutine(QuitGameDelay());
    }

    public IEnumerator QuitGameDelay()
    {
        fader.SetTrigger("FadeStart");
        yield return new WaitForSeconds(0.6f);
        Application.Quit();
    }
}
