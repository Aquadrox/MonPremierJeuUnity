using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    [Header("Progression")]
    public int currentLevel = 1;
    public int currentXP = 0;
    public int xpToNextLevel = 100;
    public float xpMultiplier = 1.2f; // Chaque niveau demande 20% d'XP en plus

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Init UI ici plus tard si besoin
        Debug.Log("Niveau " + currentLevel + " - XP: " + currentXP + "/" + xpToNextLevel);
    }

    public void AddXP(int amount)
    {
        currentXP += amount;

        // Vérification de montée de niveau
        if (currentXP >= xpToNextLevel)
        {
            LevelUp();
        }
        
        // TODO: Mettre à jour la barre d'XP dans l'UI ici
        // UIManager.instance.UpdateXPBar(...)
    }

    void LevelUp()
    {
        currentLevel++;
        currentXP -= xpToNextLevel; // On garde le surplus d'XP
        
        // Calcul du prochain palier (ex: 100 -> 120 -> 144...)
        xpToNextLevel = Mathf.RoundToInt(xpToNextLevel * xpMultiplier);

        Debug.Log("LEVEL UP! Niveau: " + currentLevel);
        
        // C'est ici qu'on ouvrira le menu de choix de bonus plus tard !
        // OpenUpgradeMenu();
    }
}
