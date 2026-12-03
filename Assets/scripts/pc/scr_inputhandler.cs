using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class scr_inputhandler : MonoBehaviour
{
    #region Deklaration
    InputAction dodge_r_action;
    InputAction dodge_l_action;
    InputAction interact_action;
    InputAction jump_action;
    InputAction pause_menu;

    [SerializeField] private GameObject pause_menu_canvas;

    [SerializeField] private GameObject player_cam;
    public Rigidbody rb;

    private bool posleft = false;
    private bool posright = false;

    private int gamepaused = 0;

    private float posX_player = 0;
    private float posY_player = 0;
    private float posZ_player = 0;

    private float posY_cam = 0;
    private float posZ_cam = 0;

    public bool is_interact = false;

    CharacterController cc;
    #endregion
    
    private void Awake()
    {
        dodge_r_action = InputSystem.actions.FindAction("dodge_right");
        dodge_l_action = InputSystem.actions.FindAction("dodge_left");
        interact_action = InputSystem.actions.FindAction("interact");
        jump_action = InputSystem.actions.FindAction("jump");
        pause_menu = InputSystem.actions.FindAction("pause_menu");

        posY_cam = player_cam.transform.position.y;
        posZ_cam = player_cam.transform.position.z;

        posY_player = transform.position.y;
        posZ_player = transform.position.z;

        rb = GetComponent<Rigidbody>();
    }

    #region Spieler Interaktion Methoden
    public void dodge_left()
    {
        if (dodge_l_action.WasPressedThisFrame())
        {
            if (posright == true)
            {
                posX_player = 0f;
                transform.position = new Vector3(posX_player, posY_player, posZ_player);
                player_cam.transform.position = new Vector3(posX_player, posY_cam, posZ_cam);
                posright = false;
            }
            else
            {
                posX_player = -2.5f;
                transform.position = new Vector3(posX_player, posY_player, posZ_player);
                player_cam.transform.position = new Vector3(posX_player, posY_cam, posZ_cam);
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
                posX_player = 0;
                transform.position = new Vector3(posX_player, posY_player, posZ_player);
                player_cam.transform.position = new Vector3(posX_player, posY_cam, posZ_cam);
                posleft = false;
            }
            else
            {
                posX_player = 2.5f;
                transform.position = new Vector3(posX_player, posY_player, posZ_player);
                player_cam.transform.position = new Vector3(posX_player, posY_cam, posZ_cam);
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

        posY_player = rb.position.y;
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