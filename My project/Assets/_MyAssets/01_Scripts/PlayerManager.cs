using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    bool isAlive;
    public float speed;
    [SerializeField] float desplSpeed; 


    float moveX;
    float moveY;
    InputAction myinputActions;



    private void Awake()    
    {

        myinputActions = new InputAction();

        
        myinputActions.Player.Fire.started += _ => Fire();

        myinputActions.Player.MoveX.performed += ctx => moveX = ctx.ReadValue<float>();
        myinputActions.Player.MoveY.performed += ctx => moveY = ctx.ReadValue<float>();
        myinputActions.Player.MoveX.canceled += _ => moveX = 0f;
        myinputActions.Player.MoveY.canceled += _ => moveY = 0f;


    }

    private void Update()
    {
        transform.Translate(Vector3.right * desplSpeed * moveX * Time.deltaTime);
        transform.Translate(Vector3.up * desplSpeed * moveY * Time.deltaTime);

    }


    void Fire()
    {
       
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