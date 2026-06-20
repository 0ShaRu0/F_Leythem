using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Score")]
    public int score = 0;
    public int combo = 0;

    [Header("Score Value")]
    public int perfectScore = 1000;
    public int goodScore = 500;

    [Header("UI")]
    public TextMeshProUGUI resultText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI comboText;

    [Header("Effect")]
    public HitRingEffect hitRingEffect;

    private float resultTimer = 0f;

    private void Awake()
    {
        Instance = this;
        UpdateUI();
    }

    private void Update()
    {
        if (resultText != null && resultText.gameObject.activeSelf)
        {
            resultTimer -= Time.deltaTime;

            if (resultTimer <= 0f)
            {
                resultText.gameObject.SetActive(false);
            }
        }
    }

    public void Judge(NoteSide side, JudgeType judgeType)
    {
        if (judgeType == JudgeType.Perfect)
        {
            score += perfectScore;
            combo += 1;
            ShowResult(side + " PERFECT");
        }
        else if (judgeType == JudgeType.Good)
        {
            score += goodScore;
            combo += 1;
            ShowResult(side + " GOOD");
        }
        else if (judgeType == JudgeType.Miss)
        {
            combo = 0;
            ShowResult(side + " MISS");
        }

        if (judgeType == JudgeType.Perfect || judgeType == JudgeType.Good)
        {
            if (hitRingEffect != null)
            {
                hitRingEffect.Play(side);
            }
        }

        UpdateUI();

        Debug.Log(side + " " + judgeType + " / Score: " + score + " / Combo: " + combo);
    }

    private void ShowResult(string text)
    {
        if (resultText == null) return;

        resultText.text = text;
        resultText.gameObject.SetActive(true);
        resultTimer = 0.5f;
    }

    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score : " + score;
        }

        if (comboText != null)
        {
            comboText.text = "Combo : " + combo;
        }
    }
}