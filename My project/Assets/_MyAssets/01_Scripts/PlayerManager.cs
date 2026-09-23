using System.Net.NetworkInformation;
using Unity.Mathematics;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    bool isAlive;
    //Rotación
    float rotation;
    //Movimiento
    float moveX;
    float moveY;
    //Vlocidad desplazamiento
    [SerializeField] float desplSpeed;
    public float EnemSpeed;
    float speed;
    //Limites
    float posX;
    float posY;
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
        myinputActions.Player.Fire.started += _ => Fire();
        myinputActions.Player.MoveX.performed += ctx => moveX = ctx.ReadValue<float>();
        myinputActions.Player.MoveY.performed += ctx => moveY = ctx.ReadValue<float>();
        myinputActions.Player.MoveX.canceled += _ => moveX = 0f;
        myinputActions.Player.MoveY.canceled += _ => moveY = 0f;
        EnemSpeed = 30f;
    }
    void MovePlayer()
    {
        transform.Translate(Vector3.right * desplSpeed * moveX * Time.deltaTime, Space.World);
        transform.Translate(Vector3.up * desplSpeed * moveY * Time.deltaTime, Space.World);
        
        
    }
    private void Update()
    {
        MovePlayer();
        RotatePlayer();
        CheckPositionX(limitX);
        CheckPositionY(limitY);
        posX = transform.position.x;
        posY = transform.position.y;

    }

    void RotatePlayer()
    {
        Vector3 vectorRotZ = Vector3.forward * -maxRotationZ * moveX;
        Vector3 vectorRotX = Vector3.right * -maxRotationX * moveY;
        Vector3 vectorRot = vectorRotX + vectorRotZ;
        currentRot = Vector3.SmoothDamp(currentRot, vectorRot, ref velocity, smoothTime);
        transform.eulerAngles = currentRot;
    }
    void Fire()
    {
               

     print("pium pium");

        
    }


    private void OnEnable()
    {
        myinputActions.Enable();
    }

    private void OnDisable()
    {
        myinputActions.Disable();
    }
    bool CheckPositionX(float limitX) 
    {
        bool inLimitX;
        if (posX>limitX&&moveX>0)
        {
            inLimitX = false;
        }
        else if (posX<-limitX&&moveX<0)
        {
            inLimitX = false;
        }
        else
        {
            inLimitX = true;
        }
        return inLimitX;
    }
    bool CheckPositionY(float limitY)
    {
        bool inLimitY;
        if (posY > limitY && moveY > 0)
        {
            inLimitY = false;
        }
        else if (posY < -limitY && moveY < 0)
        {
            inLimitY = false;
        }
        else
        {
            inLimitY = true;
        }
        return inLimitY;
    }


}