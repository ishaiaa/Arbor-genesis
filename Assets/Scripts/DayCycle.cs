using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DayCycle : MonoBehaviour
{
    public int dayNumber = 1;

    public TitleBanner titleBanner;
    public Image blindingPanel;
    public GameManager gameManager;
    public IncubatorsManager incubatorsManager;

    float time = 1f;
    bool sleepEnded = true;

    public void AnnounceDay()
    {
        string dayText = "Dzieñ " + dayNumber;
        titleBanner.CallToast(dayText, 2f);
    }

    public void SleepThroughNight()
    {
        time = 0f;
        gameManager.GetComponent<SoundEffects>().PlaySound(SoundInteractions.BedSelect, 1.0f);
        sleepEnded = false;
        gameManager.isInputEnabled = false;
        blindingPanel.raycastTarget = true;
        incubatorsManager.SleepGrow();
        dayNumber++;
    }

    // Update is called once per frame
    void Update()
    {
        if(time < 1f)
        {
            time += Time.deltaTime / 2f;
            blindingPanel.color = new Color(0.05f, 0.05f, 0.05f, Mathf.Lerp(0f, 1f, Mathf.Sin(time * 3.14f) * 2f));
        }
        else if (!sleepEnded)
        {
            sleepEnded = true;
            AnnounceDay();
            gameManager.isInputEnabled = true;
            blindingPanel.raycastTarget = false;

        }
    }
}
