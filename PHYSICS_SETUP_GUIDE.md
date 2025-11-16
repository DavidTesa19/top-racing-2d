# Per-Wheel Physics System - Setup & Testing Guide

## 🎯 What Was Implemented

We've created a complete **simcade per-wheel tire physics system** for your 2D top-down racing game that includes:

### Core Components:
1. **WheelPhysics2D** - Individual wheel physics with slip calculations
2. **TireModel2D** - Simplified Pacejka-style tire force model
3. **DifferentialPart** - RWD/FWD/AWD torque distribution with LSD support
4. **Extended Parts** - Enhanced BodyPart, SteeringPart, WheelsPart with physics properties
5. **CarPhysics2D Integration** - Seamless integration with your existing system
6. **Debug Tools** - Gizmos visualization and UI telemetry panel

### Key Features:
- ✅ Per-wheel force application
- ✅ Realistic tire slip (lateral + longitudinal)
- ✅ Dynamic load transfer (2D simplified)
- ✅ Friction circle limiting
- ✅ Multiple drive types (RWD/FWD/AWD)
- ✅ Differential types (Open/LSD/Locked)
- ✅ **Maintains backward compatibility** - can toggle on/off!

---

## 🛠️ Setup Instructions

### Step 1: Create Wheel GameObjects

For each car that will use the new physics:

1. **Create 4 empty GameObjects** as children of your car:
   - `Wheel_FrontLeft`
   - `Wheel_FrontRight`
   - `Wheel_RearLeft`
   - `Wheel_RearRight`

2. **Position them** at the actual wheel locations:
   - Use your existing tire visual positions as reference
   - Make sure they're in the correct corners of the car

3. **Add WheelPhysics2D component** to each:
   ```
   Right-click each wheel GameObject
   → Add Component
   → Search "WheelPhysics2D"
   ```

4. **Configure each wheel** in the Inspector:
   - **Front Left**: Position = FrontLeft
   - **Front Right**: Position = FrontRight
   - **Rear Left**: Position = RearLeft
   - **Rear Right**: Position = RearRight

---

### Step 2: Create DifferentialPart Asset

1. **Create a new ScriptableObject**:
   ```
   Right-click in Project window (Assets/Scripts or Parts folder)
   → Create → C# Script
   → Name it something like "RWD_OpenDiff" or "AWD_LSD"
   ```

2. **Make it a MonoBehaviour** and attach to a GameObject:
   - Create empty GameObject: `DifferentialPart_RWD`
   - Add Component → Search "DifferentialPart"

3. **Configure the differential**:
   
   **For RWD (Rear-Wheel Drive):**
   - Drive Type: `RWD`
   - Differential Type: `Open` (for street cars) or `LimitedSlip` (for sports cars)
   - Locking Coefficient: `0.3` (if LSD)

   **For FWD (Front-Wheel Drive):**
   - Drive Type: `FWD`
   - Differential Type: `Open`

   **For AWD (All-Wheel Drive):**
   - Drive Type: `AWD`
   - AWD Front Bias: `0.4` (40% front, 60% rear - typical)
   - Differential Type: `LimitedSlip`
   - Locking Coefficient: `0.4`

4. **Save as Prefab** for reuse

---

### Step 3: Configure CarPhysics2D

1. **Select your car GameObject** with CarPhysics2D component

2. **Assign the wheel references** in the "Wheel Transforms" section:
   - Wheel Front Left → Drag the FL wheel GameObject
   - Wheel Front Right → Drag the FR wheel GameObject
   - Wheel Rear Left → Drag the RL wheel GameObject
   - Wheel Rear Right → Drag the RR wheel GameObject

3. **Assign the differential** (if using):
   - Add your DifferentialPart to the `Differential Part` slot
   - Or add it to the `Differential Part List` array

4. **Configure tire parameters** in WheelsPart:
   ```
   Peak Slip Angle Deg: 10
   Peak Slip Ratio: 0.12
   Tire Peak Mu: 1.1
   Tire Slide Mu: 0.85
   Load Sensitivity: 0.15
   Tire Stiffness: 15
   Rolling Resistance Coef: 0.012
   ```

---

### Step 4: Configure WheelsPart

Your WheelsPart now has tire model properties. Configure these:

```
Peak Slip Angle Deg: 10
Peak Slip Ratio: 0.12
Tire Peak Mu: 1.1
Tire Slide Mu: 0.85
Load Sensitivity: 0.15
Tire Stiffness: 15
Rolling Resistance Coef: 0.012
```

