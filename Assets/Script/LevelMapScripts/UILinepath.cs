
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class UILinePath : MaskableGraphic
{
    [Header("Road Width")]
    [SerializeField] private float outerWidth = 38f;
    [SerializeField] private float roadWidth = 30f;
    [SerializeField] private float centerWidth = 5f;

    [Header("Road Colors")]
    [SerializeField]
    private Color outerColor =
        new Color(0.30f, 0.17f, 0.09f);

    [SerializeField]
    private Color roadColor =
        new Color(0.91f, 0.78f, 0.49f);

    [SerializeField]
    private Color centerColor =
        new Color(0.25f, 0.65f, 0.20f);

    [Header("Center Dash Settings")]
    [SerializeField] private float dashLength = 18f;
    [SerializeField] private float dashGap = 12f;

    private readonly List<Vector2> points = new();

    public void SetPoints(List<Vector2> newPoints)
    {
        points.Clear();
        points.AddRange(newPoints);

        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        if (points.Count < 2)
            return;

        // 1. Dark outer road border
        AddRibbon(vh, outerWidth, outerColor);

        // 2. Sandy road surface
        AddRibbon(vh, roadWidth, roadColor);

        // 3. Green dashed center marking
        AddDashedCenterLine(vh);
    }

    private void AddRibbon(
        VertexHelper vh,
        float width,
        Color ribbonColor)
    {
        int startIndex = vh.currentVertCount;

        float halfWidth = width * 0.5f;

        for (int i = 0; i < points.Count; i++)
        {
            Vector2 direction;

            if (i == 0)
                direction = points[1] - points[0];
            else if (i == points.Count - 1)
                direction = points[i] - points[i - 1];
            else
                direction = points[i + 1] - points[i - 1];

            direction.Normalize();

            Vector2 normal = new Vector2(
                -direction.y,
                direction.x
            );

            Vector2 offset = normal * halfWidth;

            UIVertex vertex = UIVertex.simpleVert;
            vertex.color = ribbonColor;

            vertex.position = points[i] + offset;
            vh.AddVert(vertex);

            vertex.position = points[i] - offset;
            vh.AddVert(vertex);
        }

        for (int i = 0; i < points.Count - 1; i++)
        {
            int index = startIndex + i * 2;

            vh.AddTriangle(
                index,
                index + 2,
                index + 1
            );

            vh.AddTriangle(
                index + 1,
                index + 2,
                index + 3
            );
        }
    }

    private void AddDashedCenterLine(VertexHelper vh)
    {
        float totalDistance = 0f;

        for (int i = 0; i < points.Count - 1; i++)
        {
            totalDistance += Vector2.Distance(
                points[i],
                points[i + 1]
            );
        }

        float dashSpacing = dashLength + dashGap;

        for (float distance = 0;
             distance < totalDistance;
             distance += dashSpacing)
        {
            Vector2 start = GetPointAtDistance(distance);

            Vector2 end = GetPointAtDistance(
                Mathf.Min(distance + dashLength, totalDistance)
            );

            AddSegment(vh, start, end);
        }
    }

    private Vector2 GetPointAtDistance(float distance)
    {
        for (int i = 0; i < points.Count - 1; i++)
        {
            float segmentLength = Vector2.Distance(
                points[i],
                points[i + 1]
            );

            if (distance <= segmentLength)
            {
                float t = segmentLength > 0
                    ? distance / segmentLength
                    : 0;

                return Vector2.Lerp(
                    points[i],
                    points[i + 1],
                    t
                );
            }

            distance -= segmentLength;
        }

        return points[points.Count - 1];
    }

    private void AddSegment(
        VertexHelper vh,
        Vector2 start,
        Vector2 end)
    {
        Vector2 direction = (end - start).normalized;

        Vector2 normal = new Vector2(
            -direction.y,
            direction.x
        ) * centerWidth * 0.5f;

        int index = vh.currentVertCount;

        UIVertex vertex = UIVertex.simpleVert;
        vertex.color = centerColor;

        vertex.position = start + normal;
        vh.AddVert(vertex);

        vertex.position = start - normal;
        vh.AddVert(vertex);

        vertex.position = end - normal;
        vh.AddVert(vertex);

        vertex.position = end + normal;
        vh.AddVert(vertex);

        vh.AddTriangle(index, index + 1, index + 2);
        vh.AddTriangle(index, index + 2, index + 3);
    }
}
