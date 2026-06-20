using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class RingArc : MonoBehaviour
{
    [Header("Arc")]
    public float radius = 2.2f;
    public float startAngle = 0f;
    public float endAngle = 180f;
    public int segments = 80;

    [Header("Line")]
    public float lineWidth = 0.25f;
    public Color lineColor = Color.white;
    public int orderInLayer = 5;

    private LineRenderer lineRenderer;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        SetupLine();
        DrawArc();
    }

    private void OnValidate()
    {
        if (lineRenderer == null)
        {
            lineRenderer = GetComponent<LineRenderer>();
        }

        SetupLine();
        DrawArc();
    }

    private void SetupLine()
    {
        if (lineRenderer == null) return;

        lineRenderer.useWorldSpace = false;
        lineRenderer.loop = false;

        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;

        lineRenderer.startColor = lineColor;
        lineRenderer.endColor = lineColor;

        lineRenderer.sortingOrder = orderInLayer;

        lineRenderer.positionCount = segments + 1;
    }

    private void DrawArc()
    {
        if (lineRenderer == null) return;

        lineRenderer.positionCount = segments + 1;

        for (int i = 0; i <= segments; i++)
        {
            float t = i / (float)segments;
            float angle = Mathf.Lerp(startAngle, endAngle, t);
            float rad = angle * Mathf.Deg2Rad;

            Vector3 position = new Vector3(
                Mathf.Cos(rad) * radius,
                Mathf.Sin(rad) * radius,
                0f
            );

            lineRenderer.SetPosition(i, position);
        }
    }
}