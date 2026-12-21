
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
    public float speedChange = 1f;
    public float effectDuration = 30f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerMovement player = other.GetComponent<PlayerMovement>();

        if (player == null)
            return;

        if (powerUpType == PowerUpType.SizeUp)
        {
            // Permanent size increase
            player.ChangeSize(sizeChange);

            // Temporary speed decrease
            player.ApplyTemporarySpeedChange(
                -speedChange,
                effectDuration
            );
        }
        else if (powerUpType == PowerUpType.SizeDown)
        {
            // Permanent size decrease
            player.ChangeSize(-sizeChange);

            // Temporary speed increase
            player.ApplyTemporarySpeedChange(
                speedChange,
                effectDuration
            );
        }

        Destroy(gameObject);
    }
}
