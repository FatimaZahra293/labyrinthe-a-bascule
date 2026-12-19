using UnityEngine;
using TMPro;

/// <summary>
/// Mesure et affiche le temps écoulé depuis le début du niveau.
/// </summary>
public class LevelTimer : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;

    private float elapsedTime = 0f;
    private bool isRunning = true;

    public float ElapsedTime => elapsedTime;

    private void Update()
    {
        if (!isRunning) return;

        elapsedTime += Time.deltaTime;
        UpdateDisplay();
    }

    /// <summary>
    /// Arrête le chronomètre et retourne le temps final en secondes.
    /// </summary>
    public float StopTimer()
    {
        isRunning = false;
        UpdateDisplay();
        return elapsedTime;
    }

    private void UpdateDisplay()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        float seconds = elapsedTime % 60f;
        timerText.text = $"{minutes:00}:{Mathf.FloorToInt(seconds):00}";
    }
}
