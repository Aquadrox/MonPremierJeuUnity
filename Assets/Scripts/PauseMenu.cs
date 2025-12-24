using UnityEngine;
using UnityEngine.SceneManagement; // Nécessaire pour recharger la scène
using UnityEngine.InputSystem; // Nécessaire pour lire le clavier

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuUI; // Référence au panneau visuel (Panel)
    public static bool isPaused = false;

    void Update()
    {
        // On vérifie si la touche Escape est pressée
        // On utilise la syntaxe directe du New Input System pour faire simple
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f; // On remet le temps à vitesse normale
        isPaused = false;
    }

    void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f; // On arrête complètement le temps
        isPaused = true;
    }

    public void RestartGame()
    {
        // IMPORTANT : Toujours remettre le temps à 1 avant de recharger une scène
        // sinon la nouvelle scène sera aussi en pause !
        Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game..."); // Pour voir que ça marche dans l'éditeur
        Application.Quit();
    }
}
