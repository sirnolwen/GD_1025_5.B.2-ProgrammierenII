using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using System;
using Unity.VisualScripting;

public class scr_inputhandler : MonoBehaviour
{
    #region Skript Inputs, SerializeField, Events, Deklaration
    InputAction dodge_r_action;
    InputAction dodge_l_action;
    InputAction interact_action;
    InputAction jump_action;
    InputAction pause_menu;
    private scr_player_controller player_controller;
    public Rigidbody rb;
    private Animator anim;

    [SerializeField] private GameObject pause_menu_canvas;

    public static event Action is_dropping_bomb;

    private bool is_posleft = false;
    private bool is_posright = false;
    private int gamepaused = 0;
    private float posX_player = 0;
    private float posY_player = 0;
    private float posZ_player = 0;
    public bool is_interact = false;
    private bool is_player_grounded = false;
    #endregion

    #region methods
    private void Awake()
    {
        dodge_r_action = InputSystem.actions.FindAction("dodge_right");
        dodge_l_action = InputSystem.actions.FindAction("dodge_left");
        interact_action = InputSystem.actions.FindAction("interact");
        jump_action = InputSystem.actions.FindAction("jump");
        pause_menu = InputSystem.actions.FindAction("pause_menu");
        anim = GetComponent<Animator>();
        player_controller = FindAnyObjectByType<scr_player_controller>();

        posY_player = transform.position.y;
        posZ_player = transform.position.z;

        rb = GetComponent<Rigidbody>();
    }
    #endregion

    #region methods
    public void dodge_left()
    {
        if (dodge_l_action.WasPressedThisFrame())
        {
            if (is_posright == true)
            {
                posX_player = 0f;
                transform.position = new Vector3(posX_player, posY_player, posZ_player);
                is_posright = false;
            }
            else
            {
                posX_player = -2.5f;
                transform.position = new Vector3(posX_player, posY_player, posZ_player);
                is_posleft = true;
            }
            return;
        }
    }

    public void dodge_right()
    {
        if (dodge_r_action.WasPressedThisFrame())
        {
            if (is_posleft == true)
            {
                posX_player = 0;
                transform.position = new Vector3(posX_player, posY_player, posZ_player);
                is_posleft = false;
            }
            else
            {
                posX_player = 2.5f;
                transform.position = new Vector3(posX_player, posY_player, posZ_player);
                is_posright = true;
            }
            return;
        }
    }

    public void interact()
    {
        if (interact_action.WasPressedThisFrame()) 
        {
            is_interact = true;
            is_dropping_bomb?.Invoke();
        }
        if (interact_action.WasReleasedThisFrame())
        {
            is_interact = false;
        }
    }

    public void jump()
    {
        if (jump_action.WasPressedThisFrame() && is_player_grounded == false)
        {
            is_player_grounded = true;
            rb.AddForce(Vector3.up, ForceMode.Impulse);
            anim.SetBool("is_jumping", true);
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

    public void is_grounded()
    {
        anim.SetBool("is_jumping", false);
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("ground"))
        {
            Debug.Log(is_player_grounded);
            is_player_grounded = false;
            is_grounded();
        }
    }

    //private void Update()
    //{
    //    Debug.Log(is_player_grounded);
    //}
    #endregion
}