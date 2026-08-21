using UnityEngine;

public class BackgroundFollowY : MonoBehaviour
{
    private Transform cameraTransform;
    private float yOffset;

    void Start()
    {
        if (Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
            yOffset = transform.position.y - cameraTransform.position.y;
        }
    }

    void LateUpdate()
    {
        if (cameraTransform != null)
        {
            Vector3 newPosition = transform.position;
            newPosition.y = cameraTransform.position.y + yOffset;
            transform.position = newPosition;
        }
    }
}