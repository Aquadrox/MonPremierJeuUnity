using UnityEngine;
using System.Collections; // Nécessaire pour les Coroutines

public class Spawner : MonoBehaviour
{
    public GameObject enemyPrefab; // Le modèle d'ennemi à faire apparaître
    public float spawnInterval = 2f; // Temps entre chaque apparition
    public Transform player; // Référence au joueur pour spawner autour de lui

    void Start()
    {
        // On lance la coroutine (une boucle temporelle)
        StartCoroutine(SpawnEnemyRoutine());
        
        // Si le joueur n'est pas assigné manuellement, on le cherche
        if (player == null)
        {
            GameObject p = GameObject.Find("Player");
            if (p != null) player = p.transform;
        }
    }

    IEnumerator SpawnEnemyRoutine()
    {
        // Boucle infinie (tant que le jeu tourne)
        while (true)
        {
            // 1. Attendre X secondes
            yield return new WaitForSeconds(spawnInterval);

            // 2. Calculer une position aléatoire autour du joueur
            // Random.insideUnitCircle renvoie un point au hasard dans un cercle de rayon 1
            // On multiplie par 10 pour agrandir le cercle (rayon 10)
            // On ajoute la position du joueur pour que ce soit centré sur lui
            Vector2 spawnPos = (Vector2)player.position + Random.insideUnitCircle.normalized * 10f;

            // 3. Faire apparaître l'ennemi
            Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        }
    }
}
