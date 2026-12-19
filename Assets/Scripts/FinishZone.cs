using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Détecte l'arrivée de la bille, arrête le chronomètre, sauvegarde le meilleur temps
/// et affiche le temps réalisé.
/// </summary>
public class FinishZone : MonoBehaviour
{
    [SerializeField] private int levelIndex = 1;
    [SerializeField] private LevelTimer levelTimer;
    [SerializeField] private GameObject finishPanel;
    [SerializeField] private TMP_Text finishTimeText;

    private bool finished = false;

    private void Start()
    {
        if (finishPanel != null)
            finishPanel.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (finished) return;

        if (other.GetComponent<BallRespawn>() != null)
        {
            finished = true;
            float finalTime = levelTimer != null ? levelTimer.StopTimer() : 0f;

            SaveManager.SaveLevelCompletion(levelIndex, finalTime);
            PlayerPrefs.SetFloat($"LastTime_Niveau{levelIndex}", finalTime);
            PlayerPrefs.Save();

            if (finishTimeText != null)
            {
                int minutes = Mathf.FloorToInt(finalTime / 60f);
                float seconds = finalTime % 60f;

                float bestTime = PlayerPrefs.GetFloat($"BestTime_Niveau{levelIndex}", finalTime);
                int bestMinutes = Mathf.FloorToInt(bestTime / 60f);
                float bestSeconds = bestTime % 60f;

                finishTimeText.text = $"Temps : {minutes:00}:{Mathf.FloorToInt(seconds):00}\nMeilleur : {bestMinutes:00}:{Mathf.FloorToInt(bestSeconds):00}";
            }

            if (finishPanel != null)
                finishPanel.SetActive(true);
        }
    }

    public void LoadNextLevel()
    {
        if (levelIndex < 3)
            SceneManager.LoadScene($"Niveau{levelIndex + 1}");
        else
            SceneManager.LoadScene("Fin");
    }

    public void BackToLevelSelect()
    {
        SceneManager.LoadScene("SelectionNiveaux");
    }
}
