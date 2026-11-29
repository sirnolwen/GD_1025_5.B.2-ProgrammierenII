using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class scr_inputhandler : MonoBehaviour
{
    #region Deklaration
    //Lade InputActions in das Script
    InputAction dodge_r_action;
    InputAction dodge_l_action;
    InputAction interact_action;
    InputAction jump_action;
    InputAction pause_menu;

    [SerializeField] private GameObject pause_menu_canvas;


    //Lädt den Rigidbody des Characters in das Script
    public Rigidbody rb;

    //Deklaration 2 um festlegen zu können, wo sich der Spieler auf dem Feld befindet.
    private bool posleft = false;
    private bool posright = false;

    private int gamepaused = 0;

    // Deklaration der Spieler position. Eingebene Werte ist das Feld in der Mitte.
    private float posX = 0;
    private float posY = 0.901f;
    private float posZ = -2.36f;

    public bool is_interact = false;

    CharacterController charactercontroller2;
    #endregion

    
    private void Awake()
    {
        //Debug.Log(InputSystem.actions.FindAction("dodge"));
        dodge_r_action = InputSystem.actions.FindAction("dodge_right");
        dodge_l_action = InputSystem.actions.FindAction("dodge_left");
        interact_action = InputSystem.actions.FindAction("interact");
        jump_action = InputSystem.actions.FindAction("jump");
        pause_menu = InputSystem.actions.FindAction("pause_menu");

        

        rb = GetComponent<Rigidbody>();
    }

    #region Spieler Interaktion Methoden
    public void dodge_left()
    {
        if (dodge_l_action.WasPressedThisFrame())
        {
            if (posright == true)
            {
                posX = 0f;
                transform.position = new Vector3(posX, posY, posZ);
                posright = false;
            }
            else
            {
                posX = -2.5f;
                transform.position = new Vector3(posX, posY, posZ);
                posleft = true;
            }
            return;
        }
    }

    public void dodge_right()
    {
        if (dodge_r_action.WasPressedThisFrame())
        {
            if (posleft == true)
            {
                posX = 0;
                transform.position = new Vector3(posX, posY, posZ);
                posleft = false;
            }
            else
            {
                posX = 2.5f;
                transform.position = new Vector3(posX, posY, posZ);
                posright = true;
            }
            return;
        }
    }

    public void interact()
    {
        if (interact_action.WasPressedThisFrame()) 
        {
            is_interact = true;
            Debug.Log(is_interact);
        }
        if (interact_action.WasReleasedThisFrame())
        {
            is_interact = false;
            Debug.Log(is_interact);
        }
    }

    public void jump()
    {
        if (jump_action.WasPressedThisFrame())
        {
            rb.AddForce(Vector3.up, ForceMode.Impulse);
        }

        posY = rb.position.y;
    }
    public void open_pause_menu()
    {
        if (pause_menu.WasPressedThisFrame())
        {
            gamepaused++;
        }

        if (pause_menu.WasPressedThisFrame() && gamepaused == 1)
        {
            Time.timeScale = 0;
            //Debug.Log(gamepaused);
            pause_menu_canvas.SetActive(true);
        }
    }

    public void close_pause_menu()
    {
        if (gamepaused == 2)
        {
            Time.timeScale = 1;
            //Debug.Log(gamepaused);
            pause_menu_canvas.SetActive(false);
            gamepaused = 0;
        }
    }
    #endregion
}