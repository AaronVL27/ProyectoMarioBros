using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyBehaviour : MonoBehaviour
{
    public Transform[] patrolPoints;
    public enum EnemyState { Patrolling, Following }
    public EnemyState actualState;
    public float speed = 2f;

    [Header("Player check settings")]

    public bool checkPlayer;
    public float radius;
    public float distance;



    void Update()
    {


        checkPlayer = Physics2D.CircleCast(transform.position, radius, Vector2.down, distance, LayerMask.GetMask("Player"));



        switch (actualState)
        {
            case EnemyState.Patrolling:
                Patrol();
                break;
            case EnemyState.Following:
                FollowPlayer();
                break;
        }
    }

void Patrol()
   {
        bool toRight = true;



        if (toRight)
        {
            transform.Translate(Vector2.right * Time.deltaTime * speed);
        }
        else
        {
            transform.Translate(Vector2.left * Time.deltaTime* speed);
        }
    }

    void FollowPlayer()
    {
        
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position + Vector3.down * distance, radius);

    }




}
