
using UnityEngine;

public class RoadGenerator : MonoBehaviour
{
    public LineRenderer leftLine;
    public LineRenderer rightLine;

    [Header("Road Settings")]
    public int segments = 100;
    public float segmentLength = 0.5f;
    public float roadWidth = 3f;

    [Header("Random Settings")]
    public float turnStrength = 0.12f;
    public float widthVariation = 0.015f;

    void Start()
    {
        GenerateRoad();
    }

    void GenerateRoad()
    {
        Vector3[] leftPoints = new Vector3[segments];
        Vector3[] rightPoints = new Vector3[segments];

        float x = 0f;
        float y = 0f;
        float angle = 0f;
        float width = roadWidth;

        for (int i = 0; i < segments; i++)
        {
            angle += Random.Range(
                -turnStrength,
                turnStrength
            );

            x += Mathf.Sin(angle) * segmentLength;
            y += Mathf.Cos(angle) * segmentLength;

            width = Mathf.Clamp(
                width + Random.Range(-widthVariation, widthVariation),
                2f,
                4f
            );

            Vector3 center = new Vector3(x, y, 0f);

            Vector3 side = new Vector3(
                Mathf.Cos(angle),
                -Mathf.Sin(angle),
                0f
            );

            leftPoints[i] = center + side * width / 2f;
            rightPoints[i] = center - side * width / 2f;
        }

        leftLine.positionCount = segments;
        rightLine.positionCount = segments;

        // Set left boundary thickness
        leftLine.startWidth = 0.5f;
        leftLine.endWidth = 0.5f;

        // Set right boundary thickness
        rightLine.startWidth = 0.5f;
        rightLine.endWidth = 0.5f;

        leftLine.SetPositions(leftPoints);
        rightLine.SetPositions(rightPoints);
    }
}
