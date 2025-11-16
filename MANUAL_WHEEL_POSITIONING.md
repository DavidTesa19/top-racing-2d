# 🎯 Manual Wheel Positioning Guide for Lancia Delta

## Problem: Wheels Generated at Car Center

The wizard calculates positions **relative to the car GameObject's pivot point**. If your car sprite's pivot is at the center but the visual wheels are elsewhere, you need to manually adjust.

---

## 🔧 Solution: Manual Positioning

### Step 1: Find Your Actual Wheel Positions

1. **Look at your Lancia Delta sprite in the Scene view**
2. **Visually identify where the 4 wheels are**
3. **Note their approximate positions**

For a typical top-down car sprite:
- Sprite might be ~4m long visually
- Wheels are usually near the corners
- Front wheels: ~1.2m forward from center
- Rear wheels: ~1.2m behind center
- Left wheels: ~0.7m left from center
- Right wheels: ~0.7m right from center

---

### Step 2: Manually Set Wheel Positions

**Select each wheel GameObject and set Transform Position:**

#### Example Positions (adjust to match YOUR sprite):
```
Wheel_FrontLeft:
  X: -0.73  (left side, half of track width 1.46m)
  Y: +1.24  (front, half of wheelbase 2.48m)
  Z: 0

Wheel_FrontRight:
  X: +0.73  (right side)
  Y: +1.24  (front)
  Z: 0

Wheel_RearLeft:
  X: -0.73  (left side)
  Y: -1.24  (rear, negative Y)
  Z: 0

Wheel_RearRight:
  X: +0.73  (right side)
  Y: -1.24  (rear)
  Z: 0
```

---

### Step 3: Visual Alignment Method

1. **Enable Scene Gizmos** (top-right of Scene view)
2. **Look at your car sprite**
3. **Move each wheel GameObject** so the Visual_Marker sphere aligns with the sprite's wheel
4. **Use the Move Tool (W key)** for precision

#### Visual Guide:
```
         [Wheel_FL●]          [●Wheel_FR]
               ╔═══════════════╗
               ║    LANCIA     ║  ← Your sprite
               ║     DELTA     ║
               ╚═══════════════╝
         [Wheel_RL●]          [●Wheel_RR]
```

The yellow sphere markers should sit where the wheels appear on your sprite!

---

### Step 4: Use Pixel-to-Meter Conversion

If your sprite uses a specific **Pixels Per Unit** setting:

1. Find your sprite's **Pixels Per Unit** (select sprite → Inspector)
2. Measure wheel positions in pixels in your image editor
3. Convert: `meters = pixels / pixelsPerUnit`

**Example:**
- Sprite: 512x512 pixels
- Pixels Per Unit: 100
- Front wheel at pixel Y: 384 from bottom
- Car center at: 256
- Wheel offset: (384 - 256) / 100 = 1.28m

---

## 🎮 Quick Adjustment in Wizard

If wheels are consistently offset, adjust in the wizard:

1. **"Front Axle Position (%)" slider** - If wheels are too far forward/back
   - Default: 42%
   - Increase (45-50%): Moves wheels forward
   - Decrease (35-40%): Moves wheels backward

2. **Regenerate** with "Override Existing Wheels" checked

---

## 📏 Verification Checklist

After positioning, verify:

- [ ] Front-left wheel Visual_Marker aligns with sprite's front-left wheel
- [ ] Front-right wheel Visual_Marker aligns with sprite's front-right wheel
- [ ] Rear-left wheel Visual_Marker aligns with sprite's rear-left wheel
- [ ] Rear-right wheel Visual_Marker aligns with sprite's rear-right wheel
- [ ] All 4 wheels have same Z position (0)
- [ ] Left wheels have negative X, right wheels positive X
- [ ] Front wheels have positive Y, rear wheels negative Y

---

## 🎯 Typical Values for Top-Down Car Sprites

### If your sprite is ~4m long visually:
```
Front axle: Y = +1.0 to +1.3
Rear axle: Y = -1.0 to -1.3
Track width: X = ±0.6 to ±0.8
```

### If your sprite is ~3m long:
```
Front axle: Y = +0.8 to +1.0
Rear axle: Y = -0.8 to -1.0
Track width: X = ±0.5 to ±0.7
```

---

## 💡 Pro Tip: Use Grid Snapping

1. Enable **Grid Snapping**: Edit → Grid and Snap Settings
2. Set snap value to `0.1` or `0.05` for fine control
3. Hold **Ctrl** while dragging wheels to snap to grid
4. Makes alignment much easier!

---

## 🚀 Final Test

Once positioned:
1. Save the prefab
2. Enter Play Mode
3. Drive the car
4. Wheels should produce realistic forces at the correct positions!

The physics will feel much better when wheels are at the actual corner positions! 🏎️