---

### Step 5: Configure BodyPart

Your BodyPart now has new 2D physics properties. Configure these:

```
Moment Of Inertia: 1500 (will auto-calculate if left default)
Center Of Gravity X: 0 (centered)
Center Of Gravity Y: -0.1 (slightly toward rear)
Front Weight Distribution: 0.50 (50/50 split, 0.52 for front-heavy)
CG Height For Load Transfer: 0.35 (meters)
```

For specific cars:
- **Front-engine RWD sports car**: Front Weight = 0.52
- **Mid-engine supercar**: Front Weight = 0.45
- **Front-engine FWD**: Front Weight = 0.60

---

### Step 6: Configure SteeringPart

New steering geometry parameters:

```
Steering Ratio: 15 (realistic)
Max Steering Angle Deg: 35
Toe Angle Front Deg: 0 (neutral)
Toe Angle Rear Deg: 0.2 (slight toe-in for stability)
Self Align Torque Coef: 0.5
Speed Steering Reduction: 1.0
```

---

### Step 7: Enable Per-Wheel Physics

1. **In CarPhysics2D Inspector**:
   - Find "Use Per Wheel Physics" checkbox
   - **Check it** to enable the new system

2. **Add DifferentialPart** to the car parts:
   - Find "Differential Part List"
   - Add your differential asset(s)
   - Set `Differential Part Index` to 0 (or your chosen differential)

3. **Press Play and test!**

3. **Handling Mode**:
   - Set to `SemiRealistic` (recommended for new physics)

---

### Step 7: Setup Debug UI (Optional but Recommended)

