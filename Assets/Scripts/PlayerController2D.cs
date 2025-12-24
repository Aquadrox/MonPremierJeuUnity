using UnityEngine;
using UnityEngine.InputSystem; // Nécessaire pour le nouveau système d'input
using UnityEngine.SceneManagement; // Nécessaire pour recharger la scène

public class PlayerController2D : MonoBehaviour
{
    // Variables exposées dans l'inspecteur Unity
    public float moveSpeed = 5f;
    public GameObject bulletPrefab; // Le modèle de la balle (Prefab)
    public Transform firePoint;     // L'endroit d'où part la balle
    public float bulletForce = 20f; // La vitesse de la balle
    
    // Santé
    public int maxHealth = 3;
    private int currentHealth;

    // Références internes
    private Rigidbody2D rb;
    private Camera cam;
    
    // Référence au manager d'interface
    public UIManager uiManager;

    // Variables de données
    private Vector2 movement;
    private Vector2 mousePos;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;
        currentHealth = maxHealth; // On commence avec la vie pleine
        
        // On cherche le UIManager s'il n'est pas assigné manuellement
        if (uiManager == null)
        {
            uiManager = FindObjectOfType<UIManager>();
        }
        
        // Initialiser l'UI au démarrage
        if (uiManager != null)
        {
            uiManager.UpdateHealthUI(currentHealth);
        }
    }
    
    // Fonction appelée quand le joueur se fait toucher
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("Aïe ! Vie restante : " + currentHealth);

        // Mise à jour visuelle des coeurs et FLASH
        if (uiManager != null)
        {
            uiManager.UpdateHealthUI(currentHealth);
            uiManager.TriggerDamageFlash(); // On déclenche le flash visuel
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("GAME OVER !");
        // Recharger la scène actuelle pour recommencer
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void Update()
    {
        // 1. Gestion des déplacements avec le Nouveau Système d'Input (Clavier)
        // On vérifie directement l'état du clavier
        float moveX = 0f;
        float moveY = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveY = 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveY = -1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveX = 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveX = -1f;
        }

        movement = new Vector2(moveX, moveY).normalized; // .normalized évite d'aller plus vite en diagonale

        // 2. Gestion de la position de la souris avec le Nouveau Système
        if (Mouse.current != null)
        {
            // Mouse.current.position.ReadValue() remplace Input.mousePosition
            mousePos = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());

            // 3. Gestion du Tir (Clic Gauche)
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                Shoot();
            }
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return; // Sécurité si on a oublié de lier les objets

        // 1. Créer la balle (Instantiate)
        // On la crée à la position du firePoint, avec la rotation du firePoint
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // 2. Lui donner de la vitesse (Force)
        Rigidbody2D rbBullet = bullet.GetComponent<Rigidbody2D>();
        // AddForce en mode Impulse donne une impulsion instantanée (comme un coup de pied)
        rbBullet.AddForce(firePoint.up * bulletForce, ForceMode2D.Impulse);
    }

    void FixedUpdate()
    {
        // 3. Appliquer le mouvement physique
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);

        // 4. Appliquer la rotation
        Vector2 lookDir = mousePos - rb.position;
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f;
        rb.rotation = angle;
    }
}
