using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum HoverInteraction
{
    Bed,
    Questbook,
    Extractor,
    Researcher,
    Stash,
    Incubator,
    SlotHover,
}

public class CursorManager : MonoBehaviour
{
    public Text tooltipText;

    public Texture2D cursorIdle;
    public Texture2D cursorInteraction;
    public Texture2D cursorForbidden;

    Vector3 offset = new Vector3(32, -32, 0);

    RectTransform rectTransform;

    public Dictionary<HoverInteraction, string> hoverTexts = new Dictionary<HoverInteraction, string>()
    {
        {HoverInteraction.Bed       , "£ó¿ko\n[LPM] Œpij"},
        {HoverInteraction.Questbook , "Biurko\n[LPM] Otwórz notes"},
        {HoverInteraction.Extractor , "Stó³ z narzêdziami\n[LPM] Pobierz py³ek kwiatowy"},
        {HoverInteraction.Researcher, "Maszyna badawcza\n[LPM] Zbadaj genotyp roœliny"},
        {HoverInteraction.Incubator , "Donica\n[LPM] ZasadŸ / Zapyl"},
        {HoverInteraction.Stash     , "Rega³\n[LPM] Otwórz magazyn"},
    };

    public void StartHoverInteraction(int interactionID)
    {
        Cursor.SetCursor(cursorInteraction, Vector2.zero, CursorMode.ForceSoftware);
        tooltipText.text = hoverTexts[(HoverInteraction)interactionID];
    }

    public void IncubatorHoverInteraction(Incubator incubator)
    {
        Cursor.SetCursor(cursorInteraction, Vector2.zero, CursorMode.ForceSoftware);
        

        string resultText = "Pusta donica\n[LPM] ZasadŸ nasiona";

        if(incubator.currentItem == null)
        {
            tooltipText.text = resultText;
            return;
        }

        ItemType itemType = incubator.gameManager.itemTypes[incubator.currentItem.itemTypeReference];

        if (incubator.currentState == IncubatorState.Sprouting)
        {
            resultText = itemType.displayName + ", Roœnie";
        }
        if (incubator.currentState == IncubatorState.Grown)
        {
            resultText = itemType.displayName + ", Dojrza³y\n[LPM] Zapylenie\n[PPM] Zbierz kwiat";
        }
        if (incubator.currentState == IncubatorState.Seeded)
        {
            resultText = itemType.displayName + ", Zapylony";
        }
        if (incubator.currentState == IncubatorState.Dead)
        {
            resultText = itemType.displayName + ", Martwy\n[PPM] Zbierz nasiona";
        }

        tooltipText.text = resultText;
    }

    public void StopHoverInteraction()
    {
        Cursor.SetCursor(cursorIdle, Vector2.zero, CursorMode.ForceSoftware);
        tooltipText.text = "";
    }


    private void Awake()
    {
        Cursor.SetCursor(cursorIdle, Vector2.zero, CursorMode.ForceSoftware);
    }

    private void Start()
    {
        rectTransform = gameObject.GetComponent<RectTransform>();
    }

    private void Update()
    {
        Vector3 point = Input.mousePosition;
        Vector3 cameraPoint = Camera.main.ScreenToWorldPoint(point + offset);

        cameraPoint.z = 10.0f;

        rectTransform.position = cameraPoint;
    }
}
