using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Directions
{
    up,
    down,
    left,
    right
};

public class PanelsScaler : MonoBehaviour
{
    RectTransform objectRectTransform;

    public GameManager gameManager;

    public RectTransform workzone;
    public RectTransform bedroom;
    public RectTransform incubator;
    public RectTransform stash;

    public GameObject leftArrow;
    public GameObject rightArrow;
    public GameObject topArrow;
    public GameObject bottomArrow;

    public InventoryToggle inventoryToggle;
    public InventoryToggle questBookToggle;

    public TitleBanner titleBanner;

    bool hasInitialized = false;
    float time = 0f;

    public float width, height;
    public enum Rooms
    {
        Workzone,
        Bedroom,
        Incubator,
        Stash
    }

    

    struct PossibleMoves
    {
        KeyCode direction;
        Vector2[] moves;
    }

    Dictionary<Rooms, RectTransform> roomsReferences;

    public Dictionary<Rooms, string> roomsNames = new Dictionary<Rooms, string>()
    {
        {Rooms.Workzone,    "Pracownia" },
        {Rooms.Bedroom,     "Sypialnia" },
        {Rooms.Incubator,   "Inkubator" },
        {Rooms.Stash,       "Magazyn"   },
    };

    Dictionary<Rooms, Vector2> roomPositions = new Dictionary<Rooms, Vector2>() 
    { 
        { Rooms.Workzone, new Vector2(0, 0) },
        { Rooms.Bedroom, new Vector2(-1.1f, 0) },
        { Rooms.Incubator, new Vector2(1.1f, 0) },
        { Rooms.Stash, new Vector2(0, -1.1f) },
    };

    Dictionary<Rooms, Dictionary<Directions, Rooms>> turnTable = new Dictionary<Rooms, Dictionary<Directions, Rooms>>()
    {
        {
            Rooms.Workzone, new Dictionary<Directions, Rooms>
            {
                { Directions.down, Rooms.Stash },
                { Directions.left, Rooms.Bedroom },
                { Directions.right, Rooms.Incubator },
                { Directions.up, Rooms.Workzone },
            }
        },
        {
            Rooms.Bedroom, new Dictionary<Directions, Rooms>
            {
                { Directions.left, Rooms.Bedroom },
                { Directions.right, Rooms.Workzone },
                { Directions.down, Rooms.Bedroom },
                { Directions.up, Rooms.Bedroom },
            }
        },
        {
            Rooms.Incubator, new Dictionary<Directions, Rooms>
            {
                { Directions.right, Rooms.Incubator },
                { Directions.left, Rooms.Workzone },
                { Directions.down, Rooms.Incubator },
                { Directions.up, Rooms.Incubator },
            }
        },
        {
            Rooms.Stash, new Dictionary<Directions, Rooms>
            {
                { Directions.up, Rooms.Workzone },
                { Directions.left, Rooms.Stash },
                { Directions.right, Rooms.Stash },
                { Directions.down, Rooms.Stash },
            }
        }
    };

    public Rooms selectedRoom = Rooms.Workzone;
    public Rooms previousRoom = Rooms.Workzone;

    private Vector2 roomOffset = new Vector2(0, 0);

    void UpdateLayout(float time)
    {
        height = objectRectTransform.rect.height;
        width = objectRectTransform.rect.width;

        Rooms[] roomlist = new Rooms[4] { Rooms.Bedroom, Rooms.Incubator, Rooms.Stash, Rooms.Workzone };

        CalculatePanelMovement(time, width, height);

        foreach(Rooms room in roomlist)
        {
            roomsReferences[room].anchoredPosition = CalculatePanelPosition(room, width, height) - roomOffset;
        }
    }

    Vector2 CalculatePanelPosition(Rooms room, float width, float height)
    {
        Vector2 roomPosition = roomPositions[room];

        roomPosition.x *= width;
        roomPosition.y *= height;

        return roomPosition;
    }

    void CalculatePanelMovement(float scale, float width, float height)
    {
        roomOffset = Vector2.Lerp(roomOffset, CalculatePanelPosition(selectedRoom, width, height), scale);
    }

    void InitializeVariables()
    {
        objectRectTransform = gameObject.GetComponent<RectTransform>();

        roomsReferences = new Dictionary<Rooms, RectTransform>() 
        { 
            { Rooms.Workzone, workzone },
            { Rooms.Bedroom, bedroom },
            { Rooms.Incubator, incubator},
            { Rooms.Stash, stash } ,
        };

        hasInitialized = true;
    }

    void OnRectTransformDimensionsChange()
    {
        Debug.Log("huh");

        if(hasInitialized)
        {
            UpdateLayout(1f);
        }
    }

    void UpdateArrows()
    {
        leftArrow.SetActive(DetermineArrowState(Directions.left));
        rightArrow.SetActive(DetermineArrowState(Directions.right));
        topArrow.SetActive(DetermineArrowState(Directions.up));
        bottomArrow.SetActive(DetermineArrowState(Directions.down));

        gameManager.GetComponent<InventoryInteraction>().CancelInteraction();
    }

    bool DetermineArrowState(Directions direction)
    {
        if (turnTable[selectedRoom][direction] == selectedRoom) return false;
        return true;
    }

    public void UIClickInteract(int id)
    {
        ClickInteract((Directions)id);
    }

    public void ClickInteract(Directions direction)
    {
        selectedRoom = turnTable[selectedRoom][direction];

        if(selectedRoom != previousRoom)
        {
            titleBanner.CallToast(roomsNames[selectedRoom], 2f);
            time = 0f;
            inventoryToggle.ResetTimer();
            questBookToggle.ResetTimer();
            previousRoom = selectedRoom;
        }

        UpdateArrows();
    }

    void Start()
    {
        InitializeVariables();

        Debug.Log("no co jest");
        UpdateLayout(1f);
    }

    void Update()
    {
        if(time < 1f)
        {
            time += Time.deltaTime / 4f;
            UpdateLayout(time);
        }

        if (gameManager.isInputEnabled)
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                ClickInteract(Directions.left);
            }
            if (Input.GetKeyDown(KeyCode.D))
            {
                ClickInteract(Directions.right);
            }
            if (Input.GetKeyDown(KeyCode.S))
            {
                ClickInteract(Directions.down);
            }
            if (Input.GetKeyDown(KeyCode.W))
            {
                ClickInteract(Directions.up);
            }
        }
    }
}
