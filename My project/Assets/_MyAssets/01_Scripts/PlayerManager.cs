using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    bool isAlive;
    public float speed;
    [SerializeField] float desplSpeed;

   
    float moveX;
    float moveY;
    MyinputActions myinputActions;

    float posx;
    float mylimit ;
    private void Awake()
    {

        myinputActions = new MyinputActions();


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

        posx = transform.position.x;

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