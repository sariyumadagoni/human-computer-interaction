using UnityEngine;

public class LineGlow : MonoBehaviour
{
    public LineRenderer lineRenderer;
    public Color baseColor = Color.yellow;
    public Color glowColor = Color.white;
    public float pulseSpeed = 2f;

    void Update()
    {
        if (lineRenderer == null) return;

        float t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;
        Color currentColor = Color.Lerp(baseColor, glowColor, t);
        lineRenderer.startColor = currentColor;
        lineRenderer.endColor = currentColor;
    }
}
