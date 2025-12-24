using UnityEngine;

public class Bullet : MonoBehaviour
{
    // On détruit la balle après 2 secondes pour ne pas surcharger le jeu
    // (Sinon les balles partiraient à l'infini et Unity finirait par ramer)
    void Start()
    {
        Destroy(gameObject, 2f);
    }

    // Ce sera utile plus tard pour détecter quand on touche un ennemi
    void OnTriggerEnter2D(Collider2D other)
    {
        // Si on touche quelque chose qui a le tag "Enemy" (on fera ça à l'étape 3)
        if (other.CompareTag("Enemy"))
        {
            // Ajouter des points au score
            UIManager ui = FindObjectOfType<UIManager>();
            if (ui != null)
            {
                ui.AddScore(10); // +10 points par ennemi
            }
            
            // Faire trembler la caméra !
            if (CameraShake.instance != null)
            {
                CameraShake.instance.Shake();
            }

            // On détruit la balle
            Destroy(gameObject);
            
            // On détruit l'ennemi touché !
            Destroy(other.gameObject);
        }
    }
}