1. **Create UI Canvas** (if you don't have one):
   ```
   Right-click in Hierarchy
   → UI → Canvas
   ```

2. **Add TextMeshPro text**:
   ```
   Right-click Canvas
   → UI → Text - TextMeshPro
   → Name it "DebugText"
   ```

3. **Position it** (top-left corner):
   - Anchor: Top-Left
   - Position: X=10, Y=-10
   - Width: 600, Height: 800
   - Font Size: 14
   - Alignment: Top-Left

4. **Add CarPhysicsDebugUI component** to Canvas:
   ```
   Select Canvas
   → Add Component → "CarPhysicsDebugUI"
   ```

5. **Assign references**:
   - Car: Drag your car GameObject
   - Debug Text: Drag the TextMeshPro component
   - Debug Canvas: Drag the Canvas GameObject

6. **Configure**:
   - Show Debug: ✓
   - Update Rate: 0.1
   - Toggle Key: F3

---

## 🧪 Testing Procedure

### Phase 1: Basic Functionality Test

1. **Enter Play Mode**
2. **Check Console** for:
   - "Per-wheel physics initialized successfully!" ✓
   - No errors
3. **Drive forward slowly**:
   - Car should accelerate normally
   - No jittering or instability
4. **Press F3** to show debug UI
5. **Verify data is updating**:
   - Wheel loads should be ~2500N each (for 1000kg car)
   - Slip angles near 0° when driving straight
   - Speed matches expected

### Phase 2: Steering Test

1. **Drive at moderate speed** (50-80 km/h)
2. **Turn gently left/right**:
   - Car should turn smoothly
   - Inside wheels should show higher slip angles
   - Outside wheels should show higher load
3. **Check Gizmos in Scene view**:
   - Green lines = wheel heading
   - Blue lines = velocity
   - Red lines = tire forces
   - Yellow circles = load (larger = more load)

### Phase 3: Acceleration Comparison

**Important**: Validate that performance matches your original system!

1. **Note current 0-100 time** from your CarPhysics2D stats
2. **Test with new physics**:
   - Should be similar (within 10%)
3. **If slower**, adjust:
   - Increase `tirePeakMu` slightly (1.1 → 1.15)
   - Increase `tireStiffness` (15 → 18)
4. **If too fast**, decrease those values

### Phase 4: Handling Balance Test

1. **Enter a corner at speed**
2. **Observe behavior**:
   - **Understeer** (won't turn enough):
     - Increase front tire grip or decrease rear
     - Shift weight forward (frontWeightDistribution → 0.48)
   - **Oversteer** (tail slides out):
     - Increase rear tire grip
     - Shift weight rearward (frontWeightDistribution → 0.52)
     - Or use LSD with higher locking coefficient

### Phase 5: Drift Test

1. **Drive fast and turn hard** (or use handbrake if you have it)
2. **Car should**:
   - Slide predictably
   - Be controllable with steering/throttle
   - Show high slip angles in debug UI
3. **Tune drift feel**:
   - **Too slidey**: Increase `tirePeakMu`
   - **Too grippy**: Decrease `tirePeakMu` or increase `peakSlipAngleDeg`
   - **Snappy/unpredictable**: Decrease `tireStiffness`

---

## 🎛️ Tuning Guide

### For Different Car Types:

#### **Sporty RWD (e.g., BMW M3)**
```
BodyPart:
  - Front Weight Distribution: 0.50
  - CG Height: 0.32

WheelsPart:
  - Tire Peak Mu: 1.15
  - Peak Slip Angle: 10°
  - Tire Stiffness: 17

DifferentialPart:
  - Drive Type: RWD
  - Differential Type: LimitedSlip
  - Locking Coefficient: 0.4
```

#### **Grippy AWD (e.g., Subaru WRX)**
```
BodyPart:
  - Front Weight Distribution: 0.55
  - CG Height: 0.38

WheelsPart:
  - Tire Peak Mu: 1.10
  - Peak Slip Angle: 9°
  - Tire Stiffness: 15

DifferentialPart:
  - Drive Type: AWD
  - AWD Front Bias: 0.45
  - Differential Type: LimitedSlip
  - Locking Coefficient: 0.5
```

#### **Drifty RWD (e.g., Nissan Silvia)**
```
BodyPart:
  - Front Weight Distribution: 0.52
  - CG Height: 0.35

WheelsPart:
  - Tire Peak Mu: 1.05 (less grip = more drift)
  - Peak Slip Angle: 12° (wider slip range)
  - Tire Stiffness: 13 (more progressive)

DifferentialPart:
  - Drive Type: RWD
  - Differential Type: Locked (for drift)
```

---

## 🐛 Troubleshooting

### Problem: Car doesn't move
- ✓ Check `usePerWheelPhysics` is enabled
- ✓ Check wheel references are assigned in WheelsPart
- ✓ Check differential is assigned and configured
- ✓ Check console for initialization message

### Problem: Car spins out immediately
- Reduce `tirePeakMu` (try 0.9)
- Increase `tireStiffness` (try 18-20)
- Check CG position isn't too far back
- Use LSD instead of Open differential

### Problem: Car won't turn
- Check front wheels have `isSteeringWheel = true`
- Increase `maxSteeringAngleDeg`
- Check steering input is being received
- Reduce `speedSteeringReduction`

### Problem: Performance is worse than before
- Increase `tirePeakMu` to 1.2
- Increase `tireStiffness`
- Check wheel loads are reasonable (2000-3000N per wheel)
- Verify differential is distributing torque correctly

### Problem: Jittery/unstable at high speed
- Increase `tireStiffness`
- Reduce `loadSensitivity`
- Check `cgHeightForLoadTransfer` isn't too high
- Smooth out steering input

---

## 🎮 Quick Start (TL;DR)

1. Create 4 wheel GameObjects with WheelPhysics2D
2. Create DifferentialPart with RWD/Open settings
3. Assign wheels to WheelsPart
4. Set BodyPart: frontWeightDistribution=0.5, cgHeight=0.35
5. Set WheelsPart: peakMu=1.1, stiffness=15
6. Enable `usePerWheelPhysics` in CarPhysics2D
7. Test drive!
8. Press F3 for debug info
9. Tune parameters until it feels good

---

## 📊 Expected Results

With default parameters, you should get:
- ✅ Similar 0-100 times to arcade mode
- ✅ Smooth, predictable handling
- ✅ Controllable drifts
- ✅ Realistic weight transfer feel
- ✅ Different feel for RWD vs FWD vs AWD

---

## 💡 Tips

- **Start with one car** - get it feeling good, then copy settings
- **Use Scene View gizmos** - visual feedback is invaluable
- **Watch debug UI** - especially slip angles and loads
- **Tune incrementally** - small changes, test, repeat
- **Test on different tracks** - tight corners, fast straights, etc.

---

## 🔄 Switching Back to Arcade Mode

If you want to go back to the original physics:
1. Uncheck `Use Per Wheel Physics` in CarPhysics2D
2. Done! Original system still works perfectly.

---

## 📝 Next Steps

Once you have the basics working:
1. Create differential presets for different car types
2. Tune each car individually for unique feel
3. Add more advanced features (temperature, wear, etc.)
4. Create handling presets (Sport/Comfort/Drift)
5. Fine-tune for AI if you have AI drivers

Good luck and happy tuning! 🏎️💨
