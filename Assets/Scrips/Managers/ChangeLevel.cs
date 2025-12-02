using UnityEngine;

public class ChangeLevel : MonoBehaviour
{
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameManager.Instance.ChangeScene("Level2");
        }
    }
}
