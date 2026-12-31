using UnityEngine;

public class CameraManger : MonoBehaviour
{
    [SerializeField] Transform playerTransform;
    [SerializeField] float smoothTime = 0.15f;
    public float verticaloffset = 0f;
    public float distance = -15f;

    Vector3 velocity;

    void LateUpdate()
    {
        Vector3 target = playerTransform.position + new Vector3(0f, verticaloffset, distance);
        transform.position = Vector3.SmoothDamp(transform.position, target, ref velocity, smoothTime);
    }
}
