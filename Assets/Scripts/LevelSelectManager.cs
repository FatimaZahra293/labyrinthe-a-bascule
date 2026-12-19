using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Gère la scène de sélection des niveaux et le déblocage progressif.
/// </summary>
public class LevelSelectManager : MonoBehaviour
{
    [SerializeField] private Button level1Button;
    [SerializeField] private Button level2Button;
    [SerializeField] private Button level3Button;

    [SerializeField] private TMP_Text level1BestTimeText;
    [SerializeField] private TMP_Text level2BestTimeText;
    [SerializeField] private TMP_Text level3BestTimeText;

    private void Start()
    {
        RefreshUI();
    }

    [ContextMenu("Reset Progress")]
    public void ResetProgress()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        RefreshUI();
    }

    private void RefreshUI()
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        if (level1Button != null) level1Button.interactable = true;
        if (level2Button != null) level2Button.interactable = unlockedLevel >= 2;
        if (level3Button != null) level3Button.interactable = unlockedLevel >= 3;

        UpdateBestTimeText(level1BestTimeText, 1);
        UpdateBestTimeText(level2BestTimeText, 2);
        UpdateBestTimeText(level3BestTimeText, 3);
    }

    public void LoadLevel(int levelIndex)
    {
        SceneManager.LoadScene($"Niveau{levelIndex}");
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    private void UpdateBestTimeText(TMP_Text textField, int levelIndex)
    {
        if (textField == null) return;

        float bestTime = PlayerPrefs.GetFloat($"BestTime_Niveau{levelIndex}", 0f);
        if (bestTime > 0f)
        {
            int minutes = Mathf.FloorToInt(bestTime / 60f);
            float seconds = bestTime % 60f;
            textField.text = $"Meilleur : {minutes:00}:{seconds:00.00}";
        }
        else
        {
            textField.text = "Meilleur : --:--";
        }
    }
}
