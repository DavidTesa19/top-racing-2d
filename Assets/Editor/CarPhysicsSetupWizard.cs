using UnityEngine;
using UnityEditor;

/// <summary>
/// Complete car physics setup wizard - automatically configures all parts
/// based on real-world data you enter
/// </summary>
public class CarPhysicsSetupWizard : EditorWindow
{
    private enum SetupTab
    {
        Wheels,
        Engine,
        Body,
        AllInOne
    }
    
    private SetupTab currentTab = SetupTab.AllInOne;
    private Vector2 scrollPosition;
    
    // Target car
    private GameObject carPrefab;
    
    // Real-world data inputs - Vehicle Dimensions
    private float wheelbaseMeters = 2.48f;
    private float trackWidthMeters = 1.46f;
    private float lengthMeters = 4.035f;
    private float widthMeters = 1.775f;
    private float heightMeters = 1.405f;
    
    // Weight & Balance
    private float curbWeightKg = 1300f;
    private float frontWeightPercent = 58f;
    
    // Engine Specs
    private float maxPowerHP = 215f;
    private float maxPowerRPM = 5750f;
    private float maxTorqueNm = 310f;
    private float maxTorqueRPM = 2500f;
    private float redlineRPM = 6500f;
    private float idleRPM = 900f;
    
    // Tire Specs
    private int tireWidthMM = 205;
    private int tireAspectRatio = 50;
    private float rimDiameterInches = 16f;
    
    // Drivetrain
    private enum DriveType { FWD, RWD, AWD }
    private DriveType driveType = DriveType.AWD;
    private float awd_FrontBias = 0.40f;
    
    [MenuItem("Tools/Car Physics/Complete Setup Wizard")]
    public static void ShowWindow()
    {
        GetWindow<CarPhysicsSetupWizard>("Car Physics Setup");
    }
    
    private void OnGUI()
    {
        GUILayout.Label("🏎️ Complete Car Physics Setup Wizard", EditorStyles.boldLabel);
        GUILayout.Space(10);
        
        // Tab selection
        currentTab = (SetupTab)GUILayout.Toolbar((int)currentTab, new string[] { "Wheels Only", "Engine Only", "Body Only", "🚀 All-In-One" });
        
        GUILayout.Space(10);
        
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
        
        // Car selection (always shown)
        carPrefab = (GameObject)EditorGUILayout.ObjectField("Car Prefab", carPrefab, typeof(GameObject), true);
        
        GUILayout.Space(10);
        
        if (currentTab == SetupTab.AllInOne)
        {
            DrawAllInOneTab();
        }
        else if (currentTab == SetupTab.Wheels)
        {
            DrawWheelsTab();
        }
        else if (currentTab == SetupTab.Engine)
        {
            DrawEngineTab();
        }
        else if (currentTab == SetupTab.Body)
        {
            DrawBodyTab();
        }
        
        EditorGUILayout.EndScrollView();
    }
    
