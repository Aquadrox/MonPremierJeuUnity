using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController2D : MonoBehaviour
{
    [Header("Movement Stats")]
    public float moveSpeed = 5f;       // Vitesse max
    public float acceleration = 50f;   // À quelle vitesse on atteint la vitesse max (plus c'est haut, plus c'est réactif)

    [Header("Combat Stats")]
    public int damage = 1;             // Dégâts par balle
    public float bulletSpeed = 10f;    // Vitesse des projectiles
    public int bulletCount = 1;        // Nombre de balles (Multishot)
    public float bulletSize = 1f;      // Taille des balles
    public float fireRate = 0.2f;      // Délai entre chaque tir (en secondes)
    public float bulletRange = 10f;    // Distance max parcourue

    [Header("Health")]
    public int maxHealth = 3;
    private int currentHealth;

    [Header("References")]
    public GameObject bulletPrefab;
    public Transform firePoint;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector2 mousePosition;
    private Camera mainCamera;
    
    private float nextFireTime = 0f; // Pour gérer la cadence de tir
    private bool isFiring = false; // Pour le tir automatique

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
        currentHealth = maxHealth;

        // Init UI
        UIManager ui = FindObjectOfType<UIManager>();
        if (ui != null)
        {
            ui.UpdateHealthUI(currentHealth);
        }
    }

    // --- INPUT SYSTEM (Appelé automatiquement) ---
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnLook(InputValue value)
    {
        mousePosition = value.Get<Vector2>();
    }

    // Renommé de OnFire à OnAttack pour correspondre à l'action "Attack" définie dans l'Input System
    public void OnAttack(InputValue value)
    {
        // value.isPressed renvoie vrai quand on appuie, faux quand on relâche
        isFiring = value.isPressed;
    }

    // --- LOGIQUE ---
    void Update()
    {
        // DEBUG SOURIS : On force la lecture de la position souris si elle est dispo
        if (Mouse.current != null)
        {
            mousePosition = Mouse.current.position.ReadValue();
            
            // FIX TIR : On lit directement l'état du clic gauche
            // Cela garantit que isFiring devient faux dès qu'on relâche
            isFiring = Mouse.current.leftButton.isPressed;
        }

        // Gestion du tir automatique
        if (isFiring && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void FixedUpdate()
    {
        // DEBUG: Vérifions si le code s'exécute et ce que sont les valeurs
        // À retirer une fois le problème réglé
        // Debug.Log($"MoveInput: {moveInput}, Speed: {moveSpeed}, Accel: {acceleration}");

        // 1. Déplacement avec Accélération
        // On calcule la vitesse cible
        Vector2 targetVelocity = moveInput * moveSpeed;
        
        // On s'approche progressivement de cette vitesse (lisse le mouvement)
        // NOTE: Utiliser rb.velocity pour Unity 2022 et avant.
        rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);

        // 2. Rotation (Regarder la souris)
        Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(mousePosition);
        Vector2 lookDir = mouseWorldPos - rb.position;
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f;
        rb.rotation = angle;
    }

    void Shoot()
    {
        // Calcul pour le Multishot (Tir en éventail)
        // Si bulletCount > 1, on étale les tirs sur un arc
        float spreadAngle = 15f; // Angle entre chaque balle
        float startAngle = -((bulletCount - 1) * spreadAngle) / 2f; // Angle de départ centré

        for (int i = 0; i < bulletCount; i++)
        {
            // Calcul de l'angle de cette balle spécifique
            float currentAngle = startAngle + (i * spreadAngle);
            
            // On prend la rotation actuelle du joueur et on ajoute l'angle de décalage
            Quaternion rotation = transform.rotation * Quaternion.Euler(0, 0, currentAngle);

            // Instantiation
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, rotation);

            // Configuration de la balle avec NOS stats
            Bullet bulletScript = bullet.GetComponent<Bullet>();
            if (bulletScript != null)
            {
                // On calcule la direction précise en fonction de la rotation
                Vector2 dir = rotation * Vector2.up; 
                bulletScript.Setup(dir, bulletSpeed, damage, bulletSize, bulletRange);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("Player Health: " + currentHealth);

        // Update UI
        UIManager ui = FindObjectOfType<UIManager>();
        if (ui != null)
        {
            ui.UpdateHealthUI(currentHealth);
            ui.TriggerDamageFlash();
        }

        if (currentHealth <= 0)
        {
            // Game Over
            Debug.Log("GAME OVER");
            // Recharge la scène pour l'instant
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }
    }
}
