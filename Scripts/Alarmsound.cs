using UnityEngine;

public class PlayAlarm : MonoBehaviour
{
    public AudioSource audioSource;
    public float delay = 1f;

    void Start()
    {
        Invoke("PlaySound", delay);
    }

    void PlaySound()
    {
        audioSource.Play();
    }
}