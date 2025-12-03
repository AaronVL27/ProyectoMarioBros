using UnityEngine;
using UnityEngine.SceneManagement;

public class LIfeControl : MonoBehaviour
{

    public AudioClip Deadsfx;


    Rigidbody2D playerRigidbody;
    void Start()
    {
        playerRigidbody = GetComponent<Rigidbody2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Dead"))
        {
            AudioManager.instance.PlaySFX(Deadsfx);
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        }

        if (collision.gameObject.CompareTag("Finish"))
        {
            GameManager.Instance.ChangeScene("Level2");

        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Dead"))
        {
            AudioManager.instance.PlaySFX(Deadsfx);
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        }



    }
}

