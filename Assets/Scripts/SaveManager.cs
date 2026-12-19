using UnityEngine;

/// <summary>
/// Sauvegarde et charge la progression (niveaux débloqués) et les meilleurs temps via PlayerPrefs.
/// </summary>
public static class SaveManager
{
    private const string UnlockedLevelKey = "UnlockedLevel";

    public static void SaveLevelCompletion(int levelIndex, float time)
    {
        // Débloquer le niveau suivant
        int unlocked = PlayerPrefs.GetInt(UnlockedLevelKey, 1);
        if (levelIndex + 1 > unlocked)
        {
            PlayerPrefs.SetInt(UnlockedLevelKey, levelIndex + 1);
        }

        // Sauvegarder le meilleur temps s'il est meilleur (plus petit) ou inexistant
        string bestTimeKey = $"BestTime_Niveau{levelIndex}";
        float previousBest = PlayerPrefs.GetFloat(bestTimeKey, 0f);
        if (previousBest <= 0f || time < previousBest)
        {
            PlayerPrefs.SetFloat(bestTimeKey, time);
        }

        PlayerPrefs.Save();
    }
}
