using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    public int totalScore;
    public Text scoreText;
    public Image[] hearts;

    public static HUD instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UpdateScoreText();
    }

    public void AddScore(int points)
    {
        totalScore += points;
        UpdateScoreText();
    }

    public void UpdateHearts(int currentHealth)
    {
        if (hearts == null) return;

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] != null)
            {
                hearts[i].gameObject.SetActive(i < currentHealth);
            }
        }
    }

    public void UpdateScoreText()
    {
        if (scoreText != null)
        {
            int clampedScore = Mathf.Max(0, totalScore);
            scoreText.text = clampedScore.ToString("D4");
        }
    }

    public void SetScore(int newScore)
    {
        totalScore = newScore;
        UpdateScoreText();
    }
}