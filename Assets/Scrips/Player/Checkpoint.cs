using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Guarda la posición del checkpoint en el jugador
            other.GetComponent<PlayerRespawn>().respawnPosition = transform.position;
            Debug.Log("Checkpoint activado en: " + transform.position);
            // opcional: desactivar este trigger para que no lo vuelva a activar
            // gameObject.SetActive(false);
        }
    }
}
