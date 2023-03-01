using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct PositionConfig
{
    public Vector2 position;
    public Vector2 anchorMin;
    public Vector2 anchorMax;

    public PositionConfig(Vector2 pos, Vector2 aMin, Vector2 aMax)
    {
        this.position = pos;
        this.anchorMin = aMin;
        this.anchorMax = aMax;
    }
}

public class InventoryToggle : MonoBehaviour
{
    public PanelsScaler canvasData;
    PanelsScaler.Rooms previousRoom;
    public PanelsScaler.Rooms focusRoom;
    public KeyCode interactionKey;
    public GameManager gameManager;
    public InventoryInteraction inventoryInteraction;
    public InventoryDisplay inventoryDisplay;
    public InteractionType[] interactionOverrides;

    public bool isQuestBook = false;

    float time = 0f;

    bool isOpen = false;

    RectTransform objectRectTransform;

    PositionConfig openPosition = new PositionConfig(new Vector2(0, 0), new Vector2(0f, 0f), new Vector2(1f, 1f));
    PositionConfig closedPosition = new PositionConfig(new Vector2(0, 0), new Vector2(0f, -1f), new Vector2(1f, 0f));

    void UpdateInventoryPosition(float t)
    {

        Vector2 destAnchorMin = closedPosition.anchorMin;
        Vector2 destAnchorMax = closedPosition.anchorMax;

        if (IsOpenAllowed())
        {
            destAnchorMin = openPosition.anchorMin;
            destAnchorMax = openPosition.anchorMax;
        }
        objectRectTransform.anchorMin = Vector2.Lerp(objectRectTransform.anchorMin, destAnchorMin, t);
        objectRectTransform.anchorMax = Vector2.Lerp(objectRectTransform.anchorMax, destAnchorMax, t);
    }

    public bool IsOpenAllowed()
    {
        if (isOpen && canvasData.selectedRoom == focusRoom) return true;
        
        if (isOpen && inventoryInteraction.isInteracting)
        {
            InteractionType interaction = inventoryInteraction.currentInteraction;
            foreach(InteractionType interactionOverride in interactionOverrides)
            {
                if (interactionOverride == interaction) return true;
            }
        }
        return false;
    }

    public void ResetTimer()
    {
        time = 0f;
    }

    public void ToggleInventory()
    {
        isOpen = !isOpen;
        if (canvasData.selectedRoom == focusRoom) inventoryDisplay.UpdateInventoryDisplay();
        inventoryInteraction.CancelInteractionOnly();
        if (isQuestBook)
        {
            gameManager.GetComponent<SoundEffects>().PlaySound(SoundInteractions.DeskOpen, 1.0f);
        }
        else
        {
            if (isOpen)  gameManager.GetComponent<SoundEffects>().PlaySound(SoundInteractions.StashOpen, 1.0f);
            if (!isOpen) gameManager.GetComponent<SoundEffects>().PlaySound(SoundInteractions.StashClose, 1.0f);

        }
        ResetTimer();
    }

    public void ToggleInventory(bool state)
    {
        isOpen = state;
        if (canvasData.selectedRoom == focusRoom) inventoryDisplay.UpdateInventoryDisplay();
        ResetTimer();
    }

    void Start()
    {
        objectRectTransform = gameObject.GetComponent<RectTransform>();
        previousRoom = canvasData.selectedRoom;
    }

    // Update is called once per frame
    void Update()
    {
        if (time < 1f)
        {
            time += Time.deltaTime/2f;
        }

        if (gameManager.isInputEnabled && Input.GetKeyDown(interactionKey))
        {
            ToggleInventory();
        }

        UpdateInventoryPosition(time);
    }
}
