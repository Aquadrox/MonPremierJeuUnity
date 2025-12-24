using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float speed = 3f;
    private Transform player;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Trouver le joueur dans la scène
        // On cherche l'objet qui a le script "PlayerController2D"
        GameObject playerObj = GameObject.Find("Player"); 
        // Ou plus robuste: FindObjectOfType<PlayerController2D>();
        
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void FixedUpdate()
    {
        if (player != null)
        {
            // 1. Calculer la direction vers le joueur
            // Formule vecteur : Destination - Origine
            Vector2 direction = (player.position - transform.position).normalized;

            // 2. Déplacer l'ennemi
            rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);
            
            // 3. Optionnel : Regarder le joueur
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            rb.rotation = angle;
        }
    }

    // Quand l'ennemi touche quelque chose (Physique)
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Si on touche le Joueur
        if (collision.gameObject.CompareTag("Player"))
        {
            // On essaie de récupérer le script du joueur pour lui faire mal
            PlayerController2D playerScript = collision.gameObject.GetComponent<PlayerController2D>();
            
            if (playerScript != null)
            {
                playerScript.TakeDamage(1); // Inflige 1 point de dégât
            }

            // L'ennemi s'explose sur le joueur (Kamikaze)
            Destroy(gameObject);
        }
    }
}
