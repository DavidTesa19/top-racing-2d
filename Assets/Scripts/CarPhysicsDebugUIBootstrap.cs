using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Helper component that guarantees a <see cref="CarPhysicsDebugUI"/> exists for the
/// attached <see cref="CarPhysics2D"/>. When no UI has been wired manually, it
/// creates a lightweight screen-space canvas with a TextMeshPro readout so the
/// player can toggle telemetry immediately.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(CarPhysics2D))]
public class CarPhysicsDebugUIBootstrap : MonoBehaviour
{
    [Header("Existing UI (Optional)")]
    [Tooltip("Drop an already configured CarPhysicsDebugUI here to reuse it.")]
    public CarPhysicsDebugUI existingDebugUI;

    [Tooltip("Optional prefab that already contains CarPhysicsDebugUI + layout.")]
    public CarPhysicsDebugUI debugUIPrefab;

    [Tooltip("Parent transform for auto-created UI. Leave empty to put it at the root.")]
    public Transform uiParentOverride;

    [Header("Auto-Creation Settings")]
    [Tooltip("Create a simple overlay automatically when no existing UI is found.")]
    public bool autoCreateOverlay = true;

    [Tooltip("Sorting order for the auto-created canvas (higher renders on top).")]
    public int autoCanvasSortingOrder = 5000;

    [Tooltip("Screen offset (in pixels) from the top-left corner for the panel.")]
    public Vector2 autoPanelOffset = new Vector2(24f, -24f);

    [Tooltip("Size of the auto-generated panel (pixels).")]
    public Vector2 autoPanelSize = new Vector2(520f, 640f);

    [Tooltip("Keep the auto-generated canvas between scene loads.")]
    public bool dontDestroyAutoCanvas = false;

    private CarPhysics2D car;
    private CarPhysicsDebugUI runtimeInstance;

    void Awake()
    {
        car = GetComponent<CarPhysics2D>();
    }

    void Start()
    {
        runtimeInstance = ResolveOrCreateDebugUI();
        if (runtimeInstance == null)
        {
            Debug.LogWarning($"{name}: CarPhysicsDebugUIBootstrap could not find or create a debug UI.");
            return;
        }

        runtimeInstance.car = car;
        runtimeInstance.showDebug = true;
        runtimeInstance.showDrivetrainInfo = true;
        runtimeInstance.showSteeringAndForces = true;
        runtimeInstance.showWheelDetails = true;
        runtimeInstance.showTireDetails = true;

        if (runtimeInstance.debugCanvas == null && runtimeInstance.debugText != null)
        {
            runtimeInstance.debugCanvas = runtimeInstance.debugText.rectTransform.parent != null
                ? runtimeInstance.debugText.rectTransform.parent.gameObject
                : runtimeInstance.gameObject;
        }
    }

    CarPhysicsDebugUI ResolveOrCreateDebugUI()
    {
        if (existingDebugUI != null)
        {
            return existingDebugUI;
        }

        CarPhysicsDebugUI[] all = FindObjectsByType<CarPhysicsDebugUI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var candidate in all)
        {
            if (candidate == null) continue;
            if (candidate.car == car)
            {
                return candidate;
            }
        }

        if (debugUIPrefab != null)
        {
            CarPhysicsDebugUI instance = Instantiate(debugUIPrefab, DetermineParent(), false);
            instance.gameObject.name = $"{debugUIPrefab.name}_Instance";
            return instance;
        }

        if (autoCreateOverlay)
        {
            return CreateRuntimeOverlay();
        }

        return null;
    }

    Transform DetermineParent()
    {
        if (uiParentOverride != null)
        {
            return uiParentOverride;
        }

        Canvas existingCanvas = FindAnyObjectByType<Canvas>();
        return existingCanvas != null ? existingCanvas.transform : null;
    }

    CarPhysicsDebugUI CreateRuntimeOverlay()
    {
        Transform parent = DetermineParent();
        GameObject canvasGO = new GameObject("CarPhysicsDebugUI_AutoCanvas",
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));

        if (parent != null)
        {
            canvasGO.transform.SetParent(parent, false);
        }

        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = autoCanvasSortingOrder;

        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0f;

        if (dontDestroyAutoCanvas)
        {
            DontDestroyOnLoad(canvasGO);
        }

        GameObject panelGO = new GameObject("Panel", typeof(RectTransform), typeof(Image));
        RectTransform panelRect = panelGO.GetComponent<RectTransform>();
        panelRect.SetParent(canvasGO.transform, false);
        panelRect.anchorMin = new Vector2(0f, 1f);
        panelRect.anchorMax = new Vector2(0f, 1f);
        panelRect.pivot = new Vector2(0f, 1f);
        panelRect.anchoredPosition = autoPanelOffset;
        panelRect.sizeDelta = autoPanelSize;

        Image panelImage = panelGO.GetComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.55f);
        panelImage.raycastTarget = false;

        GameObject textGO = new GameObject("DebugText", typeof(RectTransform), typeof(TextMeshProUGUI));
        RectTransform textRect = textGO.GetComponent<RectTransform>();
        textRect.SetParent(panelRect, false);
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(12f, 12f);
        textRect.offsetMax = new Vector2(-12f, -12f);

        TextMeshProUGUI tmp = textGO.GetComponent<TextMeshProUGUI>();
    tmp.fontSize = 20f;
    tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.richText = true;
        tmp.alignment = TextAlignmentOptions.TopLeft;
        tmp.text = "Initializing Car Physics Debug UI…";

        CarPhysicsDebugUI debugUI = canvasGO.AddComponent<CarPhysicsDebugUI>();
        debugUI.debugText = tmp;
        debugUI.debugCanvas = panelGO;
        debugUI.showDebug = true;

        return debugUI;
    }
}
