using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    [HideInInspector]
    public Vector3 respawnPosition;

    void Start()
    {
        respawnPosition = transform.position;  // por defecto: posición inicial
    }

    public void Respawn()
    {
        transform.position = respawnPosition;
        // También puedes resetear velocidad, vida, animaciones, etc. si lo necesitas
    }
}
