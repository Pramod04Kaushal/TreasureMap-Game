
using System.Collections.Generic;
using UnityEngine;

public enum RoadSectionType
{
    Straight,
    Narrow,
    Wide,
    LeftCurve,
    RightCurve,
    SCurve
}

[System.Serializable]
public class RoadSectionSettings
{
    public RoadSectionType type;

    [Min(1f)]
    public float length = 20f;

    [Min(0.5f)]
    public float customWidth = 3f;

    [Range(5f, 60f)]
    public float curveAngle = 25f;
}

public class AdvancedRoadGenerator : MonoBehaviour
{
    [Header("References")]
    public LineRenderer leftLine;
    public LineRenderer rightLine;

    public Transform player;
    public SpawnManager spawnManager;

    public EdgeCollider2D leftCollider;
    public EdgeCollider2D rightCollider;

    [Header("Road Settings")]
    public float segmentLength = 0.5f;
    public float startingRoadWidth = 3f;

    public float minRoadWidth = 2f;
    public float maxRoadWidth = 4f;

    [Header("World Boundaries")]
    public float minX = -10.5f;
    public float maxX = 5.5f;

    [Header("Generation Settings")]
    public float generateAhead = 15f;
    public float destroyBehind = 5.5f;

    [Header("Direction Settings")]
    [Range(0.01f, 1f)]
    public float angleSmoothing = 0.08f;

    [Header("Line Settings")]
    public float lineThickness = 0.08f;

    [Header("Level Configuration")]
    public LevelConfig levelConfig;

    [Header("Road Sections")]
    public List<RoadSectionSettings> sections =
        new List<RoadSectionSettings>();

    public bool repeatSections = true;

    // Road data
    private List<Vector3> centers = new List<Vector3>();
    private List<float> widths = new List<float>();

    // Current road direction in degrees
    private float currentAngle = 0f;

    // Section progression
    private int currentSectionIndex = 0;
    private float sectionProgress = 0f;
    private float sectionStartWidth;

    // Default section if no sections are configured
    private RoadSectionSettings defaultSection =
        new RoadSectionSettings();

    void Start()
    {
        // Load road sections from selected level
        if (levelConfig != null)
        {
            sections = new List<RoadSectionSettings>(
                levelConfig.roadSections
            );

            Debug.Log(
                "Loaded " + levelConfig.levelName
            );
        }
        else
        {
            Debug.LogWarning(
                "No LevelConfig assigned!"
            );
        }

        if (player == null ||
            leftLine == null ||
            rightLine == null ||
            leftCollider == null ||
            rightCollider == null)
        {
            Debug.LogError(
                "AdvancedRoadGenerator: Missing references!"
            );
            enabled = false;
            return;
        }

        leftLine.useWorldSpace = true;
        rightLine.useWorldSpace = true;

        leftLine.startWidth = lineThickness;
        leftLine.endWidth = lineThickness;

        rightLine.startWidth = lineThickness;
        rightLine.endWidth = lineThickness;

        sectionStartWidth = startingRoadWidth;

        // Create initial straight road
        float startY =
            player.position.y - destroyBehind - 1f;

        float endY = player.position.y + segmentLength;

        for (float y = startY;
             y <= endY;
             y += segmentLength)
        {
            Vector3 center = new Vector3(
                player.position.x,
                y,
                0f
            );

            centers.Add(center);
            widths.Add(startingRoadWidth);
        }

        // Generate the road ahead
        GenerateMoreRoad();

        UpdateRoadLines();
    }

    void Update()
    {
        if (player == null || centers.Count < 2)
            return;

        GenerateMoreRoad();

        RemoveOldRoad();

        if (spawnManager != null)
        {
            spawnManager.CleanupPowerUps(
                player.position.y
            );
        }

        UpdateRoadLines();
    }

    // ------------------------------------
    // ROAD GENERATION
    // ------------------------------------

    void GenerateMoreRoad()
    {
        while (
            centers[centers.Count - 1].y <
            player.position.y + generateAhead
        )
        {
            GenerateNextPoint();
        }
    }

