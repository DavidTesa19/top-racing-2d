using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Shared helper for spawning and aligning wheel transforms based on real vehicle geometry.
/// Keeps runtime (CarPhysics2D) and editor tooling (WheelSetupWizard) in sync.
/// </summary>
public static class WheelPlacementUtility
{
    public struct WheelGeometrySpec
    {
        public float wheelbaseMeters;
        public float frontTrackMeters;
        public float rearTrackMeters;
        public float frontAxlePercent;
    }

    private static readonly string[] WheelObjectNames =
    {
        "Wheel_FrontLeft",
        "Wheel_FrontRight",
        "Wheel_RearLeft",
        "Wheel_RearRight"
    };

    public static WheelGeometrySpec CreateSpecFromBody(BodyPart body)
    {
        WheelGeometrySpec spec = new WheelGeometrySpec
        {
            wheelbaseMeters = body != null ? body.GetWheelbaseMeters() : 2.48f,
            frontTrackMeters = body != null ? body.GetFrontTrackMeters() : 1.46f,
            rearTrackMeters = body != null ? body.GetRearTrackMeters() : 1.46f,
            frontAxlePercent = body != null ? body.GetFrontAxlePercent01() : 0.42f
        };

        return ClampSpec(spec);
    }

    public static WheelGeometrySpec ClampSpec(WheelGeometrySpec spec)
    {
        spec.wheelbaseMeters = Mathf.Max(0.5f, spec.wheelbaseMeters);
        spec.frontTrackMeters = Mathf.Max(0.5f, spec.frontTrackMeters);
        spec.rearTrackMeters = Mathf.Max(0.5f, spec.rearTrackMeters);
        spec.frontAxlePercent = Mathf.Clamp01(spec.frontAxlePercent);
        return spec;
    }

    public static Vector3[] CalculateWheelPositions(WheelGeometrySpec spec)
    {
        spec = ClampSpec(spec);

        float halfWheelbase = spec.wheelbaseMeters * 0.5f;
        float frontBias = spec.frontAxlePercent - 0.5f; // negative = axle closer to rear
        float frontOffset = halfWheelbase + frontBias * spec.wheelbaseMeters;
        float rearOffset = frontOffset - spec.wheelbaseMeters;

        Vector3[] positions = new Vector3[4];
        positions[(int)WheelPhysics2D.WheelPosition.FrontLeft] = new Vector3(-spec.frontTrackMeters * 0.5f, frontOffset, 0f);
        positions[(int)WheelPhysics2D.WheelPosition.FrontRight] = new Vector3(spec.frontTrackMeters * 0.5f, frontOffset, 0f);
        positions[(int)WheelPhysics2D.WheelPosition.RearLeft] = new Vector3(-spec.rearTrackMeters * 0.5f, rearOffset, 0f);
        positions[(int)WheelPhysics2D.WheelPosition.RearRight] = new Vector3(spec.rearTrackMeters * 0.5f, rearOffset, 0f);
        return positions;
    }

    /// <summary>
    /// Regenerates wheel transforms underneath the target car based on BodyPart + WheelsPart settings.
    /// Returns true if any wheel was moved or replaced.
    /// </summary>
    public static bool RebuildWheelGeometry(CarPhysics2D car, BodyPart body, WheelsPart wheelsPart, bool forcePrefabSwap)
    {
        if (car == null)
        {
            Debug.LogWarning("WheelPlacementUtility: Cannot rebuild wheels without a CarPhysics2D reference.");
            return false;
        }

        if (body == null)
        {
            Debug.LogWarning($"{car.name}: WheelPlacementUtility requires a BodyPart to derive wheel geometry.");
            return false;
        }

        WheelGeometrySpec spec = CreateSpecFromBody(body);
        Vector3[] wheelPositionsMeters = CalculateWheelPositions(spec);

        bool replacePrefabs = forcePrefabSwap || (wheelsPart != null && wheelsPart.regenerateExistingWheels);
        Vector3 additionalOffsetMeters = wheelsPart != null ? wheelsPart.wheelVisualOffsetMeters : Vector3.zero;
        Vector3 additionalOffsetLocal = ConvertMetersToLocal(additionalOffsetMeters, car.transform);

        Transform[] resultingTransforms = new Transform[4];
        bool changed = false;

        for (int i = 0; i < wheelPositionsMeters.Length; i++)
        {
            WheelPhysics2D.WheelPosition position = (WheelPhysics2D.WheelPosition)i;
            Transform current = GetWheelTransform(car, position);

            if (current == null)
            {
                current = FindChildByName(car.transform, WheelObjectNames[i]);
            }

            bool needsNewInstance = current == null || replacePrefabs;

            if (needsNewInstance && current != null)
            {
                SafeDestroy(current.gameObject);
                current = null;
            }

            if (needsNewInstance)
            {
                current = SpawnWheelForPosition(car, wheelsPart, position);
                changed = true;
            }

            if (current == null)
            {
                continue;
            }

            Vector3 localPos = ConvertMetersToLocal(wheelPositionsMeters[i], car.transform) + additionalOffsetLocal;
            current.localPosition = localPos;
            current.localRotation = Quaternion.identity;

            WheelPhysics2D wheelPhysics = current.GetComponent<WheelPhysics2D>();
            if (wheelPhysics == null)
            {
                wheelPhysics = current.gameObject.AddComponent<WheelPhysics2D>();
            }
            wheelPhysics.position = position;
            wheelPhysics.isSteeringWheel = position == WheelPhysics2D.WheelPosition.FrontLeft || position == WheelPhysics2D.WheelPosition.FrontRight;

            resultingTransforms[i] = current;
        }

        AssignWheelReferences(car, resultingTransforms);
        UpdateWheelsPartTires(wheelsPart, resultingTransforms);

        return changed;
    }

