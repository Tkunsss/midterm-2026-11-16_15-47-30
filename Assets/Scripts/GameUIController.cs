using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

[DefaultExecutionOrder(1000)]
public class GameUIController : MonoBehaviour
{
    private static readonly Color Navy = new Color32(14, 33, 63, 255);
    private static readonly Color Cream = new Color32(255, 247, 220, 255);
    private static readonly Color Mint = new Color32(68, 220, 173, 255);
    private static readonly Color Coral = new Color32(255, 111, 97, 255);
    private static readonly Color Gold = new Color32(255, 204, 76, 255);

    public static GameUIController Instance { get; private set; }
    private static bool startImmediatelyAfterReload;

    private PlayerMovement playerMovement;
    private GameObject startOverlay;
    private GameObject victoryOverlay;
    private GameObject hud;
    private InputActionAsset uiActions;
    private InputActionReference[] uiActionReferences;
    private bool hasStarted;
    private bool hasWon;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterSceneLoaded()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void CreateForActiveScene()
    {
        EnsureForActiveScene();
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EnsureForActiveScene();
    }

    public static void EnsureForActiveScene()
    {
        if (Instance != null || FindFirstObjectByType<GameUIController>() != null)
            return;

        if (FindFirstObjectByType<PlayerMovement>() == null)
            return;

        new GameObject("Game UI").AddComponent<GameUIController>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        CreateEventSystem();
        BuildUI();
    }

    void Start()
    {
        playerMovement = FindFirstObjectByType<PlayerMovement>();

        if (playerMovement == null)
        {
            Debug.LogError("Game UI could not find a PlayerMovement component.", this);
            enabled = false;
            return;
        }

        if (startOverlay == null || victoryOverlay == null || hud == null)
        {
            Debug.LogError("Game UI did not initialize, so the game will continue without its menu.", this);
            enabled = false;
            return;
        }

        if (hasWon)
            return;

        bool startImmediately = startImmediatelyAfterReload;
        startImmediatelyAfterReload = false;
        if (startImmediately)
        {
            StartGame();
            return;
        }

        playerMovement.enabled = false;
        startOverlay.SetActive(true);
        victoryOverlay.SetActive(false);
        hud.SetActive(false);
        SetCursorVisible(true);
        Time.timeScale = 0f;
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (!hasStarted && Keyboard.current.enterKey.wasPressedThisFrame)
            StartGame();
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            Time.timeScale = 1f;
        }

        if (uiActionReferences != null)
        {
            foreach (InputActionReference actionReference in uiActionReferences)
            {
                if (actionReference != null)
                    Destroy(actionReference);
            }
        }

