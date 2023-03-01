using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseScreen : MonoBehaviour
{
    public KeyCode interactionKey;
    public Text dayText;
    public GameManager gameManager;

    float time = 0f;

    bool isOpen = false;

    RectTransform objectRectTransform;

    PositionConfig openPosition = new PositionConfig(new Vector2(0, 0), new Vector2(0f, 0f), new Vector2(1f, 1f));
    PositionConfig closedPosition = new PositionConfig(new Vector2(0, 0), new Vector2(0f, 1f), new Vector2(1f, 2f));

    void UpdateInventoryPosition(float t)
    {

        Vector2 destAnchorMin = closedPosition.anchorMin;
        Vector2 destAnchorMax = closedPosition.anchorMax;

        if (isOpen)
        {
            destAnchorMin = openPosition.anchorMin;
            destAnchorMax = openPosition.anchorMax;
        }

        objectRectTransform.anchorMin = Vector2.Lerp(objectRectTransform.anchorMin, destAnchorMin, t);
        objectRectTransform.anchorMax = Vector2.Lerp(objectRectTransform.anchorMax, destAnchorMax, t);
    }

    public void ResetTimer()
    {
        time = 0f;
    }

    public void SwitchScene(string scene)
    {
        SceneManager.LoadScene(scene);
    }

    public void ToggleInventory()
    {
        isOpen = !isOpen;

        dayText.text = "Dzieñ " + gameManager.GetComponent<DayCycle>().dayNumber;

        if (isOpen) 
        {
            gameManager.GetComponent<SoundEffects>().PlaySound(SoundInteractions.TableInteraction, 1.0f);
            gameManager.isInputEnabled = false;
        }
        if (!isOpen)
        {
            gameManager.GetComponent<SoundEffects>().PlaySound(SoundInteractions.TableInteraction, 1.0f);
            gameManager.isInputEnabled = true;
        }

        ResetTimer();
    }

    public void ToggleInventory(bool state)
    {
        isOpen = state;
        ResetTimer();
    }

    void Start()
    {
        objectRectTransform = gameObject.GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        if (time < 1f)
        {
            time += Time.deltaTime / 2f;
        }

        if (Input.GetKeyDown(interactionKey))
        {
            ToggleInventory();
        }

        UpdateInventoryPosition(time);
    }
}
