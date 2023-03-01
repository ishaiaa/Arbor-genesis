using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{

    [Header("Volume Setting")]
    [SerializeField] private Slider volumeSlider = null;
    [SerializeField] public float defaultVolume = 0.80f;
    [SerializeField] public Slider volumeEffectsSlider = null;
    [SerializeField] public Text musicTextValue = null;
    [SerializeField] public Text sfxTextValue = null;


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
                settingsConf.musicVolume = 1.0f;
                settingsConf.sfxVolume = 1.0f;
            }
        }

        //Ustawienie sliderów, jeœli settingsconf ju¿ istnieje

        float musicVolume = source.GetComponent<SettingsConf>().musicVolume;
        float sfxVolume = source.GetComponent<SettingsConf>().sfxVolume;
        
        SetVolume(musicVolume);
        SetVolume(sfxVolume);

        volumeSlider.value = musicVolume;
        volumeEffectsSlider.value = sfxVolume;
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
        Application.Quit();
    }

    public void ClearSaveData()
    {
        SaveSystem.DeleteGameSave();
    }

    public void SetVolume(float volume)
    {
        GameObject.Find("AudioSource").GetComponent<AudioSource>().volume = volume;
        musicTextValue.text = string.Format("{0}%", (int)(volume*100));

        GameObject settings = GameObject.Find("SettingsConf") ?? null;
        if (settings != null)
        {
            SettingsConf settingsConf = settings.GetComponent<SettingsConf>();
            settingsConf.musicVolume = volume;
        }
    }

    public void UpdateSFXVolume(float value)
    {
        sfxTextValue.text = string.Format("{0}%", (int)(value *100));

        GameObject settings = GameObject.Find("SettingsConf") ?? null;
        if (settings != null)
        {
            SettingsConf settingsConf = settings.GetComponent<SettingsConf>();
            settingsConf.sfxVolume = value;
        }
    }

/*    public void VolumeApply()
    {
        volumeIsSet = AudioListener.volume;
        PlayerPrefs.SetFloat("masterVolume", AudioListener.volume);
    }*/

    public IEnumerator ConfirmationBox()
    {
        confirmationPrompt.SetActive(true);
        yield return new WaitForSeconds(2);
        confirmationPrompt.SetActive(false);
    }

    /*public void SavePlayer()
    {
        SaveSystem.SavePlayer(this);
    }

    public void LoadPlayer()
    {
        PlayerData data = SaveSystem.LoadPlayer();

        volumeIsSet = data.volumeIsSet;
    }*/
}
