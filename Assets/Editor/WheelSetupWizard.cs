using UnityEngine;
using UnityEditor;

/// <summary>
/// Automated wheel setup wizard - creates wheel GameObjects and positions them
/// based on real-world vehicle dimensions (wheelbase, track width)
/// </summary>
public class WheelSetupWizard : EditorWindow
{
    // Input data (from internet research)
    private GameObject carPrefab;
    private float wheelbaseMeters = 2.48f;      // Distance between front and rear axles
    private float trackWidthFrontMeters = 1.46f; // Distance between left and right wheels (front)
    private float trackWidthRearMeters = 1.46f;  // Distance between left and right wheels (rear)
    private float frontAxlePositionPercent = 40f; // Where front axle sits (% from rear)
    
    // Wheel size (for visual reference, optional)
    private float wheelDiameterMeters = 0.62f;   // Visual size (calculated from tire size)
    private bool createVisualWheelMarkers = true;
    
    // Options
    private bool overrideExistingWheels = false;
    
    [MenuItem("Tools/Car Physics/Wheel Setup Wizard")]
    public static void ShowWindow()
    {
        GetWindow<WheelSetupWizard>("Wheel Setup Wizard");
    }
    
    private void OnGUI()
    {
        GUILayout.Label("🏁 Automated Wheel Setup Wizard", EditorStyles.boldLabel);
        GUILayout.Space(10);
        
        EditorGUILayout.HelpBox(
            "This tool automatically creates and positions wheel GameObjects based on real-world vehicle dimensions. " +
            "Just enter the specs you found online (wheelbase, track width) and click Generate!",
            MessageType.Info
        );
        
        GUILayout.Space(10);
        
        // Car selection
        GUILayout.Label("1. Select Car Prefab", EditorStyles.boldLabel);
        carPrefab = (GameObject)EditorGUILayout.ObjectField("Car Prefab", carPrefab, typeof(GameObject), true);
        
        GUILayout.Space(10);
        
        // Dimensions input
        GUILayout.Label("2. Enter Real-World Dimensions", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Find these specs on Wikipedia or car specs websites.", MessageType.None);
        
        wheelbaseMeters = EditorGUILayout.FloatField(new GUIContent(
            "Wheelbase (m)", 
            "Distance between front and rear axles. Example: Lancia Delta = 2.48m"
        ), wheelbaseMeters);
        
        trackWidthFrontMeters = EditorGUILayout.FloatField(new GUIContent(
            "Track Width Front (m)", 
            "Distance between left and right front wheels. Example: Lancia Delta = 1.46m"
        ), trackWidthFrontMeters);
        
        trackWidthRearMeters = EditorGUILayout.FloatField(new GUIContent(
            "Track Width Rear (m)", 
            "Distance between left and right rear wheels. Usually same as front or slightly wider."
        ), trackWidthRearMeters);
        
        GUILayout.Space(5);
        
        frontAxlePositionPercent = EditorGUILayout.Slider(new GUIContent(
            "Front Axle Position (%)", 
            "Where the front axle sits relative to car center. 40-45% is typical for front-engine cars."
        ), frontAxlePositionPercent, 30f, 60f);
        
        GUILayout.Space(10);
        
        // Wheel visual options
        GUILayout.Label("3. Visual Options (Optional)", EditorStyles.boldLabel);
        
        wheelDiameterMeters = EditorGUILayout.FloatField(new GUIContent(
            "Wheel Diameter (m)", 
            "Visual size of wheels. Calculated from tire size: diameter = (rimInches * 0.0254) + (2 * sidewallHeight)"
        ), wheelDiameterMeters);
        
        createVisualWheelMarkers = EditorGUILayout.Toggle(new GUIContent(
            "Create Visual Markers", 
            "Creates small sphere gizmos to visualize wheel positions in Scene view"
        ), createVisualWheelMarkers);
        
        GUILayout.Space(10);
        
        // Options
        GUILayout.Label("4. Options", EditorStyles.boldLabel);
        overrideExistingWheels = EditorGUILayout.Toggle(new GUIContent(
            "Override Existing Wheels", 
            "If wheel GameObjects already exist, delete and recreate them"
        ), overrideExistingWheels);
        
        GUILayout.Space(20);
        
        // Quick presets
        if (GUILayout.Button("📋 Load Preset: Lancia Delta Integrale"))
        {
            LoadLanciaDeltaPreset();
        }
        
        GUILayout.Space(10);
        
        // Generate button
        GUI.backgroundColor = Color.green;
        if (GUILayout.Button("✨ Generate Wheels", GUILayout.Height(40)))
        {
            GenerateWheels();
        }
        GUI.backgroundColor = Color.white;
        
        GUILayout.Space(10);
        
        // Calculate button (preview positions)
        if (GUILayout.Button("🔍 Preview Positions (Console Log)"))
        {
            PreviewPositions();
        }
    }
    
    private void GenerateWheels()
    {
        if (carPrefab == null)
        {
            EditorUtility.DisplayDialog("Error", "Please select a car prefab first!", "OK");
            return;
        }
        
        if (wheelbaseMeters <= 0 || trackWidthFrontMeters <= 0 || trackWidthRearMeters <= 0)
        {
            EditorUtility.DisplayDialog("Error", "Please enter valid dimensions (must be > 0)!", "OK");
            return;
        }
        
        // Check if it's a prefab or scene object
        bool isPrefab = PrefabUtility.IsPartOfPrefabAsset(carPrefab);
        GameObject targetCar = carPrefab;
        
        if (isPrefab)
        {
            // Open prefab for editing
            string prefabPath = AssetDatabase.GetAssetPath(carPrefab);
            targetCar = PrefabUtility.LoadPrefabContents(prefabPath);
        }
        
        CarPhysics2D carPhysics = targetCar.GetComponent<CarPhysics2D>();
        if (carPhysics == null)
        {
            EditorUtility.DisplayDialog("Error", "Selected prefab must contain a CarPhysics2D component.", "OK");
            if (isPrefab)
            {
                PrefabUtility.UnloadPrefabContents(targetCar);
            }
            return;
        }

        SyncPartSpecs(carPhysics);

        WheelPlacementUtility.WheelGeometrySpec spec = BuildSpecFromInputs();
        Vector3[] worldPositions = WheelPlacementUtility.CalculateWheelPositions(spec);
        Vector3[] localPositions = ConvertWorldToLocalPositions(targetCar.transform, worldPositions);

        // Create or update wheels
        CreateWheel(targetCar, "Wheel_FrontLeft", localPositions[0], WheelPhysics2D.WheelPosition.FrontLeft);
        CreateWheel(targetCar, "Wheel_FrontRight", localPositions[1], WheelPhysics2D.WheelPosition.FrontRight);
        CreateWheel(targetCar, "Wheel_RearLeft", localPositions[2], WheelPhysics2D.WheelPosition.RearLeft);
        CreateWheel(targetCar, "Wheel_RearRight", localPositions[3], WheelPhysics2D.WheelPosition.RearRight);

        // Auto-assign to CarPhysics2D
        AssignWheelsToCarPhysics(targetCar, carPhysics);
        
        if (isPrefab)
        {
            // Save prefab
            string prefabPath = AssetDatabase.GetAssetPath(carPrefab);
            PrefabUtility.SaveAsPrefabAsset(targetCar, prefabPath);
            PrefabUtility.UnloadPrefabContents(targetCar);
        }
        else
        {
            EditorUtility.SetDirty(targetCar);
        }
        
        EditorUtility.DisplayDialog(
            "Success!", 
            $"✅ Wheels created successfully!\n\n" +
            $"• 4 wheel GameObjects created and positioned\n" +
            $"• WheelPhysics2D components added\n" +
            $"• Automatically assigned to CarPhysics2D\n" +
            $"• Adjusted for parent scale: {targetCar.transform.localScale.x:F2}x\n\n" +
            $"Front axle Y: {worldPositions[0].y:F3}m (world space)\n" +
            $"Rear axle Y: {worldPositions[2].y:F3}m (world space)\n" +
            $"Track width: {trackWidthFrontMeters:F3}m\n\n" +
            $"Local positions automatically scaled for your sprite system!",
            "OK"
        );
        
        Debug.Log($"<color=green>✅ Wheel setup complete for {carPrefab.name}!</color>");
    }
    
    private WheelPlacementUtility.WheelGeometrySpec BuildSpecFromInputs()
    {
        return WheelPlacementUtility.ClampSpec(new WheelPlacementUtility.WheelGeometrySpec
        {
            wheelbaseMeters = wheelbaseMeters,
            frontTrackMeters = trackWidthFrontMeters,
            rearTrackMeters = trackWidthRearMeters,
            frontAxlePercent = Mathf.Clamp01(frontAxlePositionPercent / 100f)
        });
    }

    private Vector3[] ConvertWorldToLocalPositions(Transform carTransform, Vector3[] worldPositions)
    {
        Vector3[] local = new Vector3[worldPositions.Length];
        if (carTransform == null)
        {
            worldPositions.CopyTo(local, 0);
            return local;
        }

        Vector3 scale = carTransform.localScale;
        for (int i = 0; i < worldPositions.Length; i++)
        {
            Vector3 p = worldPositions[i];
            float x = Mathf.Approximately(scale.x, 0f) ? p.x : p.x / scale.x;
            float y = Mathf.Approximately(scale.y, 0f) ? p.y : p.y / scale.y;
            float z = Mathf.Approximately(scale.z, 0f) ? p.z : p.z / scale.z;
            local[i] = new Vector3(x, y, z);
        }

        return local;
    }

    private void SyncPartSpecs(CarPhysics2D carPhysics)
    {
        BodyPart bodyPrefab = ResolveBodyPartPrefab(carPhysics);
        if (bodyPrefab != null)
        {
            Undo.RecordObject(bodyPrefab, "Update BodyPart wheel geometry");
            bodyPrefab.wheelbase = wheelbaseMeters * 1000f;
            bodyPrefab.frontTrackWidth = trackWidthFrontMeters * 1000f;
            bodyPrefab.rearTrackWidth = trackWidthRearMeters * 1000f;
            bodyPrefab.frontAxlePositionPercent = frontAxlePositionPercent;
            bodyPrefab.SyncAckermannFromBodyDimensions();
            EditorUtility.SetDirty(bodyPrefab);
        }

        WheelsPart wheelsPrefab = ResolveWheelsPartPrefab(carPhysics);
        if (wheelsPrefab != null)
        {
            Undo.RecordObject(wheelsPrefab, "Update WheelsPart generation flags");
            wheelsPrefab.autoGenerateWheelGeometry = true;
            wheelsPrefab.regenerateExistingWheels = true;
            EditorUtility.SetDirty(wheelsPrefab);
        }
    }

    private BodyPart ResolveBodyPartPrefab(CarPhysics2D carPhysics)
    {
        if (carPhysics == null || carPhysics.bodyPartList == null || carPhysics.bodyPartList.Length == 0)
        {
            return null;
        }

        int index = Mathf.Clamp(carPhysics.bodyPartIndex, 0, carPhysics.bodyPartList.Length - 1);
    return carPhysics.bodyPartList[index];
    }

    private WheelsPart ResolveWheelsPartPrefab(CarPhysics2D carPhysics)
    {
        if (carPhysics == null || carPhysics.wheelsPartList == null || carPhysics.wheelsPartList.Length == 0)
        {
            return null;
        }

        int index = Mathf.Clamp(carPhysics.wheelsPartIndex, 0, carPhysics.wheelsPartList.Length - 1);
        return carPhysics.wheelsPartList[index];
    }
    
    private void CreateWheel(GameObject parent, string wheelName, Vector3 localPosition, WheelPhysics2D.WheelPosition position)
    {
        // Check if wheel already exists
        Transform existingWheel = parent.transform.Find(wheelName);
        
        if (existingWheel != null)
        {
            if (overrideExistingWheels)
            {
                DestroyImmediate(existingWheel.gameObject);
            }
            else
            {
                Debug.LogWarning($"Wheel '{wheelName}' already exists on {parent.name}. Enable 'Override Existing Wheels' to recreate.");
                return;
            }
        }
        
        // Create wheel GameObject
        GameObject wheel = new GameObject(wheelName);
        wheel.transform.SetParent(parent.transform);
        wheel.transform.localPosition = localPosition;
        wheel.transform.localRotation = Quaternion.identity;
        wheel.transform.localScale = Vector3.one;
        
        // Add WheelPhysics2D component
        WheelPhysics2D wheelPhysics = wheel.AddComponent<WheelPhysics2D>();
        wheelPhysics.position = position;
        
        // Add visual marker (optional)
        if (createVisualWheelMarkers)
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.name = "Visual_Marker";
            marker.transform.SetParent(wheel.transform);
            marker.transform.localPosition = Vector3.zero;
            // Use a small visual size (10% of actual wheel diameter for editor reference)
            marker.transform.localScale = Vector3.one * (wheelDiameterMeters * 0.1f);
            
            // Make it semi-transparent yellow for visibility
            MeshRenderer renderer = marker.GetComponent<MeshRenderer>();
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(1f, 1f, 0f, 0.5f); // Yellow semi-transparent
            mat.SetFloat("_Mode", 3); // Transparent mode
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
            renderer.material = mat;
            
            // Remove collider (not needed for visual marker)
            DestroyImmediate(marker.GetComponent<SphereCollider>());
        }
        
        Debug.Log($"Created wheel: {wheelName} at position {localPosition}");
    }
    
