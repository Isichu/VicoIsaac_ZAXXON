using System.Net.NetworkInformation;
using Unity.Mathematics;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    bool isAlive;

    float rotation;
    float rotSpeed = 5f;
    
    float moveX;
    float moveY;
    
    [SerializeField] float desplSpeed;
    public float EnemSpeed;
    float speed;
    
    MyinputActions myinputActions;

    float posx;
    float mylimit;

    //Rotación suavizada
    float maxRotationZ = 45f;
    float maxRotationX = 5f;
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
        myinputActions.Player.Rotation.performed += ctx => rotation = ctx.ReadValue<float>();
        myinputActions.Player.Rotation.canceled += _ => rotation = 0f;
        EnemSpeed = 50f;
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

        posx = transform.position.x;

    }

    void RotatePlayer()
    {
        transform.Rotate(Vector3.forward * rotation * rotSpeed * Time.deltaTime * -180f);
        Vector3 vectorRotZ = Vector3.forward * -maxRotationZ * moveX;
        Vector3 vectorRotX = Vector3.right * -maxRotationX * moveY;
        Vector3 vectorRot = vectorRotX + vectorRotZ;
        currentRot = Vector3.SmoothDamp(currentRot, vectorRot, ref velocity, smoothTime);
        transform.eulerAngles = currentRot;
    }
    void Fire()
    {
        if (isAlive)
        {

            print("pium pium");

        }
    }


    private void OnEnable()
    {
        myinputActions.Enable();
    }

    private void OnDisable()
    {
        myinputActions.Disable();
    }
    bool CheckPosition(float limitX) 
    {
        bool inLimit;
        if (posx>mylimit&&moveX>0)
        {
            inLimit = false;
        }
        else if (posx<-mylimit&&moveX<0)
        {
            inLimit = false;
        }
        else
        {
            inLimit = true;
        }
        return inLimit;
    }
    






}