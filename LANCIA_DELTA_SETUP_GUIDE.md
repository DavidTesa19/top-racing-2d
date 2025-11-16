# 🏁 Lancia Delta Integrale - Per-Wheel Physics Setup Guide

Complete step-by-step guide for setting up realistic physics on your Lancia Delta prefab.

---

## 📋 Table of Contents
1. [GameObject Structure](#gameobject-structure)
2. [Real-World Data to Research](#real-world-data)
3. [Auto-Calculated Values](#auto-calculated-values)
4. [Step-by-Step Setup](#step-by-step-setup)
5. [Testing & Tuning](#testing--tuning)

---

## 🏗️ GameObject Structure

### Current Structure (What You Have):
```
Lancia Delta (prefab root)
├── CarPhysics2D (script)
├── Rigidbody2D
├── Visuals (sprites/meshes)
│   ├── Body
│   ├── Windows
│   ├── Interior
│   └── Panels
└── Other existing children...
```

### Target Structure (What You Need):
```
Lancia Delta (prefab root)
├── CarPhysics2D (script) ⭐ Main controller
├── Rigidbody2D
├── Visuals (keep as-is)
├── Wheel_FrontLeft ⭐ NEW
│   └── WheelPhysics2D (script)
├── Wheel_FrontRight ⭐ NEW
│   └── WheelPhysics2D (script)
├── Wheel_RearLeft ⭐ NEW
│   └── WheelPhysics2D (script)
└── Wheel_RearRight ⭐ NEW
    └── WheelPhysics2D (script)
```

**Key Points:**
- 4 new empty GameObjects as direct children of the car
- Each wheel has `WheelPhysics2D` component
- Position them visually where the wheels are in your sprite

---

## 🌐 Real-World Data to Research

### 1. **Lancia Delta Integrale HF (1989-1994)** - Look these up online:

#### Engine Data (for `Engine` part):
- ✅ **Max Power**: ~215 HP @ 5750 RPM (search: "Lancia Delta Integrale horsepower")
- ✅ **Max Torque**: ~310 Nm @ 2500 RPM (search: "Lancia Delta Integrale torque curve")
- ✅ **Redline**: ~6500 RPM
- ✅ **Idle RPM**: ~900 RPM
- 📊 **Torque Curve**: Find a dyno chart if possible, or use generic turbocharged curve

**Where to find:**
- Wikipedia: "Lancia Delta HF Integrale"
- Car specs sites: automobile-catalog.com, ultimatespecs.com
- Forums: lanciaforum.com

#### Body/Weight Data (for `BodyPart`):
- ✅ **Curb Weight**: ~1,300 kg (search: "Lancia Delta Integrale weight")
- ✅ **Length**: ~4.035 m
- ✅ **Width**: ~1.775 m
- ✅ **Height**: ~1.405 m
- ✅ **Wheelbase**: ~2.48 m (distance between front and rear axles)
- ✅ **Track Width (Front)**: ~1.46 m (distance between left and right wheels)
- ✅ **Front Weight Distribution**: ~58% (search: "Lancia Delta weight distribution")
  - Front-engine AWD typically 55-60% front

**Where to find:**
- Wikipedia dimensions table
- Owner's manual (PDF online)
- Racing setup sheets

#### Transmission Data (for `TransmissionPart`):
- ✅ **Gear Ratios**: 
  - 1st: 3.909
  - 2nd: 2.238
  - 3rd: 1.520
  - 4th: 1.156
  - 5th: 0.971
- ✅ **Final Drive**: 3.889
- ✅ **Differential Type**: AWD with center and rear LSD

**Where to find:**
- "Lancia Delta Integrale gear ratios"
- Rally setup guides

#### Tire Data (for `WheelsPart`):
- ✅ **Tire Size**: 205/50 R16 (stock) or 205/45 R17 (modified)
- ✅ **Rim Diameter**: 16" or 17"
- ✅ **Tire Width**: 205 mm
- ✅ **Aspect Ratio**: 50 or 45

**Where to find:**
- Owner's manual
- Tire websites (enter year/model)

#### Steering Data (for `SteeringPart`):
- ✅ **Turning Circle**: ~10.8 m (search: "Lancia Delta turning radius")
- ✅ **Steering Ratio**: ~15-16:1 (typical for sporty FWD-based car)

---

## 🤖 Auto-Calculated Values (You Don't Need to Research)

These values will be calculated automatically or have good defaults:

### BodyPart - Auto-Calculated:
- ✅ **Moment of Inertia** - Auto-calculated from mass and dimensions
- ✅ **Center of Gravity Y** - Use default `-0.1m` (slightly rearward)
- ✅ **Center of Gravity X** - Use default `0` (centered)
- ✅ **CG Height** - Use default `0.35m` (typical for AWD car)

### WheelsPart - Use Defaults (Good Starting Point):
- ✅ **Peak Slip Angle**: `10°` (typical for street tires)
- ✅ **Peak Slip Ratio**: `0.12` (12% wheelspin for max grip)
- ✅ **Tire Peak Mu**: `1.1` (dry asphalt grip)
- ✅ **Tire Slide Mu**: `0.85` (sliding friction)
- ✅ **Load Sensitivity**: `0.15` (how much extra weight reduces grip)
- ✅ **Tire Stiffness**: `15` N/deg (responsive street tire)
- ✅ **Rolling Resistance**: `0.012` (typical car tire)

### SteeringPart - Calculated from Geometry:
- ✅ **Ackermann Angles** - Auto-calculated from wheelbase and track width
- ✅ **Max Steering Angle** - Use `35°` (typical sporty car)
- ✅ **Steering Ratio** - Use `15:1` (responsive but not twitchy)

### DifferentialPart - Choose Configuration:
- ✅ **Drive Type**: `AWD` (Lancia Delta is all-wheel-drive!)
- ✅ **AWD Front Bias**: `0.40` (40% front, 60% rear - typical for rally AWD)
- ✅ **Differential Type**: `LimitedSlip`
- ✅ **Locking Coefficient**: `0.4` (moderately aggressive LSD)

---

## 🛠️ Step-by-Step Setup

### **Phase 1: Prepare the Prefab** (5 minutes)

1. **Open the prefab**:
   - In Project window: `Assets/Cars/Prefabs/Lancia Delta.prefab`
   - Double-click to enter Prefab Mode

2. **Find visual wheel positions**:
   - Look at your car sprite/visuals
   - Note approximately where the 4 wheels are located
   - You'll position GameObjects there

---

### **Phase 2: Create Wheel GameObjects** (5 minutes)

1. **Create Front-Left Wheel**:
   - Right-click `Lancia Delta` (root) → Create Empty
   - Name: `Wheel_FrontLeft`
   - Position it at the front-left wheel location:
     - **X**: `-0.73` (half of track width, 1.46m / 2 = 0.73m)
     - **Y**: `+1.00` (front axle, roughly 40% of car length forward from center)
     - **Z**: `0`

2. **Create Front-Right Wheel**:
   - Duplicate `Wheel_FrontLeft` (Ctrl+D)
   - Name: `Wheel_FrontRight`
   - Position:
     - **X**: `+0.73` (opposite side)
     - **Y**: `+1.00` (same as front-left)

3. **Create Rear-Left Wheel**:
   - Duplicate `Wheel_FrontLeft`
   - Name: `Wheel_RearLeft`
   - Position:
     - **X**: `-0.73`
     - **Y**: `-1.48` (rear axle, wheelbase = 2.48m, so ~1.48m behind center)

4. **Create Rear-Right Wheel**:
   - Duplicate `Wheel_RearLeft`
   - Name: `Wheel_RearRight`
   - Position:
     - **X**: `+0.73`
     - **Y**: `-1.48`

> **Tip**: Adjust Y positions to visually match your sprite's wheel locations!

5. **Add WheelPhysics2D to each**:
   - Select `Wheel_FrontLeft`
   - Add Component → Search `WheelPhysics2D`
   - In Inspector, set **Position**: `FrontLeft`
   - Repeat for all 4 wheels (set correct Position enum for each)

---

### **Phase 3: Research & Fill Real Data** (15-30 minutes)

#### 3A. Engine Data:
1. Open a web browser
2. Search: **"Lancia Delta Integrale HF specifications"**
3. Find a reliable source (Wikipedia, automobile-catalog.com)
4. Fill in `Engine` part in Inspector:
   ```
   Max Power HP: 215
   Max Power RPM: 5750
   Max Torque Nm: 310
   Max Torque RPM: 2500
   Redline RPM: 6500
   Idle RPM: 900
   ```
5. For torque curve (curveRPM and curveNm arrays):
   - If you find a dyno chart, transcribe it
   - **OR use this estimated turbocharged curve**:
   ```
   Curve RPM: [900, 1500, 2500, 3500, 4500, 5750, 6500]
   Curve Nm:  [180, 280,  310,  300,  280,  250,  200]
   ```

#### 3B. Body Data:
Search: **"Lancia Delta Integrale dimensions weight"**

Fill in `BodyPart`:
```
Car Mass: 1300 kg
Driver Mass: 75 kg (standard)
Car Length: 4035 mm (4.035m × 1000)
Car Width: 1775 mm
Car Height: 1405 mm
Wheelbase: 2480 mm (for drifting calculations)
Weight Distribution Rear: 42% (100 - 58 = 42%)
Front Weight Distribution: 0.58 (58% as decimal)
```

#### 3C. Transmission Data:
Search: **"Lancia Delta Integrale gear ratios"**

Fill in `TransmissionPart`:
```
Gear Ratios: [3.909, 2.238, 1.520, 1.156, 0.971]
Final Drive Ratio: 3.889
Driveline Efficiency: 0.88 (AWD drivetrain loss ~12%)
```

#### 3D. Wheels Data:
Search: **"Lancia Delta Integrale tire size"**

Fill in `WheelsPart`:
```
Tire Width: 205 mm
Tire Aspect Ratio: 50 (for 205/50 R16)
Rim Diameter: 16 inches
```

Tire model parameters (use defaults):
```
Peak Slip Angle Deg: 10
Peak Slip Ratio: 0.12
Tire Peak Mu: 1.1
Tire Slide Mu: 0.85
Load Sensitivity: 0.15
Tire Stiffness: 15
Rolling Resistance Coef: 0.012
```

#### 3E. Steering Data:
Search: **"Lancia Delta turning radius"**

Fill in `SteeringPart`:
```
Steering Ratio: 15
Max Steering Angle Deg: 35
Toe Angle Front Deg: 0
Toe Angle Rear Deg: 0.2 (slight toe-in for AWD stability)
Self Align Torque Coef: 0.5
Speed Steering Reduction: 1.0
```

In `BodyPart` Ackermann section:
```
Override Ackermann Geometry: true
Ackermann Wheelbase Meters: 2.48
Ackermann Front Track Meters: 1.46
Ackermann Min Turning Radius Meters: 5.4 (turning circle 10.8m / 2)
```

---

### **Phase 4: Create DifferentialPart** (5 minutes)

1. **Create a GameObject for the part**:
   - In Hierarchy (Scene view): Right-click → Create Empty
   - Name: `Lancia_AWD_LSD_Differential`
   - Position doesn't matter (it's just a data holder)

2. **Add DifferentialPart component**:
   - Add Component → Search `DifferentialPart`

3. **Configure for AWD**:
   ```
   Drive Type: AWD
   AWD Front Bias: 0.40 (40% front / 60% rear - rally-style)
   Front Differential Type: LimitedSlip
   Rear Differential Type: LimitedSlip
   Front Locking Coefficient: 0.35
   Rear Locking Coefficient: 0.40 (more aggressive at rear)
   Center Locking Coefficient: 0.30
   ```

4. **Save as Prefab**:
   - Drag `Lancia_AWD_LSD_Differential` to `Assets/Cars/Car Parts/`
   - Delete from scene

---

### **Phase 5: Connect Everything in CarPhysics2D** (5 minutes)

1. **Select Lancia Delta prefab root**

2. **Assign Wheel Transforms** in `CarPhysics2D`:
   - Find "Wheel Transforms" section
   - Drag references:
     - `Wheel Front Left` → drag `Wheel_FrontLeft` GameObject
     - `Wheel Front Right` → drag `Wheel_FrontRight` GameObject
     - `Wheel Rear Left` → drag `Wheel_RearLeft` GameObject
     - `Wheel Rear Right` → drag `Wheel_RearRight` GameObject

3. **Assign Differential**:
   - Find "Car Parts" section
   - Expand `Differential Part List` array
   - Add element (size = 1)
   - Drag `Lancia_AWD_LSD_Differential` prefab into slot
   - Set `Differential Part Index` = 0

4. **Enable New Physics**:
   - Find "bools" section
   - ✅ Check `Use Per Wheel Physics`

5. **Save Prefab** (Ctrl+S)

---

### **Phase 6: Configure Input (If Using Keyboard)** (2 minutes)

If you have an `InputHandler` script:

1. Find it on the car or in scene
2. Set:
   ```
   Use Responsive Keyboard: true
   Steering Response Speed: 8
   Steering Return Speed: 6
   Steer Left Key: A
   Steer Right Key: D
   Accelerate Key: W
   Brake Key: S
   ```

---

## 🧪 Testing & Tuning

### **Initial Test Drive** (3 minutes):

1. **Place car in a test scene**
2. **Press Play**
3. **Drive around and observe**:
   - Does it accelerate smoothly?
   - Does steering feel responsive?
   - Can you drift/slide when turning hard?

4. **Press F3 to show debug UI** (if CarPhysicsDebugUI is on)
   - Watch slip angles
   - Check load transfer
   - Monitor grip usage

---

### **Common Adjustments**:

#### If car feels **too grippy** (understeers):
```
WheelsPart:
  Tire Peak Mu: 1.0 → 0.95 (reduce grip)
  Tire Stiffness: 15 → 12 (softer response)
```

#### If car feels **too slippery** (oversteers):
```
WheelsPart:
  Tire Peak Mu: 1.1 → 1.2 (more grip)
  Peak Slip Angle Deg: 10 → 12 (more forgiving)
```

#### If steering is **too sensitive**:
```
SteeringPart:
  Steering Ratio: 15 → 17 (slower steering)
  Max Steering Angle Deg: 35 → 30 (less angle)
```

#### If steering is **too slow**:
```
InputHandler:
  Steering Response Speed: 8 → 12 (faster input)
SteeringPart:
  Steering Ratio: 15 → 13 (quicker steering)
```

#### If acceleration is **too slow**:
```
Engine:
  Check torque curve values are correct
TransmissionPart:
  Driveline Efficiency: 0.88 → 0.92 (less loss)
```

#### If it doesn't drift well:
```
DifferentialPart:
  Rear Locking Coefficient: 0.40 → 0.20 (more open, easier to slide)
WheelsPart:
  Tire Slide Mu: 0.85 → 0.75 (less sliding grip)
```

#### If AWD feels wrong (too front/rear biased):
```
DifferentialPart:
  AWD Front Bias: 
    - 0.50 = 50/50 (balanced)
    - 0.30 = 30/70 (more rear, drift-friendly)
    - 0.40 = 40/60 (rally style, good compromise)
```

---

## 📊 Quick Reference: Typical Values

### Lancia Delta Integrale "Feel" Presets:

**🏁 Rally Style** (grippy, stable):
```
Tire Peak Mu: 1.2
AWD Front Bias: 0.45
Rear Locking Coefficient: 0.40
```

**🎮 Arcade Fun** (drift-happy):
```
Tire Peak Mu: 1.0
Tire Slide Mu: 0.70
AWD Front Bias: 0.35
Rear Locking Coefficient: 0.25
```

**⚙️ Realistic** (balanced):
```
Tire Peak Mu: 1.1
AWD Front Bias: 0.40
Rear Locking Coefficient: 0.35
Tire Stiffness: 15
```

---

## 🎯 Final Checklist

Before finishing, verify:

- [ ] All 4 wheel GameObjects created and positioned
- [ ] Each wheel has WheelPhysics2D with correct Position set
- [ ] Wheel transforms assigned in CarPhysics2D Inspector
- [ ] Real-world data researched and filled in (engine, body, transmission)
- [ ] DifferentialPart created and configured for AWD
- [ ] Differential assigned to CarPhysics2D
- [ ] `usePerWheelPhysics` = true
- [ ] Input handler configured (if using keyboard)
- [ ] Test drive completed
- [ ] Tuning adjustments made based on feel

---

## 📚 Additional Resources

### Where to Find Lancia Delta Data:
1. **Wikipedia**: https://en.wikipedia.org/wiki/Lancia_Delta
2. **Automobile Catalog**: https://www.automobile-catalog.com/car/1992/lancia_delta_hf_integrale.html
3. **Ultimate Specs**: https://www.ultimatespecs.com/car-specs/Lancia/
4. **Racing Setup Sheets**: Search "Lancia Delta Integrale rally setup"
5. **Forums**: lanciaforum.com, reddit.com/r/lancia

### Generic Car Physics Values (if you can't find exact data):
- **Sporty AWD weight distribution**: 55-58% front
- **Turbocharged torque curve**: Peak at 2000-3000 RPM
- **Street tire grip**: Peak Mu = 1.0-1.2
- **Sporty car steering ratio**: 12-16:1
- **AWD drivetrain efficiency**: 85-90%

---

## 🚀 You're Ready!

This should give you a fully functional, realistic-feeling Lancia Delta with per-wheel physics. Start with the real-world data, test drive, then tune to taste!

**Estimated Total Setup Time**: 30-45 minutes
- Research: 15-20 min
- Unity setup: 15-20 min
- Testing: 5-10 min

Good luck! 🏁
