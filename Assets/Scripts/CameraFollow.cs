using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private float yOffset = 0f;

    private float highestY;

    void Start()
    {
        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) target = playerObj.transform;
        }

        if (target != null)
        {
            highestY = target.position.y;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;
        if (target.position.y > highestY)
        {
            highestY = target.position.y;
        }

        Vector3 targetPosition = new Vector3(transform.position.x, highestY + yOffset, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
    }
    public void ResetCameraPosition(Vector3 newPosition)
    {
        highestY = newPosition.y;
        transform.position = new Vector3(transform.position.x, newPosition.y, transform.position.z);
    }
}