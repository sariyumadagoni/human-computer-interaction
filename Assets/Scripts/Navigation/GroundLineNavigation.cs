using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class GroundLineNavigation : MonoBehaviour
{
    private LineRenderer lineRenderer;

    void Awake()
    {
        // Always grab the LineRenderer from this same GameObject
        lineRenderer = GetComponent<LineRenderer>();
    }

    public void DrawPath(Transform[] points)
    {
        if (points == null || points.Length == 0 || lineRenderer == null)
        {
            Debug.LogWarning("GroundLineNavigation: Missing lineRenderer or points.");
            return;
        }

        lineRenderer.positionCount = points.Length;

        for (int i = 0; i < points.Length; i++)
        {
            Vector3 pos = points[i].position;
            pos.y += 0.05f; // Lift slightly above ground to avoid z-fighting
            lineRenderer.SetPosition(i, pos);
        }

        Debug.Log("Painted path drawn through " + points.Length + " waypoints.");
    }

    public void ClearPath()
    {
        if (lineRenderer != null)
            lineRenderer.positionCount = 0;
    }
}
