using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage = 1; // Dégâts de cette balle spécifique

    // Cette fonction est appelée par le Player juste après l'instantiation
    public void Setup(Vector2 direction, float speed, int dmg, float size, float range)
    {
        this.damage = dmg;

        // 1. Appliquer la taille
        transform.localScale = Vector3.one * size;

        // 2. Appliquer la vitesse
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = direction.normalized * speed;

        // 3. Calculer la durée de vie basée sur la distance (Range)
        // Temps = Distance / Vitesse
        float lifetime = range / speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // Ajouter des points
            UIManager ui = FindObjectOfType<UIManager>();
            if (ui != null)
            {
                ui.AddScore(10);
            }
            
            // Détruire la balle
            Destroy(gameObject);
            
            // Appliquer les dégâts à l'ennemi
            EnemyAI enemyScript = other.GetComponent<EnemyAI>();
            if (enemyScript != null)
            {
                enemyScript.TakeDamage(damage); // On utilise la variable damage
            }
        }
    }
}
