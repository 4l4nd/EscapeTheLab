using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    public int scoreNeeded = 3;
    public string nextSceneName = "Level2";

    public AudioSource alarmAudio;
    public AudioSource explosionAudio;

    public float delayBeforeLoad = 2f;

    private bool isTriggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isTriggered) return;

        if (collision.CompareTag("Player") && GameManager.instance.score >= scoreNeeded)
        {
            isTriggered = true;
            PlayerMovement movement = collision.GetComponent<PlayerMovement>();
            if (movement != null)
                movement.enabled = false;
            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.simulated = false;
            }
            SpriteRenderer sr = collision.GetComponent<SpriteRenderer>();
            if (sr != null)
                sr.enabled = false;
            if (alarmAudio != null)
                alarmAudio.Stop();
            if (explosionAudio != null)
                explosionAudio.Play();

            Invoke("LoadNextLevel", delayBeforeLoad);
        }
    }

    void LoadNextLevel()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}