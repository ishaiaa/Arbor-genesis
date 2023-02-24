using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{

    [Header("Volume Setting")]
    [SerializeField] public Text volumeTextValue = null;
    [SerializeField] private Slider volumeSlider = null;
    [SerializeField] public float defaultVolume = 0.80f;
    [SerializeField] public Slider volumeEffectsSlider = null;

    [Header("Confirmation")]
    [SerializeField] private GameObject confirmationPrompt = null;

    [Header("GlobalSettings")]
    [SerializeField] private GameObject globalConfiguration = null;

    public float volumeIsSet;


    // Start is called before the first frame update
    void Start()
    {
        GameObject source = GameObject.Find("SettingsConf") ?? null;
        if(source == null)
        {
            Instantiate(globalConfiguration).name = "SettingsConf";

            GameObject settings = GameObject.Find("SettingsConf") ?? null;
            if(settings != null)
            {
                SettingsConf settingsConf = settings.GetComponent<SettingsConf>();
                settingsConf.musicVolume = 100f;
                settingsConf.sfxVolume = 100f;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartGame(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Quit!");
        Application.Quit();
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume * 10;
        //volumeTextValue.text = volume.ToString("0.0");
    }

    public void UpdateSFXVolume(float value)
    {
        GameObject settings = GameObject.Find("SettingsConf") ?? null;
        if (settings != null)
        {
            SettingsConf settingsConf = settings.GetComponent<SettingsConf>();
            settingsConf.sfxVolume = value;
        }
    }

    public void VolumeApply()
    {
        volumeIsSet = AudioListener.volume;
        PlayerPrefs.SetFloat("masterVolume", AudioListener.volume);
    }

    public IEnumerator ConfirmationBox()
    {
        confirmationPrompt.SetActive(true);
        yield return new WaitForSeconds(2);
        confirmationPrompt.SetActive(false);
    }

    public void SavePlayer()
    {
        SaveSystem.SavePlayer(this);
    }

    public void LoadPlayer()
    {
        PlayerData data = SaveSystem.LoadPlayer();

        volumeIsSet = data.volumeIsSet;
    }
}
