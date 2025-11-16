# Unity Menu Items Troubleshooting

## The editor scripts are installed correctly!

Located at:
- `Assets/Editor/WheelSetupWizard.cs`
- `Assets/Editor/CarPhysicsSetupWizard.cs`

## How to make the menu items appear:

### Method 1: Force Recompile ⚡ (Recommended)
1. In Unity, go to `Assets` menu
2. Click **`Reimport All`** (This will take a minute)
3. OR: Right-click the `Editor` folder → **`Reimport`**

### Method 2: Manual Refresh 🔄
1. In Unity, press **`Ctrl + R`** (force recompile)
2. OR: Go to `Assets → Refresh`
3. Wait for compilation to finish (bottom-right corner)

### Method 3: Restart Unity 🔄
1. Save your scene
2. Close Unity completely
3. Reopen the project
4. Menu items should appear

### Method 4: Check Compilation Errors 🐛
1. Open Unity Console (`Window → General → Console`)
2. Look for any red errors
3. If you see errors related to the Editor scripts, let me know!

## Where to find the tools after refresh:

Look in the Unity menu bar:
```
Tools → Car Physics → Wheel Setup Wizard
Tools → Car Physics → Complete Setup Wizard
```

## Quick Test:
In Unity Console, type this to test if the class exists:
```csharp
EditorWindow.GetWindow<WheelSetupWizard>()
```

If it works, the menu items should also work!
