using UnityEngine;

public class CameraManger : MonoBehaviour
{
    [SerializeField] Transform playerTransform;
    public float verticaloffset = 3f;
    public float distance = -15f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MyinputActions myinputActions;
        myinputActions = new MyinputActions();
    }

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 offset = new Vector3(0f, verticaloffset, distance);
        transform.position = playerTransform.position + offset;

    }
}
