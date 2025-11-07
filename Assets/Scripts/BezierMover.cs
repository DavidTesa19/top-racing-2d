using UnityEngine;

[RequireComponent(typeof(Transform))]
public class BezierMover : MonoBehaviour
{
    [SerializeField] private Transform[] controlPoints;
    [SerializeField] private float duration = 2f;
    [SerializeField] private bool loop = false;
    [SerializeField, Range(4, 100)] private int gizmoSegments = 20;

    private float elapsed;

    private void Update()
    {
        if (controlPoints == null || controlPoints.Length < 2)
            return;

        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);
        transform.position = GetBezierPoint(t);

        if (t >= 1f && loop)
            elapsed = 0f;
    }

    private Vector3 GetBezierPoint(float t)
    {
        Vector3[] points = new Vector3[controlPoints.Length];
        for (int i = 0; i < controlPoints.Length; i++)
            points[i] = controlPoints[i].position;

        return DeCasteljau(points, t);
    }

    private Vector3 DeCasteljau(Vector3[] pts, float t)
    {
        int n = pts.Length;
        if (n == 1)
            return pts[0];

        Vector3[] next = new Vector3[n - 1];
        for (int i = 0; i < n - 1; i++)
            next[i] = Vector3.Lerp(pts[i], pts[i + 1], t);

        return DeCasteljau(next, t);
    }

    // Draw the Bezier curve in the Scene view
    private void OnDrawGizmos()
    {
        if (controlPoints == null || controlPoints.Length < 2)
            return;

        Gizmos.color = Color.green;
        Vector3 prevPoint = controlPoints[0].position;
        for (int i = 1; i <= gizmoSegments; i++)
        {
            float t = i / (float)gizmoSegments;
            Vector3 point = GetBezierPoint(t);
            Gizmos.DrawLine(prevPoint, point);
            prevPoint = point;
        }
    }
}
