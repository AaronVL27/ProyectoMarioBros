using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    public Transform[] patrolPoints;
    public enum EnemyState { Patrolling, Following }
    public EnemyState actualState;
    public float speed = 2f;



    void Update()
    {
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
            transform.Translate(Vector2.right * Time.deltaTime * epeed);
        }
        else
        {
            transform.Translate(Vector2.left * Time.deltaTime* speed);
        }
    }

    void FollowPlayer()
    {
        
    }


}
