
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private bool isGameOver = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isGameOver) return;

        if (collision.collider.GetComponent<EdgeCollider2D>() != null)
        {
            isGameOver = true;
            Debug.Log("GAME OVER!");
        }
    }
}
