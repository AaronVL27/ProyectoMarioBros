using System;
using UnityEngine;

public class CameraController : MonoBehaviour
{

    public Transform playerTransform;
    
    public Vector3 offset;

    void LateUpdate()
    {
        FollowYPosition();

        if (playerTransform.position.x > - 1)
        {
            FollowxPosition();
        }
    }


    void FollowxPosition()
    {
        Vector3 newPosition = transform.position;
        newPosition.z = playerTransform.position.z;
        newPosition.y = playerTransform.position.y;
        transform.position = newPosition + offset;
    }

    void FollowYPosition()
    {
        float camPosY = Mathf.Clamp(playerTransform.position.y, 0, Mathf.Infinity);
        transform.position = new Vector3(transform.position.x, camPosY, transform.position.z) + offset;
    }

}