    void GenerateNextPoint()
    {
        Vector3 lastPoint =
            centers[centers.Count - 1];

        RoadSectionSettings section =
            GetCurrentSection();

        float progress = Mathf.Clamp01(
            sectionProgress / Mathf.Max(section.length, 0.01f)
        );

        // Calculate road width
        float targetWidth = GetTargetWidth(section);

        float smoothProgress =
            progress * progress * (3f - 2f * progress);

        float width = Mathf.Lerp(
            sectionStartWidth,
            targetWidth,
            smoothProgress
        );

        width = Mathf.Clamp(
            width,
            minRoadWidth,
            maxRoadWidth
        );

        // Calculate road direction
        float targetAngle = GetTargetAngle(
            section,
            progress
        );

        currentAngle = Mathf.Lerp(
            currentAngle,
            targetAngle,
            angleSmoothing
        );

        currentAngle = Mathf.Clamp(
            currentAngle,
            -50f,
            50f
        );

        // Calculate next centre point
        float radians = currentAngle * Mathf.Deg2Rad;

        float x = lastPoint.x +
                  Mathf.Sin(radians) * segmentLength;

        float y = lastPoint.y +
                  Mathf.Cos(radians) * segmentLength;

        // Keep road inside world boundaries
        float halfWidth = width / 2f;

        float clampedX = Mathf.Clamp(
            x,
            minX + halfWidth,
            maxX - halfWidth
        );

        if (!Mathf.Approximately(x, clampedX))
        {
            currentAngle *= -0.5f;
        }

        x = clampedX;

        Vector3 newCenter = new Vector3(
            x,
            y,
            0f
        );

        centers.Add(newCenter);
        widths.Add(width);

        // Spawn obstacles, coins and power-ups
        if (spawnManager != null)
        {
            Vector3 direction =
                (newCenter - lastPoint).normalized;

            spawnManager.SpawnRandomObject(
                newCenter,
                direction,
                width
            );
        }

        // Advance section progress
        sectionProgress += segmentLength;

        if (sectionProgress >= section.length)
        {
            AdvanceSection(width);
        }
    }

    // ------------------------------------
    // ROAD WIDTH
    // ------------------------------------

    float GetTargetWidth(RoadSectionSettings section)
    {
        switch (section.type)
        {
            case RoadSectionType.Narrow:
                return minRoadWidth;

            case RoadSectionType.Wide:
                return maxRoadWidth;

            default:
                return section.customWidth;
        }
    }

    // ------------------------------------
    // ROAD DIRECTION
    // ------------------------------------

    float GetTargetAngle(
        RoadSectionSettings section,
        float progress
    )
    {
        switch (section.type)
        {
            case RoadSectionType.LeftCurve:
                return -section.curveAngle;

            case RoadSectionType.RightCurve:
                return section.curveAngle;

            case RoadSectionType.SCurve:

                // First half turns right
                // Second half turns left
                return progress < 0.5f
                    ? section.curveAngle
                    : -section.curveAngle;

            default:
                return 0f;
        }
    }

    // ------------------------------------
    // SECTION MANAGEMENT
    // ------------------------------------

    RoadSectionSettings GetCurrentSection()
    {
        if (sections.Count == 0)
        {
            return defaultSection;
        }

        if (repeatSections)
        {
            currentSectionIndex %= sections.Count;
        }
        else
        {
            currentSectionIndex = Mathf.Min(
                currentSectionIndex,
                sections.Count - 1
            );
        }

        return sections[currentSectionIndex];
    }

    void AdvanceSection(float previousWidth)
    {
        sectionProgress = 0f;

        sectionStartWidth = previousWidth;

        if (currentSectionIndex < sections.Count - 1)
        {
            currentSectionIndex++;
        }
        else if (repeatSections)
        {
            currentSectionIndex = 0;
        }
    }

    // ------------------------------------
    // REMOVE OLD ROAD
    // ------------------------------------

    void RemoveOldRoad()
    {
        float destroyY =
            player.position.y - destroyBehind;

        while (
            centers.Count > 2 &&
            centers[1].y < destroyY
        )
        {
            centers.RemoveAt(0);
            widths.RemoveAt(0);
        }
    }

    // ------------------------------------
    // UPDATE ROAD BOUNDARIES
    // ------------------------------------

    void UpdateRoadLines()
    {
        int count = centers.Count;

        if (count < 2)
            return;

        Vector3[] leftPoints = new Vector3[count];
        Vector3[] rightPoints = new Vector3[count];

        for (int i = 0; i < count; i++)
        {
            Vector3 direction;

            if (i == 0)
            {
                direction = centers[1] - centers[0];
            }
            else if (i == count - 1)
            {
                direction = centers[i] - centers[i - 1];
            }
            else
            {
                direction =
                    centers[i + 1] - centers[i - 1];
            }

            direction.Normalize();

            Vector3 side = new Vector3(
                direction.y,
                -direction.x,
                0f
            );

            float halfWidth = widths[i] / 2f;

            leftPoints[i] =
                centers[i] + side * halfWidth;

            rightPoints[i] =
                centers[i] - side * halfWidth;
        }

        leftLine.positionCount = count;
        rightLine.positionCount = count;

        leftLine.SetPositions(leftPoints);
        rightLine.SetPositions(rightPoints);

        // Left collision boundary
        Vector2[] leftCollisionPoints =
            new Vector2[count];

        for (int i = 0; i < count; i++)
        {
            leftCollisionPoints[i] =
                leftCollider.transform.InverseTransformPoint(
                    leftPoints[i]
                );
        }

        leftCollider.points = leftCollisionPoints;

        // Right collision boundary
        Vector2[] rightCollisionPoints =
            new Vector2[count];

        for (int i = 0; i < count; i++)
        {
            rightCollisionPoints[i] =
                rightCollider.transform.InverseTransformPoint(
                    rightPoints[i]
                );
        }

        rightCollider.points = rightCollisionPoints;
    }
}
