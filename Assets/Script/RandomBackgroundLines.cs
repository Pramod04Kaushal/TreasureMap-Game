
using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class RandomBackgroundLines : MaskableGraphic
{
    [Header("Line Settings")]
    [Range(5, 100)]
    public int lineCount = 35;

    public float minLineLength = 40f;
    public float maxLineLength = 160f;

    [Range(0.5f, 8f)]
    public float lineWidth = 1.5f;

    [Range(0f, 1f)]
    public float opacity = 0.2f;

    [Header("Line Appearance")]
    public Color lineColor = Color.black;

    [Range(0f, 1f)]
    public float curveAmount = 0.5f;

    [Range(4, 30)]
    public int segmentsPerLine = 15;

    [Header("Composition")]
    public bool keepCenterClear = true;

    [Range(0.1f, 0.4f)]
    public float clearAreaWidth = 0.36f;

    [Range(0.3f, 1f)]
    public float clearAreaHeight = 0.8f;

    [Header("Randomization")]
    public int randomSeed = 12345;

    private System.Random random;

    protected override void Awake()
    {
        base.Awake();
        raycastTarget = false;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        raycastTarget = false;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        Rect rect = GetPixelAdjustedRect();

        if (rect.width <= 0 || rect.height <= 0)
            return;

        random = new System.Random(
            randomSeed == 0 ? Environment.TickCount : randomSeed
        );

        for (int i = 0; i < lineCount; i++)
        {
            GenerateLine(vh, rect);
        }
    }


    private void GenerateLine(VertexHelper vh, Rect rect)
    {
        // Generate points across the entire background.
        float margin = maxLineLength;

        Vector2 p0 = new Vector2(
            RandomRange(rect.xMin - margin, rect.xMax + margin),
            RandomRange(rect.yMin - margin, rect.yMax + margin)
        );

        float angle = RandomRange(0f, Mathf.PI * 2f);
        float length = RandomRange(minLineLength, maxLineLength);

        Vector2 direction = new Vector2(
            Mathf.Cos(angle),
            Mathf.Sin(angle)
        );

        Vector2 p3 = p0 + direction * length;

        Vector2 perpendicular = new Vector2(
            -direction.y,
            direction.x
        );

        float curve = RandomRange(-1f, 1f) *
                      curveAmount * length;

        Vector2 p1 = Vector2.Lerp(p0, p3, 0.33f)
                     + perpendicular * curve;

        Vector2 p2 = Vector2.Lerp(p0, p3, 0.66f)
                     - perpendicular * curve * 0.5f;

        Vector2 previousPoint = p0;

        for (int i = 1; i <= segmentsPerLine; i++)
        {
            float t = i / (float)segmentsPerLine;

            Vector2 currentPoint = CalculateBezier(
                p0, p1, p2, p3, t
            );

            Vector2 midpoint = (previousPoint + currentPoint) * 0.5f;

            if (rect.Contains(midpoint))
            {
                if (!keepCenterClear ||
                    !IsInsideClearArea(midpoint, rect))
                {
                    AddLineSegment(vh, previousPoint, currentPoint);
                }
            }

            previousPoint = currentPoint;
        }
    }


    private Vector2 CalculateBezier(
        Vector2 p0,
        Vector2 p1,
        Vector2 p2,
        Vector2 p3,
        float t)
    {
        float u = 1f - t;

        return u * u * u * p0
             + 3f * u * u * t * p1
             + 3f * u * t * t * p2
             + t * t * t * p3;
    }

    private void AddLineSegment(
        VertexHelper vh,
        Vector2 start,
        Vector2 end)
    {
        Vector2 direction = (end - start).normalized;

        Vector2 perpendicular = new Vector2(
            -direction.y,
            direction.x
        ) * (lineWidth * 0.5f);

        Color finalColor = lineColor;
        finalColor.a *= opacity;

        UIVertex vertex = UIVertex.simpleVert;
        vertex.color = finalColor;

        UIVertex[] quad = new UIVertex[4];

        quad[0] = vertex;
        quad[0].position = start - perpendicular;

        quad[1] = vertex;
        quad[1].position = start + perpendicular;

        quad[2] = vertex;
        quad[2].position = end + perpendicular;

        quad[3] = vertex;
        quad[3].position = end - perpendicular;

        vh.AddUIVertexQuad(quad);
    }

    private Vector2 GetRandomPosition(Rect rect)
    {
        return new Vector2(
            RandomRange(rect.xMin, rect.xMax),
            RandomRange(rect.yMin, rect.yMax)
        );
    }

    private bool IsInsideClearArea(Vector2 point, Rect rect)
    {
        float centerX = rect.center.x;
        float centerY = rect.center.y;

        float halfWidth = rect.width * clearAreaWidth * 0.5f;
        float halfHeight = rect.height * clearAreaHeight * 0.5f;

        return point.x > centerX - halfWidth &&
               point.x < centerX + halfWidth &&
               point.y > centerY - halfHeight &&
               point.y < centerY + halfHeight;
    }

    private float RandomRange(float min, float max)
    {
        return min + (float)random.NextDouble() * (max - min);
    }

    [ContextMenu("Regenerate Background")]
    public void RegenerateBackground()
    {
        randomSeed = UnityEngine.Random.Range(1, int.MaxValue);
        SetVerticesDirty();
    }

    protected override void OnValidate()
    {
        base.OnValidate();

        if (Application.isPlaying || !gameObject.activeInHierarchy)
            return;

        SetVerticesDirty();
    }
}
