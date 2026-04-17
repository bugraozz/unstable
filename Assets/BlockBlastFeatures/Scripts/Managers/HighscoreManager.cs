using UnityEngine;

/// <summary>
/// En yüksek skoru PlayerPrefs üzerinden yönetir.
/// </summary>
public class HighscoreManager : MonoBehaviour
{
    [SerializeField] private IntegerVariable scoreVariable;
    [SerializeField] private IntegerVariable highscoreVariable; // SO tabanlı yüksek skor takibi için (isteğe bağlı)

    private const string HighscoreKey = "BlocksHighscore";

    private void OnEnable()
    {
        // Başlangıçta kaydı yükle
        int savedHighscore = PlayerPrefs.GetInt(HighscoreKey, 0);
        if (highscoreVariable != null) highscoreVariable.Value = savedHighscore;
    }

    private void Update()
    {
        // Her skor değişiminde yüksek skor kontrolü yap
        if (scoreVariable != null)
        {
            int currentScore = scoreVariable.Value;
            int currentHighscore = PlayerPrefs.GetInt(HighscoreKey, 0);

            if (currentScore > currentHighscore)
            {
                PlayerPrefs.SetInt(HighscoreKey, currentScore);
                if (highscoreVariable != null) highscoreVariable.Value = currentScore;
                PlayerPrefs.Save();
            }
        }
    }

    public static int GetHighscore()
    {
        return PlayerPrefs.GetInt(HighscoreKey, 0);
    }
}
