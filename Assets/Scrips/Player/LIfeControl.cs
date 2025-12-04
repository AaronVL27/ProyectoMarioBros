using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

    


public class LIfeControl : MonoBehaviour
{

    public AudioClip Deadfx;


    Rigidbody2D playerRigidbody;
    void Start()
    {
        playerRigidbody = GetComponent<Rigidbody2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Dead"))
        {

            StartCoroutine(DeathRoutine());

        }

        if (collision.gameObject.CompareTag("Finish"))
        {
            GameManager.Instance.ChangeScene("Level2");

        }

        if (collision.gameObject.CompareTag("Win"))
        {
            GameManager.Instance.ShowVictory();
        }
    }
    IEnumerator DeathRoutine()
    {
        //  Reproducir sonido de muerte
        AudioManager.instance.PlaySFX(Deadfx);

        // Congelar movimiento del jugador
        playerRigidbody.linearVelocity = Vector2.zero;
        playerRigidbody.bodyType = RigidbodyType2D.Kinematic;

        //  Congelar enemigos
        Time.timeScale = 0;  // Esto congela TODO excepto el Audio

        //  Esperar 3 segundos (pero como el tiempo está congelado usamos tiempo real)
        yield return new WaitForSecondsRealtime(3f);

        //  Reiniciar nivel
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}

