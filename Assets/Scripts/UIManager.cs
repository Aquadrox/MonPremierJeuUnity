using UnityEngine;
using UnityEngine.UI;
using TMPro; // Nécessaire pour utiliser TextMeshPro
using System.Collections; // Nécessaire pour les Coroutines

public class UIManager : MonoBehaviour
{
    // --- Santé ---
    public Image[] hearts;
    public Sprite fullHeart;
    public Sprite emptyHeart;
    
    // --- Effet de Dégâts ---
    public Image damageImage; // Un panneau rouge plein écran
    public float flashDuration = 0.2f; // Durée du flash
    public Color flashColor = new Color(1, 0, 0, 0.4f); // Rouge transparent

    // --- Score ---
    public TextMeshProUGUI scoreText; // Référence au texte du score
    private int currentScore = 0;

    void Start()
    {
        UpdateScoreUI();
        
        // On s'assure que le panneau de dégâts est invisible au début
        if (damageImage != null)
        {
            damageImage.color = new Color(0, 0, 0, 0);
            damageImage.gameObject.SetActive(false);
        }
    }

    // Met à jour l'affichage des cœurs en fonction de la vie actuelle
    public void UpdateHealthUI(int currentHealth)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < currentHealth)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }
        }
    }

    // Déclenche le flash visuel
    public void TriggerDamageFlash()
    {
        if (damageImage != null)
        {
            StopAllCoroutines(); // Arrête un flash précédent s'il est en cours
            StartCoroutine(FlashRoutine());
        }
    }

    IEnumerator FlashRoutine()
    {
        damageImage.gameObject.SetActive(true);
        damageImage.color = flashColor; // On l'affiche avec la couleur choisie

        float elapsed = 0f;
        while (elapsed < flashDuration)
        {
            elapsed += Time.deltaTime;
            // Optionnel : on peut faire un fondu sortant (lerp)
            damageImage.color = Color.Lerp(flashColor, new Color(0, 0, 0, 0), elapsed / flashDuration);
            yield return null;
        }

        damageImage.gameObject.SetActive(false);
    }

    // Fonction pour ajouter des points
    public void AddScore(int amount)
    {
        currentScore += amount;
        UpdateScoreUI();
    }

    // Met à jour le texte affiché
    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + currentScore;
        }
    }
}
