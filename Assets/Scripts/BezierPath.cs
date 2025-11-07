using UnityEngine;
using System.Collections.Generic;

[ExecuteInEditMode]
public class BezierPath : MonoBehaviour
{
    public List<Transform> controlPoints = new List<Transform>();

    public float GetLengthApproximation(int steps = 100)
    {
        float length = 0f;
        Vector3 prev = Evaluate(0f);
        for (int i = 1; i <= steps; i++)
        {
            float t = i / (float)steps;
            Vector3 point = Evaluate(t);
            length += Vector3.Distance(prev, point);
            prev = point;
        }
        return length;
    }

    public Vector3 Evaluate(float t)
    {
        t = Mathf.Clamp01(t);

        if (controlPoints.Count < 4)
            return Vector3.zero;

        int numSegments = (controlPoints.Count - 1) / 3;
        float segmentT = t * numSegments;
        int segIndex = Mathf.Min(Mathf.FloorToInt(segmentT), numSegments - 1);

        float localT = segmentT - segIndex;

        int i = segIndex * 3;
        return CalculateBezierPoint(localT, controlPoints[i].position, controlPoints[i + 1].position, controlPoints[i + 2].position, controlPoints[i + 3].position);
    }

    public Vector3 GetPointAtDistance(float distance, int steps = 200)
    {
        float totalLength = GetLengthApproximation(steps);
        float targetDist = Mathf.Clamp(distance, 0, totalLength);

        float accumulated = 0f;
        Vector3 prev = Evaluate(0f);
        for (int i = 1; i <= steps; i++)
        {
            float t = i / (float)steps;
            Vector3 curr = Evaluate(t);
            float segLen = Vector3.Distance(prev, curr);
            accumulated += segLen;

            if (accumulated >= targetDist)
                return curr;

            prev = curr;
        }
        return Evaluate(1f);
    }

    private Vector3 CalculateBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
    {
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;
        float uuu = uu * u;
        float ttt = tt * t;

        return (uuu * p0) + (3 * uu * t * p1) + (3 * u * tt * p2) + (ttt * p3);
    }

    private void OnDrawGizmos()
    {
        if (controlPoints.Count < 4)
            return;

        Vector3 prev = Evaluate(0f);
        for (int i = 1; i <= 100; i++)
        {
            float t = i / 100f;
            Vector3 point = Evaluate(t);
            Gizmos.color = Color.green;
            Gizmos.DrawLine(prev, point);
            prev = point;
        }
    }
}
