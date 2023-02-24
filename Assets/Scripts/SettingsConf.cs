using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsConf : MonoBehaviour
{

    private bool isMusicPlay = false;
    public float musicVolume = 100f;
    public float sfxVolume = 100f;

    void Awake()
    {
        if(!isMusicPlay)
        {
            DontDestroyOnLoad(gameObject);
            isMusicPlay = true;
        }
    }

    public void SetMusicVolume(float value)
    {
        musicVolume = value;
    }

    public void SetSFXVolume(float value)
    {
        sfxVolume = value;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
