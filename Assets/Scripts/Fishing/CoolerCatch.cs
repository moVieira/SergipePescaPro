using UnityEngine;

public class CoolerCatch : MonoBehaviour
{
    public HookCatch hookCatch;
    public FishingController fishingController;

    AudioSource audioSource;

    bool canScore = true;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!canScore) return;

        if (hookCatch.hasFish &&
            other.gameObject == hookCatch.caughtFish)
        {
            canScore = false;

            audioSource.PlayOneShot(audioSource.clip);

            fishingController.AddFish();

            hookCatch.RemoveCaughtFish();

            Invoke(nameof(ResetScore), 0.2f);
        }
    }

    void ResetScore()
    {
        canScore = true;
    }
}