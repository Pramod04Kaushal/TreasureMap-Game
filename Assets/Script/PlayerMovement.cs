using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float forwardSpeed = 3f;
    public float horizontalSpeed = 5f;
    public InputAction moveAction;

    private Vector2 moveInput;

    private void Start()
    {
        moveAction.Enable();
    }


    void Update()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        // Continuous forward movement

        if (moveInput == null)
        {
            transform.Translate(Vector3.up * forwardSpeed * Time.deltaTime, Space.World);
            // Horizontal keyboard movement
            
        }
        if (moveInput != null)
        {
            transform.Translate(Vector3.up * forwardSpeed * Time.deltaTime, Space.World);
            transform.Translate(Vector3.right * moveInput.x * horizontalSpeed * Time.deltaTime, Space.World);
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
}