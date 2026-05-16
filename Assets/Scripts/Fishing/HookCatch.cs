using UnityEngine;

public class HookCatch : MonoBehaviour
{
    AudioSource audioSource;
    float nextSoundTime = 0f;

    public FishingController fishingController;

    public GameObject caughtFish;
    public bool hasFish = false;

    public float caughtFishRotationZ = 90f;

    public AudioClip[] catchSounds;
    public AudioClip obstacleSound;

    Transform mouthPoint;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (hasFish && caughtFish != null)
        {
            if (mouthPoint != null)
            {
                Vector3 difference =
                    caughtFish.transform.position - mouthPoint.position;

                caughtFish.transform.position =
                    transform.position + difference;
            }
            else
            {
                caughtFish.transform.position = transform.position;
            }

            Collider2D fishCollider =
                caughtFish.GetComponent<Collider2D>();

            if (fishCollider != null &&
                fishCollider.IsTouchingLayers(
                LayerMask.GetMask("Obstacle")))
            {
                LoseFish();
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!hasFish && other.CompareTag("Fish"))
        {
            caughtFish = other.gameObject;
            hasFish = true;

            caughtFish.transform.rotation =
    Quaternion.Euler(0f, 0f, caughtFishRotationZ);

            mouthPoint =
                caughtFish.transform.Find("MouthPoint");

            int randomIndex =
     Random.Range(0, catchSounds.Length);

            if (Time.time > nextSoundTime)
            {
                audioSource.pitch = 1f;

                audioSource.PlayOneShot(
                    catchSounds[randomIndex],
                    0.5f
                );

                nextSoundTime = Time.time + 0.1f;
            }

            caughtFish.transform.rotation =
                Quaternion.Euler(
                    0f,
                    0f,
                    caughtFishRotationZ
                );
        }

        if (hasFish &&
            other.CompareTag("Obstacle"))
        {
            LoseFish();
        }
    }

    void LoseFish()
    {
        if (Time.time > nextSoundTime)
        {
            audioSource.PlayOneShot(obstacleSound, 0.5f);
            nextSoundTime = Time.time + 0.1f;
        }

        fishingController.LoseLife();

        RemoveCaughtFish();
    }

    public void RemoveCaughtFish()
    {
        if (caughtFish != null)
        {
            Destroy(caughtFish);
        }

        caughtFish = null;
        hasFish = false;
        mouthPoint = null;
    }
}