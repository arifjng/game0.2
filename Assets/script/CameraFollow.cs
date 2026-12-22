using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform trackingObject;

    private void Update()
    {
        transform.position = new Vector3(trackingObject.position.x, transform.position.y, transform.position.z);
    }
}

    

