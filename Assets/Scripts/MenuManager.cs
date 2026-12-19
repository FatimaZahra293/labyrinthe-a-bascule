using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Gère le menu principal (bouton Jouer).
/// </summary>
public class MenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("SelectionNiveaux");
    }
}
