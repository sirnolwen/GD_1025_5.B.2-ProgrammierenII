using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class scr_inputhandler : MonoBehaviour
{
    InputAction dodge_r_action;
    InputAction dodge_l_action;
    InputAction interact_action;
    InputAction jump_action;

    private bool posleft = false;
    private bool posright = false;

    private bool tst1 = false;
    private bool tst2 = false;

    private Vector2 character;

    private void Awake()
    {
        //Debug.Log(InputSystem.actions.FindAction("dodge"));
        dodge_r_action = InputSystem.actions.FindAction("dodge_right");
        dodge_l_action = InputSystem.actions.FindAction("dodge_left");
        interact_action = InputSystem.actions.FindAction("interact");
        jump_action = InputSystem.actions.FindAction("jump");

    }

    private void Update()
    {
        dodge_left();
        dodge_right();
        interact();
        jump();

    }


    private void dodge_left()
    {
        if (dodge_l_action.IsPressed())
        {

            if (posright == true)
            {
                Debug.Log("pos 0");
                transform.position = new Vector3(0f, 0.901f, -2.36f);
                posright = false;
                
            }
            else 
            {
                Debug.Log("pos -2.5");
                transform.position = new Vector3(-2.5f, 0.901f, -2.36f);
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
                Debug.Log("pos 0");
                transform.position = new Vector3(0f, 0.901f, -2.36f);
                posleft = false;
               
            }
            else
            {
                Debug.Log("pos 2.5");
                transform.position = new Vector3(2.5f, 0.901f, -2.36f);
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
            Debug.Log(jump_action);

        }
    }
}