    private void AssignWheelsToCarPhysics(GameObject car, CarPhysics2D carPhysics)
    {
        // Auto-assign wheel transforms to CarPhysics2D
        Transform wheelFL = car.transform.Find("Wheel_FrontLeft");
        Transform wheelFR = car.transform.Find("Wheel_FrontRight");
        Transform wheelRL = car.transform.Find("Wheel_RearLeft");
        Transform wheelRR = car.transform.Find("Wheel_RearRight");
        
        if (wheelFL != null) carPhysics.wheelFrontLeft = wheelFL;
        if (wheelFR != null) carPhysics.wheelFrontRight = wheelFR;
        if (wheelRL != null) carPhysics.wheelRearLeft = wheelRL;
        if (wheelRR != null) carPhysics.wheelRearRight = wheelRR;
        
        EditorUtility.SetDirty(carPhysics);
        
        Debug.Log($"<color=cyan>Auto-assigned wheels to CarPhysics2D on {car.name}</color>");
    }
    
    private void PreviewPositions()
    {
    WheelPlacementUtility.WheelGeometrySpec spec = BuildSpecFromInputs();
    Vector3[] positions = WheelPlacementUtility.CalculateWheelPositions(spec);
        
        Debug.Log($"<b>📐 Wheel Position Preview:</b>\n" +
            $"<color=yellow>Front Left:</color> {positions[0]} (X={positions[0].x:F3}, Y={positions[0].y:F3})\n" +
            $"<color=yellow>Front Right:</color> {positions[1]} (X={positions[1].x:F3}, Y={positions[1].y:F3})\n" +
            $"<color=yellow>Rear Left:</color> {positions[2]} (X={positions[2].x:F3}, Y={positions[2].y:F3})\n" +
            $"<color=yellow>Rear Right:</color> {positions[3]} (X={positions[3].x:F3}, Y={positions[3].y:F3})\n\n" +
            $"<color=cyan>Front Axle Y:</color> {positions[0].y:F3}m\n" +
            $"<color=cyan>Rear Axle Y:</color> {positions[2].y:F3}m\n" +
            $"<color=cyan>Wheelbase:</color> {Mathf.Abs(positions[0].y - positions[2].y):F3}m (expected: {wheelbaseMeters:F3}m)\n" +
            $"<color=cyan>Track Width:</color> {Mathf.Abs(positions[0].x - positions[1].x):F3}m (expected: {trackWidthFrontMeters:F3}m)\n\n" +
            $"<color=orange>⚠️ Note:</color> These positions are relative to the car GameObject's pivot/origin.\n" +
            $"If your car sprite pivot is not at the center, adjust 'Front Axle Position %' slider!");
    }
    
    // Preset loaders
    private void LoadLanciaDeltaPreset()
    {
        wheelbaseMeters = 2.48f;
        trackWidthFrontMeters = 1.46f;
        trackWidthRearMeters = 1.46f;
        frontAxlePositionPercent = 42f;
        wheelDiameterMeters = 0.622f; // 205/50 R16 = 0.622m
        
        Debug.Log("Loaded preset: Lancia Delta Integrale HF");
    }
}
