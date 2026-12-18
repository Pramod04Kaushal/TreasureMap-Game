
using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum PowerUpType
    {
        SizeUp,
        SizeDown
    }

    [Header("Power Up Settings")]
    public PowerUpType powerUpType;

    public float sizeChange = 0.1f;
    public float speedChange = 0.1f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerMovement player = other.GetComponent<PlayerMovement>();

        if (player == null)
            return;

        if (powerUpType == PowerUpType.SizeUp)
        {
            player.ChangeSize(sizeChange);
            player.ChangeSpeed(-speedChange);
        }
        else if (powerUpType == PowerUpType.SizeDown)
        {
            player.ChangeSize(-sizeChange);
            player.ChangeSpeed(speedChange);
        }

        Destroy(gameObject);
    }
}
