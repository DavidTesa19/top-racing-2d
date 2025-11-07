using UnityEngine;
using System.Collections.Generic;
using Unity.Mathematics;

[RequireComponent(typeof(CarPhysics2D), typeof(Rigidbody2D))]
public class AiHandler : MonoBehaviour
{
    [Header("Path")]
    public Transform[] controlPoints;         // 4 transforms per cubic Bezier segment
    public bool loopPath = true;              // loop path indefinitely
    [Tooltip("Fixed distance between waypoints (meters)")]
    public float waypointSpacing = 1f;
    [Tooltip("Samples per segment for length estimation")]
    public int estimationSamples = 20;

    [Header("Steering & Speed")]
    public float maxSteerAngle = 45f;
    public float minSteerAngle;
    [Tooltip("Angle above which to fully brake")] public float brakeAngleThreshold = 30f;
    [Tooltip("Angle below which throttle remains full")] public float fullThrottleAngle = 5f;
    [Tooltip("How sharply throttle falls off (higher=sharper)")] public float throttleFalloff = 1f;

    [Header("Dynamic & Lookahead")]
    [Tooltip("Threshold multiplier based on speed")]
    public float waypointThresholdMultiplier = 0.1f;
    [Tooltip("Multiplier for lookahead steps")]
    public float lookaheadStepsMultiplier = 3f;

    private List<Vector2> waypoints = new List<Vector2>();
    private int currentWP = 0;
    private CarPhysics2D carPhy;
    private Rigidbody2D rb;

    void Awake()
    {
        carPhy = GetComponent<CarPhysics2D>();
        rb = GetComponent<Rigidbody2D>();
        BuildWaypoints();
    }

    void BuildWaypoints()
    {
        waypoints.Clear();
        if (controlPoints == null || controlPoints.Length < 4) return;
        int cpCount = controlPoints.Length;
        int maxIdx = loopPath ? cpCount : cpCount - 3;

        for (int i = 0; i + 3 < maxIdx + (loopPath ? 0 : 3); i += 3)
        {
            int[] idxs = {
                i % cpCount,
                (i + 1) % cpCount,
                (i + 2) % cpCount,
                (i + 3) % cpCount
            };
            Vector3 p0 = controlPoints[idxs[0]].position;
            Vector3 p1 = controlPoints[idxs[1]].position;
            Vector3 p2 = controlPoints[idxs[2]].position;
            Vector3 p3 = controlPoints[idxs[3]].position;

            // Estimate cumulative lengths at sample points
            float[] samplesT = new float[estimationSamples + 1];
            Vector3[] samplesPos = new Vector3[estimationSamples + 1];
            float[] cumLength = new float[estimationSamples + 1];

            samplesT[0] = 0f;
            samplesPos[0] = Bezier(p0, p1, p2, p3, 0f);
            cumLength[0] = 0f;

            for (int s = 1; s <= estimationSamples; s++)
            {
                float t = s / (float)estimationSamples;
                samplesT[s] = t;
                Vector3 pos = Bezier(p0, p1, p2, p3, t);
                samplesPos[s] = pos;
                cumLength[s] = cumLength[s - 1] + Vector3.Distance(samplesPos[s - 1], pos);
            }

            float totalLen = cumLength[estimationSamples];
            float dist = 0f;
            while (dist <= totalLen)
            {
                // find segment for current dist
                int si = 0;
                while (si < estimationSamples && cumLength[si] < dist) si++;
                if (si == 0) si = 1;

                // linear interpolate t
                float l0 = cumLength[si - 1];
                float l1 = cumLength[si];
                float t0 = samplesT[si - 1];
                float t1 = samplesT[si];
                float t = Mathf.Lerp(t0, t1, Mathf.InverseLerp(l0, l1, dist));

                Vector3 wp = Bezier(p0, p1, p2, p3, t);
                waypoints.Add(new Vector2(wp.x, wp.y));
                dist += waypointSpacing;
            }
        }
    }

    Vector3 Bezier(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t)
    {
        float u = 1 - t;
        return u * u * u * a
             + 3 * u * u * t * b
             + 3 * u * t * t * c
             + t * t * t * d;
    }

    void FixedUpdate()
    {
        float dynamicThreshold = waypointSpacing + waypointThresholdMultiplier * (carPhy.carVelocityKm / 100f);
        int lookahead = Mathf.RoundToInt(dynamicThreshold * lookaheadStepsMultiplier);

        if (waypoints.Count == 0) return;
        if (currentWP >= waypoints.Count) currentWP = loopPath ? 0 : waypoints.Count - 1;

        Vector2 pos = transform.position;
        Vector2 nextWP = waypoints[currentWP];
        float distNext = Vector2.Distance(pos, nextWP);
        if (distNext < dynamicThreshold)
        {
            currentWP++;
            return;
        }
        Vector2 dirNext = (nextWP - pos).normalized;

        // Steering
        float angNext = Vector2.SignedAngle(transform.up, dirNext);
        float steer = angNext > 0f ? -1f : 1f;
        if(Mathf.Abs(angNext) < minSteerAngle){
            steer = 0;
        }

        // Braking lookahead
        int idx = (currentWP + lookahead) % waypoints.Count;
        Vector2 brakeDir = (waypoints[idx] - pos).normalized;
        float angBrake = Mathf.Abs(Vector2.SignedAngle(transform.up, brakeDir));

        float throttle;
        if (angBrake <= fullThrottleAngle) throttle = 1f;
        else if (angBrake >= brakeAngleThreshold) throttle = -1f;
        else
        {
            float norm = (angBrake - fullThrottleAngle) / (brakeAngleThreshold - fullThrottleAngle);
            throttle = Mathf.Pow(1f - norm, throttleFalloff);
        }

        carPhy.SetInputVector(new Vector2(steer, throttle));
    }

    void OnDrawGizmos()
    {
        if (waypoints.Count == 0) BuildWaypoints();

        Gizmos.color = Color.green;
        for (int i = 0; i < waypoints.Count - 1; i++)
            Gizmos.DrawLine(waypoints[i], waypoints[i + 1]);
        if (loopPath && waypoints.Count > 1)
            Gizmos.DrawLine(waypoints[waypoints.Count - 1], waypoints[0]);

        if (Application.isPlaying)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, waypoints[currentWP]);

            Gizmos.color = Color.blue;
            float dynThresh = waypointSpacing + waypointThresholdMultiplier * (carPhy.carVelocityKm / 100f);
            int lookahead = Mathf.RoundToInt(dynThresh * lookaheadStepsMultiplier);
            int idx = (currentWP + lookahead) % waypoints.Count;
            Gizmos.DrawLine(transform.position, waypoints[idx]);
        }
    }
}