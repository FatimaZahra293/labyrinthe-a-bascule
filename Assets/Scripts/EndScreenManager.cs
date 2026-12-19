using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Affiche l'écran de fin après le niveau 3 avec les meilleurs temps et un retour au menu.
/// </summary>
public class EndScreenManager : MonoBehaviour
{
    [SerializeField] private TMP_Text summaryText;

    private void Start()
    {
        if (summaryText == null) return;

        string text = "Tu as terminé les 3 niveaux !\n\n";
        for (int i = 1; i <= 3; i++)
        {
            float lastTime = PlayerPrefs.GetFloat($"LastTime_Niveau{i}", 0f);
            if (lastTime > 0f)
            {
                int minutes = Mathf.FloorToInt(lastTime / 60f);
                float seconds = lastTime % 60f;
                text += $"Niveau {i} : {minutes:00}:{Mathf.FloorToInt(seconds):00}\n";
            }
            else
            {
                text += $"Niveau {i} : --:--\n";
            }
        }

        summaryText.text = text;
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
