using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


    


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
        

        AudioManager.instance.PlayMusicNoLoop(Deadfx);
        AudioManager.instance.Mute();
        GetComponent<Animator>().SetBool("isDead", true);

        playerRigidbody.linearVelocity = Vector2.zero;
        playerRigidbody.bodyType = RigidbodyType2D.Kinematic;
        
        Time.timeScale = 0;  

        yield return new WaitForSecondsRealtime(1f);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1;
        AudioManager.instance.UnMute();
        
    }

}