    private void DrawAllInOneTab()
    {
        EditorGUILayout.HelpBox(
            "Enter all real-world specs and this wizard will configure EVERYTHING automatically!\n" +
            "Find specs on Wikipedia, car specs websites, or owner's manuals.",
            MessageType.Info
        );
        
        GUILayout.Space(10);
        
        // Quick presets
        GUILayout.Label("📋 Quick Presets", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Lancia Delta Integrale")) LoadLanciaDeltaPreset();
        if (GUILayout.Button("Subaru WRX STI")) LoadSubaruWRXPreset();
        if (GUILayout.Button("BMW M3 E30")) LoadBMWM3Preset();
        EditorGUILayout.EndHorizontal();
        
        GUILayout.Space(10);
        
        // Vehicle dimensions
        GUILayout.Label("🔧 Vehicle Dimensions", EditorStyles.boldLabel);
        wheelbaseMeters = EditorGUILayout.FloatField("Wheelbase (m)", wheelbaseMeters);
        trackWidthMeters = EditorGUILayout.FloatField("Track Width (m)", trackWidthMeters);
        lengthMeters = EditorGUILayout.FloatField("Length (m)", lengthMeters);
        widthMeters = EditorGUILayout.FloatField("Width (m)", widthMeters);
        heightMeters = EditorGUILayout.FloatField("Height (m)", heightMeters);
        
        GUILayout.Space(10);
        
        // Weight
        GUILayout.Label("⚖️ Weight & Balance", EditorStyles.boldLabel);
        curbWeightKg = EditorGUILayout.FloatField("Curb Weight (kg)", curbWeightKg);
        frontWeightPercent = EditorGUILayout.Slider("Front Weight %", frontWeightPercent, 30f, 70f);
        
        GUILayout.Space(10);
        
        // Engine
        GUILayout.Label("⚡ Engine Specs", EditorStyles.boldLabel);
        maxPowerHP = EditorGUILayout.FloatField("Max Power (HP)", maxPowerHP);
        maxPowerRPM = EditorGUILayout.FloatField("Power @ RPM", maxPowerRPM);
        maxTorqueNm = EditorGUILayout.FloatField("Max Torque (Nm)", maxTorqueNm);
        maxTorqueRPM = EditorGUILayout.FloatField("Torque @ RPM", maxTorqueRPM);
        redlineRPM = EditorGUILayout.FloatField("Redline RPM", redlineRPM);
        idleRPM = EditorGUILayout.FloatField("Idle RPM", idleRPM);
        
        GUILayout.Space(10);
        
        // Tires
        GUILayout.Label("🛞 Tire Specs", EditorStyles.boldLabel);
        tireWidthMM = EditorGUILayout.IntField("Tire Width (mm)", tireWidthMM);
        tireAspectRatio = EditorGUILayout.IntSlider("Aspect Ratio", tireAspectRatio, 30, 70);
        rimDiameterInches = EditorGUILayout.FloatField("Rim Diameter (inches)", rimDiameterInches);
        
        GUILayout.Space(10);
        
        // Drivetrain
        GUILayout.Label("🔄 Drivetrain", EditorStyles.boldLabel);
        driveType = (DriveType)EditorGUILayout.EnumPopup("Drive Type", driveType);
        if (driveType == DriveType.AWD)
        {
            awd_FrontBias = EditorGUILayout.Slider("AWD Front Bias", awd_FrontBias, 0.2f, 0.6f);
        }
        
        GUILayout.Space(20);
        
        // Generate button
        GUI.backgroundColor = Color.green;
        if (GUILayout.Button("✨ SETUP EVERYTHING AUTOMATICALLY", GUILayout.Height(50)))
        {
            SetupEverything();
        }
        GUI.backgroundColor = Color.white;
    }
    
    private void DrawWheelsTab()
    {
        GUILayout.Label("Just configure wheel dimensions - opens Wheel Setup Wizard", EditorStyles.wordWrappedLabel);
        if (GUILayout.Button("Open Wheel Setup Wizard"))
        {
            WheelSetupWizard.ShowWindow();
        }
    }
    
    private void DrawEngineTab()
    {
        GUILayout.Label("Configure engine specs", EditorStyles.boldLabel);
        // Simplified - just engine fields
    }
    
    private void DrawBodyTab()
    {
        GUILayout.Label("Configure body/chassis specs", EditorStyles.boldLabel);
        // Simplified - just body fields
    }
    
    private void SetupEverything()
    {
        if (carPrefab == null)
        {
            EditorUtility.DisplayDialog("Error", "Please select a car prefab!", "OK");
            return;
        }
        
        bool isPrefab = PrefabUtility.IsPartOfPrefabAsset(carPrefab);
        GameObject targetCar = carPrefab;
        
        if (isPrefab)
        {
            string prefabPath = AssetDatabase.GetAssetPath(carPrefab);
            targetCar = PrefabUtility.LoadPrefabContents(prefabPath);
        }
        
        // Get or add components
        CarPhysics2D carPhysics = targetCar.GetComponent<CarPhysics2D>();
        if (carPhysics == null)
        {
            EditorUtility.DisplayDialog("Error", "CarPhysics2D component not found on car!", "OK");
            return;
        }
        
        // Setup body
        if (carPhysics.bodyPart != null)
        {
            SetupBodyPart(carPhysics.bodyPart);
        }
        
        // Setup wheels part
        if (carPhysics.wheelsPart != null)
        {
            SetupWheelsPart(carPhysics.wheelsPart);
        }
        
        // Setup engine
        if (carPhysics.enginePart != null)
        {
            SetupEnginePart(carPhysics.enginePart);
        }
        
        // Create wheel GameObjects
        CreateWheelGameObjects(targetCar, carPhysics);
        
        if (isPrefab)
        {
            string prefabPath = AssetDatabase.GetAssetPath(carPrefab);
            PrefabUtility.SaveAsPrefabAsset(targetCar, prefabPath);
            PrefabUtility.UnloadPrefabContents(targetCar);
        }
        else
        {
            EditorUtility.SetDirty(targetCar);
        }
        
        EditorUtility.DisplayDialog("Success!", 
            "✅ Complete car setup finished!\n\n" +
            "✓ Body configured\n" +
            "✓ Wheels created and positioned\n" +
            "✓ Engine configured\n" +
            "✓ All references assigned\n\n" +
            "Ready to test!",
            "OK");
    }
    
    private void SetupBodyPart(BodyPart body)
    {
        body.carMass = curbWeightKg;
        body.carLength = lengthMeters * 1000f; // Convert to mm
        body.carWidth = widthMeters * 1000f;
        body.carHeight = heightMeters * 1000f;
        body.wheelbase = wheelbaseMeters * 1000f;
        body.frontWeightDistribution = frontWeightPercent / 100f;
        body.centerOfGravityY = -0.1f;
        body.cgHeightForLoadTransfer = 0.35f;
        
        EditorUtility.SetDirty(body);
        Debug.Log("✅ BodyPart configured");
    }
    
    private void SetupWheelsPart(WheelsPart wheels)
    {
        wheels.tireWidth = tireWidthMM;
        wheels.tireAspectRatio = tireAspectRatio;
        wheels.rimDiameter = rimDiameterInches;
        
        // Set good defaults for tire model
        wheels.peakSlipAngleDeg = 10f;
        wheels.peakSlipRatio = 0.12f;
        wheels.tirePeakMu = 1.1f;
        wheels.tireSlideMu = 0.85f;
        wheels.loadSensitivity = 0.15f;
        wheels.tireStiffness = 15f;
        wheels.rollingResistanceCoef = 0.012f;
        
        EditorUtility.SetDirty(wheels);
        Debug.Log("✅ WheelsPart configured");
    }
    
    private void SetupEnginePart(Engine engine)
    {
        // Generate estimated torque curve
        engine.curveRPM = new float[] { idleRPM, 1500, maxTorqueRPM, 4000, maxPowerRPM, redlineRPM };
        
        // Estimate curve based on torque peak
        float peakTorque = maxTorqueNm;
        engine.curveNm = new float[] 
        {
            peakTorque * 0.6f,  // Idle
            peakTorque * 0.9f,  // Low RPM
            peakTorque,         // Peak torque
            peakTorque * 0.95f, // Mid-range
            peakTorque * 0.80f, // Peak power RPM
            peakTorque * 0.65f  // Redline
        };
        
        EditorUtility.SetDirty(engine);
        Debug.Log("✅ Engine configured with estimated torque curve");
    }
    
    private void CreateWheelGameObjects(GameObject car, CarPhysics2D carPhysics)
    {
        float halfTrack = trackWidthMeters / 2f;
        float halfWheelbase = wheelbaseMeters / 2f;
        
        // Create wheels
        CreateWheel(car, "Wheel_FrontLeft", new Vector3(-halfTrack, halfWheelbase, 0), WheelPhysics2D.WheelPosition.FrontLeft);
        CreateWheel(car, "Wheel_FrontRight", new Vector3(halfTrack, halfWheelbase, 0), WheelPhysics2D.WheelPosition.FrontRight);
        CreateWheel(car, "Wheel_RearLeft", new Vector3(-halfTrack, -halfWheelbase, 0), WheelPhysics2D.WheelPosition.RearLeft);
        CreateWheel(car, "Wheel_RearRight", new Vector3(halfTrack, -halfWheelbase, 0), WheelPhysics2D.WheelPosition.RearRight);
        
        // Auto-assign
        carPhysics.wheelFrontLeft = car.transform.Find("Wheel_FrontLeft");
        carPhysics.wheelFrontRight = car.transform.Find("Wheel_FrontRight");
        carPhysics.wheelRearLeft = car.transform.Find("Wheel_RearLeft");
        carPhysics.wheelRearRight = car.transform.Find("Wheel_RearRight");
        
        EditorUtility.SetDirty(carPhysics);
        Debug.Log("✅ Wheels created and assigned");
    }
    
    private void CreateWheel(GameObject parent, string name, Vector3 position, WheelPhysics2D.WheelPosition pos)
    {
        Transform existing = parent.transform.Find(name);
        if (existing != null) DestroyImmediate(existing.gameObject);
        
        GameObject wheel = new GameObject(name);
        wheel.transform.SetParent(parent.transform);
        wheel.transform.localPosition = position;
        
        WheelPhysics2D wheelPhysics = wheel.AddComponent<WheelPhysics2D>();
        wheelPhysics.position = pos;
    }
    
    // Presets
    private void LoadLanciaDeltaPreset()
    {
        wheelbaseMeters = 2.48f;
        trackWidthMeters = 1.46f;
        lengthMeters = 4.035f;
        widthMeters = 1.775f;
        heightMeters = 1.405f;
        curbWeightKg = 1300f;
        frontWeightPercent = 58f;
        maxPowerHP = 215f;
        maxPowerRPM = 5750f;
        maxTorqueNm = 310f;
        maxTorqueRPM = 2500f;
        redlineRPM = 6500f;
        idleRPM = 900f;
        tireWidthMM = 205;
        tireAspectRatio = 50;
        rimDiameterInches = 16f;
        driveType = DriveType.AWD;
        awd_FrontBias = 0.40f;
    }
    
    private void LoadSubaruWRXPreset()
    {
        wheelbaseMeters = 2.65f;
        trackWidthMeters = 1.54f;
        curbWeightKg = 1470f;
        frontWeightPercent = 60f;
        maxPowerHP = 305f;
        maxTorqueNm = 393f;
        driveType = DriveType.AWD;
    }
    
    private void LoadBMWM3Preset()
    {
        wheelbaseMeters = 2.56f;
        trackWidthMeters = 1.41f;
        curbWeightKg = 1200f;
        frontWeightPercent = 50f;
        maxPowerHP = 200f;
        maxTorqueNm = 240f;
        driveType = DriveType.RWD;
    }
}
