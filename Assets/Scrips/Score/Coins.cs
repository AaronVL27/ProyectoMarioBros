using UnityEngine;

public class Coins : MonoBehaviour
{


    public AudioClip coinsfx;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {

            AudioManager.instance.PlaySFX(coinsfx);
            Destroy(this.gameObject);
        }
    }
}
