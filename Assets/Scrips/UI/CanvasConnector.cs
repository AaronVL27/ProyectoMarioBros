using UnityEngine;

public class VictoryCanvasConnector : MonoBehaviour
{
    private void Start()
    {
        // Registrar este canvas en el GameManager global
        GameManager.Instance.victoryCanvas = this.gameObject;

        // Debe iniciar desactivado
        this.gameObject.SetActive(false);
    }
}
