using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LineFlow : MonoBehaviour
{
    public float scrollSpeed = 0.5f;
    private LineRenderer lineRenderer;
    private Material lineMaterial;
    private float offset = 0f;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineMaterial = lineRenderer.material;
    }

    void Update()
    {
        if (lineMaterial != null)
        {
            offset += Time.deltaTime * scrollSpeed;
            lineMaterial.mainTextureOffset = new Vector2(offset, 0);
        }
    }
}
