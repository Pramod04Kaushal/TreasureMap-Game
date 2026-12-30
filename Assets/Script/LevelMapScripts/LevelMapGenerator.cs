
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelMapGenerator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform content;
    [SerializeField] private LevelNode levelNodePrefab;
    [SerializeField] private UILinePath road;
    [SerializeField] private ScrollRect scrollView;

    [Header("Level Settings")]
    [SerializeField] private int totalLevels = 50;

    [Header("Organic Path Settings")]
    [SerializeField] private float cycleVariation = 25f;
    [SerializeField] private int curveResolution = 40;

    [Header("Progress")]
    [SerializeField] private int highestUnlockedLevel = 4;

    [SerializeField] private LevelDetailsUI levelDetailsUI;

    private readonly List<Vector2> levelPositions = new();

    // Horizontal positions of the level nodes.
    private readonly float[] xPattern =
    {
        -120f, 180f, -210f, 125f,
        -175f, 205f, -100f, 165f,
        -225f, 115f, -155f, 190f
    };

    // Vertical distances between consecutive levels.
    private readonly float[] ySpacing =
    {
        190f, 255f, 205f, 270f,
        185f, 240f, 215f, 280f,
        195f, 250f, 210f, 230f
    };

    [Header("Individual Road Curve Settings")]

    // Controls how the road leaves each level.
    private readonly float[] outgoingHandleFactors =
    {
        0.65f, 1.25f, 0.75f, 1.35f,
        0.85f, 1.20f, 0.70f, 1.30f,
        0.80f, 1.25f, 0.90f, 1.15f
    };

    // Controls how the road approaches each next level.
    private readonly float[] incomingHandleFactors =
    {
        1.25f, 0.70f, 1.30f, 0.75f,
        1.20f, 0.80f, 1.35f, 0.75f,
        1.25f, 0.85f, 1.30f, 0.80f
    };


    private void Start()
    {
        GenerateMap();
    }


    public void GenerateMap()
    {
        if (content == null ||
            levelNodePrefab == null ||
            road == null)
        {
            Debug.LogError(
                "LevelMapGenerator: Assign all references!"
            );
            return;
        }

        if (totalLevels < 2)
        {
            Debug.LogError(
                "LevelMapGenerator: At least 2 levels are required."
            );
            return;
        }

        // Remove previously generated level nodes.
        for (int i = content.childCount - 1; i >= 0; i--)
        {
            Transform child = content.GetChild(i);

            if (child.GetComponent<LevelNode>() != null)
            {
                Destroy(child.gameObject);
            }
        }

        levelPositions.Clear();


        // ==========================================
        // 1. CALCULATE TOTAL MAP HEIGHT
        // ==========================================

        float totalMapHeight = 0f;

        for (int i = 0; i < totalLevels; i++)
        {
            int index = i % ySpacing.Length;

            float spacingVariation =
                Mathf.Sin(i * 0.61f) * 20f;

            float spacing = Mathf.Max(
                150f,
                ySpacing[index] + spacingVariation
            );

            totalMapHeight += spacing;
        }

        // Add top and bottom margins.
        float contentHeight = totalMapHeight + 300f;

        content.sizeDelta = new Vector2(
            content.sizeDelta.x,
            contentHeight
        );


        // ==========================================
        // 2. GENERATE LEVEL POSITIONS BOTTOM TO TOP
        // ==========================================

        // Level 1 starts near the bottom.
        float currentY = -contentHeight + 150f;

        for (int i = 0; i < totalLevels; i++)
        {
            int index = i % xPattern.Length;

            int cycle = i / xPattern.Length;

            // Controlled horizontal variation.
            float variation =
                Mathf.Sin(i * 0.47f) * cycleVariation +
                Mathf.Sin(cycle * 1.7f) * 18f;

            float x = Mathf.Clamp(
                xPattern[index] + variation,
                -260f,
                260f
            );

            // Save current level position.
            levelPositions.Add(
                new Vector2(x, currentY)
            );

            // Calculate distance to next level.
            float spacingVariation =
                Mathf.Sin(i * 0.61f) * 20f;

            float spacing = Mathf.Max(
                150f,
                ySpacing[index] + spacingVariation
            );

            // IMPORTANT: Increase Y to move upwards.
            currentY += spacing;
        }


        // ==========================================
        // 3. GENERATE ROAD
        // ==========================================

        road.transform.SetAsFirstSibling();

        road.SetPoints(
            GenerateSmoothPath(levelPositions)
        );


        // ==========================================
        // 4. GENERATE LEVEL BUTTONS
        // ==========================================

        for (int i = 0; i < totalLevels; i++)
        {
            LevelNode node = Instantiate(
                levelNodePrefab,
                content
            );

            RectTransform nodeRect =
                node.GetComponent<RectTransform>();

            nodeRect.anchorMin = new Vector2(0.5f, 1f);
            nodeRect.anchorMax = new Vector2(0.5f, 1f);

            nodeRect.pivot = new Vector2(0.5f, 0.5f);

            nodeRect.anchoredPosition =
                levelPositions[i];

            nodeRect.localScale = Vector3.one;

            int levelNumber = i + 1;

            bool isUnlocked =
                levelNumber <= highestUnlockedLevel;

            bool isCompleted =
                levelNumber < highestUnlockedLevel;

            node.Setup(
                levelNumber,
                isUnlocked,
                isCompleted,
                OnLevelSelected
            );
        }


        // ==========================================
        // 5. POSITION SCROLL VIEW AT LEVEL 1
        // ==========================================

        Canvas.ForceUpdateCanvases();

        if (scrollView != null)
        {
            scrollView.verticalNormalizedPosition = 0f;
        }

        Debug.Log(
            "Generated " + totalLevels +
            " levels. Progression direction: UP!"
        );
    }


    // ==========================================
    // 6. GENERATE CUSTOM BEZIER ROAD
    // ==========================================

    private List<Vector2> GenerateSmoothPath(
        List<Vector2> positions)
    {
        List<Vector2> smoothPoints = new();

        if (positions.Count < 2)
            return smoothPoints;

        for (int i = 0; i < positions.Count - 1; i++)
        {
            Vector2 start = positions[i];

            Vector2 end = positions[i + 1];

            float distance = Vector2.Distance(
                start,
                end
            );

            // Shared tangent directions.
            Vector2 startTangent =
                GetNodeTangent(positions, i);

            Vector2 endTangent =
                GetNodeTangent(positions, i + 1);

            int patternIndex =
                i % outgoingHandleFactors.Length;

            float outgoingFactor =
                outgoingHandleFactors[patternIndex];

            float incomingFactor =
                incomingHandleFactors[patternIndex];

            float baseHandle = distance * 0.38f;

            float outgoingLength = Mathf.Clamp(
                baseHandle * outgoingFactor,
                distance * 0.12f,
                distance * 0.55f
            );

            float incomingLength = Mathf.Clamp(
                baseHandle * incomingFactor,
                distance * 0.12f,
                distance * 0.55f
            );

            // Bézier control points.
            Vector2 control1 =
                start + startTangent * outgoingLength;

            Vector2 control2 =
                end - endTangent * incomingLength;

            // Generate smooth curve.
            for (int j = 0; j < curveResolution; j++)
            {
                float t = j / (float)curveResolution;

                float u = 1f - t;

                Vector2 point =
                    u * u * u * start +
                    3f * u * u * t * control1 +
                    3f * u * t * t * control2 +
                    t * t * t * end;

                smoothPoints.Add(point);
            }
        }

        smoothPoints.Add(
            positions[positions.Count - 1]
        );

        return smoothPoints;
    }


    // ==========================================
    // 7. CALCULATE SHARED NODE TANGENTS
    // ==========================================

    private Vector2 GetNodeTangent(
        List<Vector2> positions,
        int index)
    {
        if (index == 0)
        {
            return (
                positions[1] - positions[0]
            ).normalized;
        }

        if (index == positions.Count - 1)
        {
            return (
                positions[index] -
                positions[index - 1]
            ).normalized;
        }

        Vector2 incoming =
            (positions[index] -
             positions[index - 1]).normalized;

        Vector2 outgoing =
            (positions[index + 1] -
             positions[index]).normalized;

        Vector2 tangent = incoming + outgoing;

        if (tangent.sqrMagnitude < 0.001f)
            return outgoing;

        return tangent.normalized;
    }


    // ==========================================
    // 8. LEVEL SELECTION
    // ==========================================

    private void OnLevelSelected(int levelNumber)
    {
        if (levelDetailsUI != null)
        {
            levelDetailsUI.ShowLevel(levelNumber);
        }
    }
}
