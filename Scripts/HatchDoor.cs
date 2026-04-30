using UnityEngine;

public class HatchDoor : MonoBehaviour
{
    public int pickupsNeeded = 3;
    public GameObject lockedText;
    public float messageDuration = 2f;

    private BoxCollider2D hatchCollider;
    private bool isOpen = false;

    void Start()
    {
        hatchCollider = GetComponent<BoxCollider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        if (GameManager.instance.score >= pickupsNeeded)
        {
            OpenHatch();
        }
        else
        {
            ShowLockedMessage();
        }
    }

    void OpenHatch()
    {
        if (isOpen) return;

        isOpen = true;

        if (hatchCollider != null)
        {
            hatchCollider.enabled = false;
        }
    }

    void ShowLockedMessage()
    {
        if (lockedText != null)
        {
            lockedText.SetActive(true);
            CancelInvoke(nameof(HideLockedMessage));
            Invoke(nameof(HideLockedMessage), messageDuration);
        }
    }

    void HideLockedMessage()
    {
        if (lockedText != null)
        {
            lockedText.SetActive(false);
        }
    }
}