    static Vector3 ConvertMetersToLocal(Vector3 meters, Transform parent)
    {
        if (parent == null)
        {
            return meters;
        }

        Vector3 scale = parent.localScale;
        float x = Mathf.Approximately(scale.x, 0f) ? meters.x : meters.x / scale.x;
        float y = Mathf.Approximately(scale.y, 0f) ? meters.y : meters.y / scale.y;
        float z = Mathf.Approximately(scale.z, 0f) ? meters.z : meters.z / scale.z;
        return new Vector3(x, y, z);
    }

    static Transform GetWheelTransform(CarPhysics2D car, WheelPhysics2D.WheelPosition position)
    {
        switch (position)
        {
            case WheelPhysics2D.WheelPosition.FrontLeft:
                return car.wheelFrontLeft;
            case WheelPhysics2D.WheelPosition.FrontRight:
                return car.wheelFrontRight;
            case WheelPhysics2D.WheelPosition.RearLeft:
                return car.wheelRearLeft;
            case WheelPhysics2D.WheelPosition.RearRight:
                return car.wheelRearRight;
            default:
                return null;
        }
    }

    static Transform FindChildByName(Transform parent, string childName)
    {
        if (parent == null)
        {
            return null;
        }

        Transform child = parent.Find(childName);
        return child;
    }

    static Transform SpawnWheelForPosition(CarPhysics2D car, WheelsPart wheelsPart, WheelPhysics2D.WheelPosition position)
    {
        string wheelName = WheelObjectNames[(int)position];
        GameObject prefab = wheelsPart != null ? wheelsPart.GetPrefabForPosition(position) : null;
        GameObject wheelGO = null;

        if (prefab != null)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                wheelGO = (GameObject)PrefabUtility.InstantiatePrefab(prefab, car.transform);
            }
            else
#endif
            {
                wheelGO = Object.Instantiate(prefab, car.transform);
            }
        }
        else
        {
            wheelGO = new GameObject(wheelName);
            wheelGO.transform.SetParent(car.transform, false);
        }

        wheelGO.name = wheelName;
        Transform wheelTransform = wheelGO.transform;

        if (prefab == null)
        {
            wheelTransform.localScale = Vector3.one;
        }

        if (wheelsPart != null)
        {
            Vector3 scaleMultiplier = wheelsPart.wheelPrefabScale;
            if (scaleMultiplier == Vector3.zero)
            {
                scaleMultiplier = Vector3.one;
            }
            wheelTransform.localScale = Vector3.Scale(wheelTransform.localScale, scaleMultiplier);
        }

        return wheelTransform;
    }

    static void AssignWheelReferences(CarPhysics2D car, Transform[] wheels)
    {
        if (car == null || wheels == null || wheels.Length != 4)
        {
            return;
        }

        car.wheelFrontLeft = wheels[(int)WheelPhysics2D.WheelPosition.FrontLeft];
        car.wheelFrontRight = wheels[(int)WheelPhysics2D.WheelPosition.FrontRight];
        car.wheelRearLeft = wheels[(int)WheelPhysics2D.WheelPosition.RearLeft];
        car.wheelRearRight = wheels[(int)WheelPhysics2D.WheelPosition.RearRight];
    }

    static void UpdateWheelsPartTires(WheelsPart wheelsPart, Transform[] wheels)
    {
        if (wheelsPart == null || wheels == null)
        {
            return;
        }

        if (wheelsPart.tires == null || wheelsPart.tires.Length != 4)
        {
            wheelsPart.tires = new GameObject[4];
        }

        for (int i = 0; i < 4; i++)
        {
            wheelsPart.tires[i] = wheels[i] != null ? wheels[i].gameObject : null;
        }
    }

    static void SafeDestroy(Object obj)
    {
        if (obj == null)
        {
            return;
        }

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            Object.DestroyImmediate(obj);
            return;
        }
#endif
        Object.Destroy(obj);
    }
}
