
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(LineRenderer))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float movementSpeed = 5f;
    public float steeringStrength = 1f;
    public float steeringSmoothness = 3f;

    [Header("Input System")]
    public InputAction moveAction;

    [Header("Path Settings")]
    public float pointDistance = 0.05f;
    public float destroyBehind = 5.5f;

    private Vector2 moveInput;
    private float currentSteering;

    private LineRenderer pathLine;

    private List<Vector3> pathPoints = new List<Vector3>();

    private Vector3 lastPoint;

    private void Awake()
    {
        pathLine = GetComponent<LineRenderer>();

        pathLine.useWorldSpace = true;
        pathLine.startWidth = 0.05f;
        pathLine.endWidth = 0.05f;

        lastPoint = transform.position;

        pathPoints.Add(lastPoint);

        UpdatePathLine();
    }

    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
    }

    private void Update()
    {
        // Read keyboard input
        moveInput = moveAction.ReadValue<Vector2>();

        // Calculate steering
        float targetSteering = moveInput.x * steeringStrength;

        currentSteering = Mathf.Lerp(
            currentSteering,
            targetSteering,
            steeringSmoothness * Time.deltaTime
        );

        // Calculate movement direction
        Vector3 direction = new Vector3(
            currentSteering,
            1f,
            0f
        ).normalized;

        // Move player continuously
        transform.position += direction *
                              movementSpeed *
                              Time.deltaTime;

        // Add new path points
        AddPathPoint();

        // Remove old path points
        RemoveOldPathPoints();

        // Update Line Renderer
        UpdatePathLine();
    }

    private void AddPathPoint()
    {
        float distance = Vector3.Distance(
            transform.position,
            lastPoint
        );

        if (distance >= pointDistance)
        {
            pathPoints.Add(transform.position);
            lastPoint = transform.position;
        }
    }

    private void RemoveOldPathPoints()
    {
        float destroyY = transform.position.y - destroyBehind;

        while (pathPoints.Count > 2 &&
               pathPoints[1].y < destroyY)
        {
            pathPoints.RemoveAt(0);
        }
    }

    private void UpdatePathLine()
    {
        pathLine.positionCount = pathPoints.Count;

        if (pathPoints.Count > 0)
        {
            pathLine.SetPositions(pathPoints.ToArray());
        }
    }
}
