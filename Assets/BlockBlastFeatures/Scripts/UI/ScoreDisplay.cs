using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ScoreDisplay : MonoBehaviour
{
    [SerializeField] private IntegerVariable scoreVariable;
    [SerializeField] private TextMeshProUGUI scoreText;

    private int lastScore;
    private Coroutine animCoroutine;

    private void Start()
    {
        // If we're on the main menu, this is not the in-game score display
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            if (scoreText != null) scoreText.gameObject.SetActive(false);
            return; // don't reset runtime score here
        }

        // Reset score on start (only when entering gameplay)
        if (scoreVariable != null) scoreVariable.Value = 0;
        lastScore = (scoreVariable != null) ? scoreVariable.Value : 0;
        UpdateText();
    }

    private void Update()
    {
        if (scoreVariable != null && scoreVariable.Value != lastScore)
        {
            int diff = scoreVariable.Value - lastScore;
            lastScore = scoreVariable.Value;
            UpdateText();
            PlayUpdateAnimation(diff > 100); // More intense if big jump
        }
    }

    private void UpdateText()
    {
        if (scoreText != null && scoreVariable != null)
        {
            scoreText.text = scoreVariable.Value.ToString();
        }
    }

    private void PlayUpdateAnimation(bool isBigUpdate)
    {
        if (animCoroutine != null) StopCoroutine(animCoroutine);
        
        float scaleAmount = isBigUpdate ? 1.4f : 1.25f;
        float duration = 0.15f;

        animCoroutine = StartCoroutine(SimpleTween.Scale(scoreText.transform, Vector3.one * scaleAmount, duration, () => {
            animCoroutine = StartCoroutine(SimpleTween.Scale(scoreText.transform, Vector3.one, duration));
        }));
    }
}
