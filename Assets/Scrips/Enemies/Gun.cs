using UnityEngine;

public class SimpleSpawner : MonoBehaviour
{
    public GameObject projectilePrefab;  // tu prefab con ProjectileBehaviour + Rigidbody2D
    public float shootForce = 8f;        // fuerza / velocidad del disparo
    public float spawnInterval = 2.0f;   // cada cuántos segundos spawneas un proyectil

    void Start()
    {
        InvokeRepeating(nameof(SpawnProjectile), 0f, spawnInterval);
    }


    void SpawnProjectile()
    {
        // Instancia el prefab en la posición y rotación del spawner
        GameObject newProj = Instantiate(projectilePrefab, transform.position, transform.rotation);

        // Obtén su Rigidbody2D
        Rigidbody2D rb = newProj.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            // Define dirección: derecha o izquierda
            Vector2 direction = -transform.right;
            // Aplica la fuerza con impulso
            rb.AddForce(direction * shootForce, ForceMode2D.Impulse);
        }
    }
}
