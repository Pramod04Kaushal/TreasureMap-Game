
using System.Collections.Generic;
using UnityEngine;

public class RoadGenerator : MonoBehaviour
{
    [Header("References")]
    public LineRenderer leftLine;
    public LineRenderer rightLine;
    public Transform player;
    public SpawnManager spawnManager;

    [Header("Road Settings")]
    public float segmentLength = 0.5f;
    public float roadWidth = 3f;
    public float minRoadWidth = 2f;
    public float maxRoadWidth = 4f;

    [Header("World Boundaries")]
    public float minX = -10.5f;
    public float maxX = 5.5f;

    [Header("Generation Settings")]
    public float generateAhead = 15f;
    public float destroyBehind = 5.5f;

    [Header("Random Settings")]
    public float turnStrength = 0.12f;
    public float widthVariation = 0.015f;

    [Header("Line Settings")]
    public float lineThickness = 0.08f;

    private List<Vector3> centers = new List<Vector3>();
    private List<float> widths = new List<float>();

    private float currentAngle = 0f;


    public EdgeCollider2D leftCollider;
    public EdgeCollider2D rightCollider;




    void Start()
    {
        if (player == null)
        {
            Debug.LogError("Assign the Player Transform!");
            return;
        }

        leftLine.useWorldSpace = true;
        rightLine.useWorldSpace = true;

        leftLine.startWidth = lineThickness;
        leftLine.endWidth = lineThickness;

        rightLine.startWidth = lineThickness;
        rightLine.endWidth = lineThickness;

        // Generate initial road
        float startY = player.position.y - destroyBehind - 1f;
        float endY = player.position.y + generateAhead;

        float x = player.position.x;

        for (float y = startY; y <= endY; y += segmentLength)
        {
            Vector3 center = new Vector3(x, y, 0f);

            centers.Add(center);
            widths.Add(roadWidth);

            if (y > player.position.y + 3f &&
                spawnManager != null)
            {
                spawnManager.SpawnRandomObject(
                    center,
                    Vector3.up,
                    roadWidth
                );
            }
        }

        GenerateMoreRoad();
        UpdateRoadLines();
    }

    void Update()
    {
        if (player == null) return;

        // Generate road ahead
        GenerateMoreRoad();

        // Remove old road
        RemoveOldRoad();

        // Remove old fences and power-ups
        if (spawnManager != null)
        {
            spawnManager.CleanupPowerUps(
                player.position.y
            );
        }

        // Update road boundaries
        UpdateRoadLines();
    }

    void GenerateMoreRoad()
    {
        while (centers[centers.Count - 1].y <
               player.position.y + generateAhead)
        {
            Vector3 lastPoint = centers[centers.Count - 1];

            // Randomly change road direction
            currentAngle += Random.Range(
                -turnStrength,
                turnStrength
            );

            // Limit turning angle
            currentAngle = Mathf.Clamp(
                currentAngle,
                -0.6f,
                0.6f
            );

            // Generate next position
            float x = lastPoint.x +
                      Mathf.Sin(currentAngle) * segmentLength;

            float y = lastPoint.y +
                      Mathf.Cos(currentAngle) * segmentLength;

            // Keep road within horizontal boundaries
            float width = Mathf.Clamp(
                widths[widths.Count - 1] +
                Random.Range(-widthVariation, widthVariation),
                minRoadWidth,
                maxRoadWidth
            );

            float halfWidth = width / 2f;

            x = Mathf.Clamp(
                x,
                minX + halfWidth,
                maxX - halfWidth
            );

            // Correct direction near boundaries
            if (x <= minX + halfWidth ||
                x >= maxX - halfWidth)
            {
                currentAngle *= -0.5f;
            }

            Vector3 newCenter = new Vector3(x, y, 0f);

            centers.Add(newCenter);
            widths.Add(width);

            if (spawnManager != null)
            {
                Vector3 direction = (newCenter - lastPoint).normalized;

                spawnManager.SpawnRandomObject(
                    newCenter,
                    direction,
                    width
                );
            }
        }
    }

    void RemoveOldRoad()
    {
        float destroyY = player.position.y - destroyBehind;

        // Keep one point before the visible boundary
        while (centers.Count > 2 &&
               centers[1].y < destroyY)
        {
            centers.RemoveAt(0);
            widths.RemoveAt(0);
        }
    }

    void UpdateRoadLines()
    {
        int count = centers.Count;

        Vector3[] leftPoints = new Vector3[count];
        Vector3[] rightPoints = new Vector3[count];

        for (int i = 0; i < count; i++)
        {
            Vector3 direction;

            if (i == 0)
                direction = centers[1] - centers[0];
            else if (i == count - 1)
                direction = centers[i] - centers[i - 1];
            else
                direction = centers[i + 1] - centers[i - 1];

            direction.Normalize();

            Vector3 side = new Vector3(
                direction.y,
                -direction.x,
                0f
            );

            float halfWidth = widths[i] / 2f;

            leftPoints[i] = centers[i] + side * halfWidth;
            rightPoints[i] = centers[i] - side * halfWidth;
        }

        leftLine.positionCount = count;
        rightLine.positionCount = count;

        leftLine.SetPositions(leftPoints);
        rightLine.SetPositions(rightPoints);

        // Update left road collision
        Vector2[] leftCollisionPoints = new Vector2[leftPoints.Length];

        for (int i = 0; i < leftPoints.Length; i++)
        {
            leftCollisionPoints[i] =
                leftCollider.transform.InverseTransformPoint(leftPoints[i]);
        }

        leftCollider.points = leftCollisionPoints;


        // Update right road collision
        Vector2[] rightCollisionPoints = new Vector2[rightPoints.Length];

        for (int i = 0; i < rightPoints.Length; i++)
        {
            rightCollisionPoints[i] =
                rightCollider.transform.InverseTransformPoint(rightPoints[i]);
        }

        rightCollider.points = rightCollisionPoints;
    }
}