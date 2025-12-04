using UnityEngine;

public class PauseConector : MonoBehaviour
{
    private void Start()
    {
        // Registrar este canvas en el GameManager global
        GameManager.Instance.pauseCanvas = this.gameObject;

        // Debe iniciar desactivado
        this.gameObject.SetActive(false);
}   }
