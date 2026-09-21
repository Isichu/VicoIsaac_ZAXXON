using System.Net.NetworkInformation;
using Unity.Mathematics;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    bool isAlive;
    [SerializeField] float desplSpeed;
    float maxRotation = 45f;
    float rotation;
    float rotSpeed = 5f;
    
    float moveX;
    float moveY;

    MyinputActions myinputActions;
    float posx;
    float mylimit;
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

    }

    private void Update()
    {
        
        transform.Translate(Vector3.right * desplSpeed * moveX * Time.deltaTime, Space.World);
        transform.Translate(Vector3.up * desplSpeed * moveY * Time.deltaTime, Space.World);
        transform.Rotate(Vector3.forward * rotation * rotSpeed * Time.deltaTime * -180f);
        posx = transform.position.x;

    }

    void RotatePlayer()
    {
        transform.eulerAngles = Vector3.forward * maxRotation * 180f;  
        origin= transform.eulerAngles;
        destiny = Vector3.forward * moveX * -maxRotation;

    
    
    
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