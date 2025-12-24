using UnityEngine;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    public float speed = 3f;
    public int maxHealth = 1; // Vie de base
    private int currentHealth;

    public GameObject explosionEffect; 
    public GameObject xpOrbPrefab; // La bille d'XP à lâcher

    private Transform player;
    private Rigidbody2D rb;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth; // Init vie
        rb = GetComponent<Rigidbody2D>();
        
        GameObject playerObj = GameObject.Find("Player"); 
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    // Nouvelle méthode pour recevoir des dégâts variables
    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void FixedUpdate()
    {
        // Si l'ennemi est mort, il ne bouge plus
        if (isDead) return;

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

    // Nouvelle méthode pour gérer la mort propre
    public void Die()
    {
        if (isDead) return;
        isDead = true;

        // On arrête tout mouvement physique
        rb.linearVelocity = Vector2.zero;
        rb.isKinematic = true; 
        
        // On désactive le collider pour ne pas être touché une 2ème fois
        GetComponent<Collider2D>().enabled = false;

        // On lance la séquence de mort
        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence()
    {
        // 1. Freeze frame : on attend 0.1 seconde
        yield return new WaitForSeconds(0.1f);

        // 2. Explosion : on fait apparaître les particules
        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
            
            // On fait aussi trembler la caméra ici
            if (CameraShake.instance != null)
            {
                CameraShake.instance.Shake();
            }
        }

        // 3. Drop d'XP (Bille Laser)
        if (xpOrbPrefab != null)
        {
            Instantiate(xpOrbPrefab, transform.position, Quaternion.identity);
        }

        // 4. Disparition
        Destroy(gameObject);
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

            // L'ennemi meurt (kamikaze)
            Die();
        }
    }
}

