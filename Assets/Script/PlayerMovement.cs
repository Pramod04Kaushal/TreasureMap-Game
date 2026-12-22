
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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

    //Game State
    private bool isGameOver = false;

    public TextMeshProUGUI distanceText;
    private float distance;
    private float startingYPosition;

    public GameObject gameOverUI;
    public SpawnManager spawnManager;


    [Header("Speed Increase Settings")]
    public float speedIncreaseAmount = 0.1f;
    public float speedIncreaseDistance = 100f;

    private float nextSpeedIncreaseDistance = 100f;

    //Temporary Speed change
    private Coroutine speedEffectCoroutine;

    [Header("Coin Settings")]
    public int coinCount = 0;
    public TextMeshProUGUI coinText;
    private Animator coinAnimator;







    private void Awake()
    {
        coinAnimator = coinText.GetComponent<Animator>();
        pathLine = GetComponent<LineRenderer>();


        distance = 0;
        startingYPosition = transform.position.y;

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
        if (isGameOver) return;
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

        UpdateDistance();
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

    public void CollectCoin()
    {
        coinCount++;
        coinAnimator.Play("Coin Update");
        UpdateCoinUI();

        Debug.Log("Coin Collected: " + coinCount );
    }

    private void UpdateCoinUI()
    {
        if (coinText != null)
        {
            coinText.text = "<voffset=0.15em><size=60%>$</size></voffset> " + coinCount;
        }
    }
    public void ChangeSize(float amount)
    {
        transform.localScale += Vector3.one * amount;
    }

    public void ChangeSpeed(float amount)
    {
        movementSpeed += amount;
        movementSpeed = Mathf.Max(1f, movementSpeed);
    }

    public void ApplyTemporarySpeedChange(float amount, float duration)
    {
        if (speedEffectCoroutine != null)
        {
            StopCoroutine(speedEffectCoroutine);
        }

        speedEffectCoroutine = StartCoroutine(TemporarySpeedChange(amount, duration));
    }

    private System.Collections.IEnumerator TemporarySpeedChange(float amount, float duration)
    {
        // Apply speed change
        movementSpeed = Mathf.Max(1f, movementSpeed + amount);

        yield return new WaitForSeconds(duration);

        // Restore previous speed
        movementSpeed = Mathf.Max(1f, movementSpeed - amount);

        speedEffectCoroutine = null;
    }

    private void IncreaseSpeedByDistance()
    {
        if (distance >= nextSpeedIncreaseDistance)
        {
            movementSpeed += speedIncreaseAmount;
            nextSpeedIncreaseDistance += speedIncreaseDistance;
        }
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.GetComponent<EdgeCollider2D>() != null || collision.collider.CompareTag("Fence"))
        {
            GameOver();
        }
    }

    void UpdateDistance()
    {
        distance = transform.position.y - startingYPosition;

        distanceText.text = Mathf.Max(0, Mathf.FloorToInt(distance)) + " m";

        IncreaseSpeedByDistance();
        spawnManager.IncreseFenceSpawnRate(distance);
    }
    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        moveInput = Vector2.zero;
        moveAction.Disable();

        gameOverUI.SetActive(true);  

    }

    public void RestartGame()
    {

            SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    }
}




