using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

public class FishingController : MonoBehaviour
{
    Animator anim;
    bool isFishing = false;

    int fishCount = 0;
    int lives = 3;
    bool gameOver = false;

    public TextMeshProUGUI fishText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI gameOverText;

    void Start()
    {
        anim = GetComponent<Animator>();
        gameOverText.gameObject.SetActive(false);
        UpdateUI();
    }

    void Update()
    {
        if (gameOver) return;

        if (Mouse.current.leftButton.wasPressedThisFrame && !isFishing)
        {
            StartCoroutine(FishRoutine());
        }
    }

    IEnumerator FishRoutine()
    {
        isFishing = true;
        anim.SetTrigger("Fish");

        yield return new WaitForSeconds(2f);

        isFishing = false;
    }

    public void AddFish()
    {
        fishCount++;
        UpdateUI();
    }

    public void LoseLife()
    {
        lives--;
        UpdateUI();

        if (lives <= 0)
        {
            gameOver = true;
            gameOverText.gameObject.SetActive(true);
        }
    }

    void UpdateUI()
    {
        fishText.text = fishCount + "\nPeixes";
        livesText.text = "x" + lives;
    }
}