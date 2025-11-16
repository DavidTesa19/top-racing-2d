# 🔧 Quick Fix for Existing Wheels

## If you already created wheels with the wizard:

### Problem:
- Visual markers are too big (0.622 scale)
- Missing script error on Visual_Marker

### Solution:

1. **Delete the existing wheels**:
   - In Hierarchy, select all 4 wheels: `Wheel_FrontLeft`, `Wheel_FrontRight`, `Wheel_RearLeft`, `Wheel_RearRight`
   - Press Delete

2. **Regenerate with the fixed wizard**:
   - Open `Tools → Car Physics → Wheel Setup Wizard`
   - Click **"Load Preset: Lancia Delta Integrale"**
   - Enable **"Override Existing Wheels"** checkbox
   - Click **"Generate Wheels"** ✨

### What Changed:
- ✅ Visual markers now **10% size** (0.062m instead of 0.622m)
- ✅ **Yellow semi-transparent** spheres for easy visibility
- ✅ **No missing script** error
- ✅ Proper scale for editor reference

### What the Visual Markers Show:
- Small yellow spheres at wheel positions
- Help you align wheels with car sprite
- Visible in Scene view only (not in Game view)
- Can be deleted after setup if you don't need them

### Alternative - Manual Fix:
If you don't want to regenerate, manually fix existing wheels:

1. Select `Wheel_FrontLeft → Visual_Marker`
2. Change Scale: `X: 0.062, Y: 0.062, Z: 0.062` (instead of 0.622)
3. Delete the broken script component
4. Repeat for all 4 wheels

---

## Correct Wheel Setup:

```
Lancia Delta (root)
├── Wheel_FrontLeft
│   ├── WheelPhysics2D (Position: FrontLeft) ✅
│   └── Visual_Marker (Optional)
│       ├── Transform: Scale (0.062, 0.062, 0.062) ✅
│       ├── Mesh Filter: Sphere ✅
│       └── Mesh Renderer: Yellow material ✅
├── Wheel_FrontRight (same structure)
├── Wheel_RearLeft (same structure)
└── Wheel_RearRight (same structure)
```

The wheels are now correctly sized and ready to use! 🎉
