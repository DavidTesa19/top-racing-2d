using UnityEngine;
using UnityEngine.UI;

public class AspectRatioController : MonoBehaviour
{
    [Header("Target Aspect Ratio")]
    [SerializeField] private float targetAspect = 16f / 10f; // 16:10 aspect ratio
    
    [Header("Letterbox Settings")]
    [SerializeField] private Color letterboxColor = Color.black;
    
    [Header("Canvas Reference")]
    [SerializeField] private Canvas canvas; // Assign your main Canvas here
    
    private Camera cam;
    private Camera letterboxCam;
    private CanvasScaler canvasScaler;
    private RectTransform canvasRect;

    void Start()
    {
        cam = GetComponent<Camera>();
        
        // Create a secondary camera for letterboxing
        CreateLetterboxCamera();
        
        // Get canvas components if canvas is assigned
        if (canvas != null)
        {
            canvasScaler = canvas.GetComponent<CanvasScaler>();
            canvasRect = canvas.GetComponent<RectTransform>();
        }
        
        // Apply the aspect ratio
        ApplyAspectRatio();
    }

    void Update()
    {
        // Continuously check for resolution changes
        ApplyAspectRatio();
    }

    void ApplyAspectRatio()
    {
        float windowAspect = (float)Screen.width / (float)Screen.height;
        float scaleHeight = windowAspect / targetAspect;
        
        if (scaleHeight < 1.0f)
        {
            // Letterbox (black bars on top and bottom)
            Rect rect = cam.rect;
            
            rect.width = 1.0f;
            rect.height = scaleHeight;
            rect.x = 0;
            rect.y = (1.0f - scaleHeight) / 2.0f;
            
            cam.rect = rect;
            
            // Apply to canvas if using Screen Space - Overlay
            if (canvas != null && canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                ApplyCanvasLetterbox(rect);
            }
        }
        else
        {
            // Pillarbox (black bars on left and right)
            float scaleWidth = 1.0f / scaleHeight;
            
            Rect rect = cam.rect;
            
            rect.width = scaleWidth;
            rect.height = 1.0f;
            rect.x = (1.0f - scaleWidth) / 2.0f;
            rect.y = 0;
            
            cam.rect = rect;
            
            // Apply to canvas if using Screen Space - Overlay
            if (canvas != null && canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                ApplyCanvasPillarbox(rect);
            }
        }
    }

    void ApplyCanvasLetterbox(Rect rect)
    {
        if (canvasRect == null) return;
        
        // Calculate the actual screen space the canvas should occupy
        float canvasHeight = Screen.height * rect.height;
        float yOffset = Screen.height * rect.y;
        
        canvasRect.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Bottom, yOffset, canvasHeight);
        canvasRect.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, 0, Screen.width);
    }

    void ApplyCanvasPillarbox(Rect rect)
    {
        if (canvasRect == null) return;
        
        // Calculate the actual screen space the canvas should occupy
        float canvasWidth = Screen.width * rect.width;
        float xOffset = Screen.width * rect.x;
        
        canvasRect.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, xOffset, canvasWidth);
        canvasRect.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Bottom, 0, Screen.height);
    }

    void CreateLetterboxCamera()
    {
        GameObject letterboxCamObj = new GameObject("Letterbox Camera");
        letterboxCamObj.transform.parent = transform;
        
        letterboxCam = letterboxCamObj.AddComponent<Camera>();
        letterboxCam.depth = cam.depth - 1;
        letterboxCam.clearFlags = CameraClearFlags.SolidColor;
        letterboxCam.backgroundColor = letterboxColor;
        letterboxCam.cullingMask = 0; // Don't render anything
        letterboxCam.farClipPlane = 1;
        letterboxCam.useOcclusionCulling = false;
        letterboxCam.allowHDR = false;
        letterboxCam.allowMSAA = false;
    }

    // Optional: Call this to change aspect ratio at runtime
    public void SetTargetAspect(float width, float height)
    {
        targetAspect = width / height;
        ApplyAspectRatio();
    }
}