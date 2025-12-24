using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    // --- Tremblement ---
    public float shakeDuration = 0.1f;
    public float shakeMagnitude = 0.2f;

    // --- Suivi du Joueur ---
    public Transform target; // La cible à suivre (le Player)
    public float smoothSpeed = 5f; // Vitesse de lissage (plus c'est haut, plus c'est rapide)
    public Vector3 offset = new Vector3(0, 0, -10); // Décalage (Z doit être -10 pour voir la 2D)

    private Vector3 shakeOffset = Vector3.zero; // Le décalage ajouté par le tremblement

    public static CameraShake instance;

    void Awake()
    {
        instance = this;
    }

    void LateUpdate()
    {
        if (target != null)
        {
            // 1. Calculer la position désirée (Joueur + Offset)
            Vector3 desiredPosition = target.position + offset;
            
            // 2. Lisser le mouvement (Lerp) pour que ce soit fluide
            // On bouge de "position actuelle" vers "position désirée"
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
            
            // 3. Appliquer le tremblement par-dessus
            transform.position = smoothedPosition + shakeOffset;
        }
    }

    public void Shake()
    {
        StopAllCoroutines();
        StartCoroutine(ShakeRoutine());
    }

    IEnumerator ShakeRoutine()
    {
        float elapsed = 0.0f;

        while (elapsed < shakeDuration)
        {
            // Générer un tremblement aléatoire
            float x = Random.Range(-1f, 1f) * shakeMagnitude;
            float y = Random.Range(-1f, 1f) * shakeMagnitude;

            // On stocke ce tremblement dans shakeOffset au lieu de toucher transform directement
            shakeOffset = new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Remettre le tremblement à zéro à la fin
        shakeOffset = Vector3.zero;
    }
}
