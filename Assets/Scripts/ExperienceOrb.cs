using UnityEngine;

public class ExperienceOrb : MonoBehaviour
{
    public int xpAmount = 10;
    public float moveSpeed = 5f;
    public float acceleration = 10f;

    private Transform player;

    void Start()
    {
        GameObject playerObj = GameObject.Find("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        else
        {
            // Si pas de player, la bille s'autodétruit pour pas polluer
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (player == null) return;

        // 1. Accélérer la bille au fil du temps (effet d'aspiration puissant)
        moveSpeed += acceleration * Time.deltaTime;

        // 2. Se déplacer vers le joueur
        transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);

        // 3. Vérifier la distance (Collision manuelle simple)
        float distance = Vector2.Distance(transform.position, player.position);
        if (distance < 0.5f) // Si on est très proche
        {
            Collect();
        }
    }

    void Collect()
    {
        // On donne l'XP
        if (LevelManager.instance != null)
        {
            LevelManager.instance.AddXP(xpAmount);
        }

        // On détruit la bille
        Destroy(gameObject);
    }
}
