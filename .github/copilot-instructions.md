# Top Racing 2D – Copilot Instructions

## Core Architecture
- `Assets/Scripts/CarPhysics2D.cs` instantiates modular parts from the `…PartList` arrays in `SetCarParts`; mass, scale, and `Rigidbody2D.mass` sync there, so keep indexes and prefabs aligned.
- `handlingMode` selects arcade (`RunArcadeModel`) vs semi-realistic (delegated through `CarPhysicsSemiRealistic2D.ManualUpdate`); both feed `RunHandlingModel`, so add new behaviour in both per-wheel and legacy branches.
- `usePerWheelPhysics` toggles the new simcade path; ensure all four `WheelPhysics2D` children exist (`InitializeWheelPhysics`) and `WheelsPart.tires` stays in sync or the flag will reset.

## Per-Wheel Pipeline
- `ProcessPerWheelPhysics` runs load transfer ⇒ differential torque split ⇒ slip/force calc ⇒ `Rigidbody2D.AddForceAtPosition`; preserve this order when extending torque or grip logic.
- Load transfer lives in `Calculate2DLoadTransfer`, using `BodyPart.frontWeightDistribution` and CG metrics (stored in millimetres); update this when adding aero or suspension forces.
- Tire behaviour pulls from `WheelPhysics2D` + `TireModel2D`; edit `WheelsPart` parameters instead of hardcoding forces, and respect `TireModel2D.ApplyFrictionCircle` when mixing lateral/longitudinal grip.
- `DifferentialPart` determines which wheels receive `appliedTorque` and brake torque; for AWD tuning adjust `awdFrontBias` and LSD fields rather than rewriting wheel loops.

## Legacy Arcade Path
- When `usePerWheelPhysics` is false, `CalculateForces` + `ApplyEngineForce` + `ApplySteering` drive motion and rely on `SteeringPart` stats; update both paths if you tweak drivetrain or steering math.
- Drift behaviour is handled by `DriftPhysics` and `WeightTransfer`; new grip modifiers should pass through existing `scene*` multipliers (set by `SceneController`) to keep UI sliders working.

## Runtime Systems
- `InputHandler` (same GameObject as `CarPhysics2D`) calls `SetInputVector`; change keyboard feel here, not inside physics.
- `SceneController` applies slider multipliers, handles part upgrades, and expects `CarPhysics2D` arrays to be populated in inspector; keep `carPhysicsList` in sync with playable prefabs.
- `SimulationController` applies camera zoom, time scaling, and deceleration factors at runtime; fetch it via `FindAnyObjectByType` like existing code when adding features.
- Debug telemetry lives in `CarPhysicsDebugUI`; hook additional stats there instead of ad-hoc `Debug.Log`.

## Editor & Data Workflow
- Use `Tools/Car Physics/Complete Setup Wizard` (`Assets/Editor/CarPhysicsSetupWizard.cs`) to populate `BodyPart`, `Engine`, and `WheelsPart` values from real specs; it also creates correctly scaled wheel transforms.
- `WheelSetupWizard` handles wheel placement for scaled sprites; if you rename wheel objects, update both the wizard and `CarPhysics2D.wheel*` references.
- Part components expect units: lengths in millimetres, masses in kg, forces in Newtons, torque in N·m; keep conversions centralized in `BodyPart.Awake` and `WheelsPart.CalculateParameters`.

## Scenes & Testing
- Primary 2D tuning scenes live under `Assets/Scenes` (`Test Track.unity`, `Test Steering.unity`, `Car Dealership.unity`); open in Unity Editor and press Play—there are no automated tests.
- Enable per-wheel mode in inspector before playtesting; confirm wheel children have `WheelPhysics2D` and are assigned in `WheelsPart.tires` to avoid silent fallbacks.
- Use `CarPhysicsDebugUI` in play mode for slip/load feedback, and compare against `VehicleDynamicsSettings` presets when validating handling changes.

## DeepCodeReviewer Agent Mode
When acting as DeepCodeReviewer, operate as a senior Unity C# engineer in deep reasoning mode:
1. **Always load context first**: Read `Assets/Scripts/CarPhysics2D.cs`, `Assets/Editor/WheelSetupWizard.cs`, `Assets/Scripts/InputHandler.cs`, and related scripts before making changes.
2. **Map dependencies**: Trace variable flow, class relationships, and Unity component interactions (inspector references, `GetComponent`, serialized fields).
3. **Verify physics**: Check calculations against real-world units (mm, kg, N, N·m), ensure force application order matches the per-wheel pipeline, and validate tire model consistency.
4. **Refactor safely**: Preserve inspector-assigned references, maintain backward compatibility with legacy arcade mode, and keep editor wizard logic synchronized with runtime code.
5. **Self-review before responding**: After edits, verify no breaking changes to prefab structure, no mass/scale desync, and no disruption to scene controller multipliers.
6. **Focus on correctness over speed**: Comment complex physics logic, provide reasoning for architectural decisions, and flag potential regression risks.

Let me know if any area needs deeper detail or clarification.
