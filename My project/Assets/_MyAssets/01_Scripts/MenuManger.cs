using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] GameObject mainPanel;
    [SerializeField] GameObject settingsPanel;
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;

    void Start()
    {
        Time.timeScale = 1f;
        musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);
        ShowMain();
    }

    public void Play() => SceneManager.LoadScene("Game");

    public void ShowSettings()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void ShowMain()
    {
        settingsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void SetMusic(float value) => PlayerPrefs.SetFloat("MusicVolume", value);
    public void SetSFX(float value) => PlayerPrefs.SetFloat("SFXVolume", value);

    public void Quit()
    {
        PlayerPrefs.Save();
        Application.Quit();
    }
}