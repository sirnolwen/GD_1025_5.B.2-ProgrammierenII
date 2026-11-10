using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class scr_inputhandler : MonoBehaviour
{
    InputAction dodge_r_action;
    InputAction dodge_l_action;
    InputAction interact_action;
    InputAction jump_action;

    public Rigidbody rb;

    private bool posleft = false;
    private bool posright = false;

    private bool tst1 = false;
    private bool tst2 = false;

    private float posX = 0;
    private float posY = 0.901f;

    private float posZ = -2.36f;
    

    private void Awake()
    {
        //Debug.Log(InputSystem.actions.FindAction("dodge"));
        dodge_r_action = InputSystem.actions.FindAction("dodge_right");
        dodge_l_action = InputSystem.actions.FindAction("dodge_left");
        interact_action = InputSystem.actions.FindAction("interact");
        jump_action = InputSystem.actions.FindAction("jump");

        rb = GetComponent<Rigidbody>();

    }

    private void Update()
    {
        dodge_left();
        //dodge_right();
        //interact();
        jump();
        Debug.Log(transform.position);
    }


    private void dodge_left()
    {
        if (dodge_l_action.IsPressed())
        {

            if (posright == true)
            {
                posX = 0f;
                Debug.Log(posX);
                transform.position = new Vector3(posX, posY, posZ);
                posright = false;
                
            }
            else 
            {
                posX = -2.5f;
                Debug.Log(posX);
                transform.position = new Vector3(posX, posY, posZ);
                posleft = true;
                

            }
        }

    }

    private void dodge_right()
    {
        if (dodge_r_action.IsPressed())
        {
            if (posleft == true)
            {
                posX = 0;
                Debug.Log(posX);
                transform.position = new Vector3(posX, posY, posZ);
                posleft = false;
               
            }
            else
            {
                posX = 2.5f;
                Debug.Log(posX);
                transform.position = new Vector3(posX, posY, posZ);
                posright = true;
               
            }
     
        }

    }

    private void interact()
    {
        if (interact_action.IsPressed()) 
        {
            Debug.Log(interact_action);
        
        
        }
    }

    private void jump()
    {
        if (jump_action.IsPressed())
        {
            posY = 5f;
           

            rb.AddForce(Vector3.up, ForceMode.Impulse);
            //transform.position = new Vector3(posX, posY, posZ);

        }
    }
}
