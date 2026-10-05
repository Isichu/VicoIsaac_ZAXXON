using System.Net.NetworkInformation;
using Unity.Mathematics;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    bool isAlive;
    //Movimiento
    float moveX;
    float moveY;
    //Velocidad desplazamiento
    [SerializeField] float desplSpeed;
    public float EnemSpeed;
    float speed;
    //Limites
    
    
    [SerializeField] float limitX;
    [SerializeField] float limitY;
    MyinputActions myinputActions;

   
    //Rotación suavizada
    float maxRotationZ = 45f;
    float maxRotationX = 15f;
    Vector3 currentRot;
    Vector3 velocity = Vector3.zero; //Velocidad de rotación autoreferenciada
    [SerializeField] float smoothTime = 0.3f;

    private void Awake()
    {
        RotatePlayer();
        myinputActions = new MyinputActions();
        myinputActions.Player.MoveX.performed += ctx => moveX = ctx.ReadValue<float>();
        myinputActions.Player.MoveY.performed += ctx => moveY = ctx.ReadValue<float>();
        myinputActions.Player.MoveX.canceled += _ => moveX = 0f;
        myinputActions.Player.MoveY.canceled += _ => moveY = 0f;
        EnemSpeed = 60f;
    }
    void MovePlayer()
    {
        transform.Translate(Vector3.right * desplSpeed * moveX * Time.deltaTime, Space.World);
        transform.Translate(Vector3.up * desplSpeed * moveY * Time.deltaTime, Space.World);
        float x = Mathf.Clamp(transform.position.x, -limitX, limitX);
        float y = Mathf.Clamp(transform.position.y, -limitY, limitY);

        transform.position = new Vector3( x,y,transform.position.z);
    }
    private void Update()
    {
        MovePlayer();
        RotatePlayer();
              
    }

    void RotatePlayer()
    {
        Vector3 vectorRotZ = Vector3.forward * -maxRotationZ * moveX;
        Vector3 vectorRotX = Vector3.right * -maxRotationX * moveY;
        Vector3 vectorRot = vectorRotX + vectorRotZ;
        currentRot = Vector3.SmoothDamp(currentRot, vectorRot, ref velocity, smoothTime);
        transform.eulerAngles = currentRot;
    }

    private void OnEnable()
    {
        myinputActions.Enable();
    }

    private void OnDisable()
    {
        myinputActions.Disable();
    }



}