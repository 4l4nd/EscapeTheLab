using UnityEngine;

public class WinTrigger : MonoBehaviour
{
    public GameObject winScreen;
    public MonoBehaviour playerMovementScript;
    public GameObject radiationWall;

    private bool hasWon = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasWon) return;

        if (collision.CompareTag("Player"))
        {
            hasWon = true;

            if (winScreen != null)
                winScreen.SetActive(true);

            if (playerMovementScript != null)
                playerMovementScript.enabled = false;

            if (radiationWall != null)
                radiationWall.SetActive(false);

            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.simulated = false;
            }
        }
    }
}