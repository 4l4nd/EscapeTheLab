using UnityEngine;
using UnityEngine.SceneManagement;

public class RadiationWall : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float startDelay = 2f;
    public float screenCoverage = 0.5f; 

    private float timer;

    void Start()
    {
        Camera cam = Camera.main;

        if (cam != null)
        {
            float screenHeight = cam.orthographicSize * 2f;
            float screenWidth = screenHeight * cam.aspect;

            Vector3 scale = transform.localScale;
            scale.x = screenWidth * screenCoverage;
            transform.localScale = scale;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= startDelay)
        {
            transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}