        if (uiActions != null)
            Destroy(uiActions);
    }

    public void ShowVictory()
    {
        if (hasWon)
            return;

        hasWon = true;
        if (playerMovement == null)
            playerMovement = FindFirstObjectByType<PlayerMovement>();

        if (playerMovement != null)
            playerMovement.enabled = false;

        if (startOverlay == null || victoryOverlay == null || hud == null)
        {
            Debug.LogError("Victory UI did not initialize, so the game will not pause.", this);
            SetCursorVisible(true);
            return;
        }

        startOverlay.SetActive(false);
        victoryOverlay.SetActive(true);
        hud.SetActive(false);
        SetCursorVisible(true);
        Time.timeScale = 0f;
    }

    void StartGame()
    {
        if (hasStarted || hasWon)
            return;

        hasStarted = true;
        Time.timeScale = 1f;
        playerMovement.enabled = true;
        startOverlay.SetActive(false);
        victoryOverlay.SetActive(false);
        hud.SetActive(true);
        SetCursorVisible(false);
    }

    public static void ReloadAndStart()
    {
        startImmediatelyAfterReload = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    static void QuitGame()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    static void SetCursorVisible(bool visible)
    {
        Cursor.lockState = visible ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = visible;
    }

    void CreateEventSystem()
    {
        EventSystem eventSystem = FindFirstObjectByType<EventSystem>();
        if (eventSystem == null)
            eventSystem = new GameObject("EventSystem", typeof(EventSystem)).GetComponent<EventSystem>();

        foreach (BaseInputModule inputModule in eventSystem.GetComponents<BaseInputModule>())
        {
            if (!(inputModule is InputSystemUIInputModule))
                Destroy(inputModule);
        }

        InputSystemUIInputModule uiModule =
            eventSystem.GetComponent<InputSystemUIInputModule>();
        if (uiModule == null)
            uiModule = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();

        uiActions = ScriptableObject.CreateInstance<InputActionAsset>();
        InputActionMap map = new InputActionMap("Game UI");

        InputAction point = map.AddAction(
            "Point",
            InputActionType.PassThrough,
            expectedControlLayout: "Vector2"
        );
        point.AddBinding("<Mouse>/position");
        point.AddBinding("<Pen>/position");

        InputAction click = map.AddAction(
            "Click",
            InputActionType.PassThrough,
            expectedControlLayout: "Button"
        );
        click.AddBinding("<Mouse>/leftButton");
        click.AddBinding("<Pen>/tip");

        InputAction navigate = map.AddAction(
            "Navigate",
            InputActionType.Value,
            expectedControlLayout: "Vector2"
        );
        navigate.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        navigate.AddBinding("<Gamepad>/leftStick");

        InputAction submit = map.AddAction("Submit", InputActionType.Button);
        submit.AddBinding("<Keyboard>/enter");
        submit.AddBinding("<Keyboard>/numpadEnter");
        submit.AddBinding("<Gamepad>/buttonSouth");

        InputAction cancel = map.AddAction("Cancel", InputActionType.Button);
        cancel.AddBinding("<Keyboard>/escape");
        cancel.AddBinding("<Gamepad>/buttonEast");

        uiActions.AddActionMap(map);
        uiActionReferences = new[]
        {
            InputActionReference.Create(point),
            InputActionReference.Create(click),
            InputActionReference.Create(navigate),
            InputActionReference.Create(submit),
            InputActionReference.Create(cancel)
        };

        uiModule.enabled = false;
        uiModule.actionsAsset = uiActions;
        uiModule.point = uiActionReferences[0];
        uiModule.leftClick = uiActionReferences[1];
        uiModule.move = uiActionReferences[2];
        uiModule.submit = uiActionReferences[3];
        uiModule.cancel = uiActionReferences[4];
        uiModule.enabled = true;
    }

    void BuildUI()
    {
        GameObject canvasObject = new GameObject(
            "Game Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );
        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        startOverlay = CreateOverlay(
            canvasObject.transform,
            "Start Screen",
            "WELCOME, RUNNER!",
            "",
            "Ready to conquer the course?",
            "WASD  MOVE          SPACE  JUMP\nDodge hazards, use checkpoints, and reach the finish!",
            "START GAME",
            StartGame,
            QuitGame
        );

        victoryOverlay = CreateOverlay(
            canvasObject.transform,
            "Victory Screen",
            "COURSE COMPLETE!",
            "YOU DID IT!",
            "You conquered the course!",
            "That was one awesome run!\nYou conquered every obstacle!",
            "PLAY AGAIN",
            ReloadAndStart,
            QuitGame
        );

        hud = CreateUIObject("Game HUD", canvasObject.transform);

    }

    GameObject CreateOverlay(
        Transform parent,
        string objectName,
        string eyebrow,
        string title,
        string subtitle,
        string instructions,
        string buttonLabel,
        UnityEngine.Events.UnityAction onClick,
        UnityEngine.Events.UnityAction onExit)
    {
        GameObject overlay = CreateUIObject(objectName, parent);
        RectTransform overlayRect = (RectTransform)overlay.transform;
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;

        Image shade = overlay.AddComponent<Image>();
        shade.color = new Color32(5, 15, 34, 220);

        Image card = CreateImage("Card", overlay.transform, Cream);
        RectTransform cardRect = (RectTransform)card.transform;
        cardRect.sizeDelta = new Vector2(780f, 610f);
        Shadow shadow = card.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.35f);
        shadow.effectDistance = new Vector2(0f, -12f);

        Image accent = CreateImage("Top Accent", card.transform, Mint);
        SetCenteredRect((RectTransform)accent.transform,
            new Vector2(740f, 16f), new Vector2(0f, 292f));

        AddText(card.transform, "Eyebrow", eyebrow, 18, Coral,
            new Vector2(0f, 220f), FontStyle.Bold);
        if (!string.IsNullOrEmpty(title))
        {
            AddText(card.transform, "Main Title", title, 62, Navy,
                new Vector2(0f, 138f), FontStyle.Bold);
        }
        AddText(card.transform, "Subtitle", subtitle, 27, Navy,
            new Vector2(0f, 70f), FontStyle.Normal);

        Image instructionCard = CreateImage(
            "Instructions Card",
            card.transform,
            new Color32(226, 239, 239, 255)
        );
        SetCenteredRect((RectTransform)instructionCard.transform,
            new Vector2(680f, 112f), new Vector2(0f, -48f));
        AddText(instructionCard.transform, "Instructions", instructions, 20, Navy,
            Vector2.zero, FontStyle.Bold);

        if (!string.IsNullOrEmpty(buttonLabel))
        {
            CreateButton(
                card.transform,
                buttonLabel + " Button",
                buttonLabel,
                new Vector2(300f, 76f),
                new Vector2(-160f, -174f),
                Gold,
                Navy,
                onClick
            );
        }
        CreateButton(
            card.transform,
            "Exit Game Button",
            "EXIT GAME",
            new Vector2(300f, 76f),
            new Vector2(160f, -174f),
            Coral,
            Cream,
            onExit
        );
        AddText(card.transform, "Footer", "BIG JUMPS. WILD HAZARDS. ONE HAPPY RUNNER.",
            14, Navy, new Vector2(0f, -260f), FontStyle.Bold);

        return overlay;
    }

    static GameObject CreateUIObject(string name, Transform parent)
    {
        GameObject gameObject = new GameObject(name, typeof(RectTransform));
        gameObject.transform.SetParent(parent, false);
        return gameObject;
    }

    static Image CreateImage(string name, Transform parent, Color color)
    {
        GameObject gameObject = CreateUIObject(name, parent);
        Image image = gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    static Text AddText(
        Transform parent,
        string name,
        string value,
        int fontSize,
        Color color,
        Vector2 position,
        FontStyle fontStyle)
    {
        GameObject gameObject = CreateUIObject(name, parent);
        RectTransform rect = (RectTransform)gameObject.transform;
        rect.sizeDelta = new Vector2(700f, 58f);
        rect.anchoredPosition = position;

        Text text = gameObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = value;
        text.fontSize = fontSize;
        text.fontStyle = fontStyle;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        return text;
    }

    static Button CreateButton(
        Transform parent,
        string name,
        string label,
        Vector2 size,
        Vector2 position,
        Color normalColor,
        Color textColor,
        UnityEngine.Events.UnityAction onClick)
    {
        GameObject gameObject = CreateUIObject(name, parent);
        RectTransform rect = (RectTransform)gameObject.transform;
        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        Image image = gameObject.AddComponent<Image>();
        image.color = normalColor;

        Button button = gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(onClick);

        ColorBlock colors = button.colors;
        colors.normalColor = normalColor;
        colors.highlightedColor = new Color32(255, 226, 126, 255);
        colors.pressedColor = Coral;
        colors.selectedColor = colors.highlightedColor;
        colors.colorMultiplier = 1f;
        button.colors = colors;

        Text text = AddText(
            gameObject.transform,
            "Label",
            label,
            24,
            textColor,
            Vector2.zero,
            FontStyle.Bold
        );
        RectTransform textRect = text.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        Shadow shadow = gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.25f);
        shadow.effectDistance = new Vector2(0f, -5f);

        return button;
    }

    static void SetCenteredRect(RectTransform rect, Vector2 size, Vector2 position)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
    }

    static void SetAnchoredRect(
        RectTransform rect,
        Vector2 anchor,
        Vector2 pivot,
        Vector2 position,
        Vector2 size)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }
}
