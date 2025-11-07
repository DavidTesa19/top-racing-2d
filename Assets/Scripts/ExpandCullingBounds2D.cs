using UnityEngine;

[ExecuteAlways]
public class ExpandCullingBounds2D : MonoBehaviour
{

    public float sizeBounds;

    public Vector2 extraBoundsSize = new Vector2(50, 50);
    public Sprite transparentSprite; // assign a small transparent sprite

    void Start()
    {

        if (transparentSprite == null)
        {
            Debug.LogWarning("Assign a transparent sprite to Expand2DCullingBounds.");
            return;
        }

        GameObject dummy = new GameObject("BoundsExpander");
        dummy.transform.SetParent(transform);
        dummy.transform.localPosition = Vector3.zero;

        var sr = dummy.AddComponent<SpriteRenderer>();
        sr.sprite = transparentSprite;
        sr.sortingOrder = -9999; // way behind everything
        sr.color = new Color(1, 1, 1, 0); // fully transparent
        sr.drawMode = SpriteDrawMode.Sliced;
        sr.size = extraBoundsSize;
    }
}
