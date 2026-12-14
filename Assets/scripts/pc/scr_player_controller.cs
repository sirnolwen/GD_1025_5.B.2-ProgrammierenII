using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class scr_player_controller : MonoBehaviour
{
    #region Skript Inputs, SerializeField, Events, Deklaration
    private scr_inputhandler inputhandler;
    private scr_win_loss_condition win_loss_cond;
    private Animator anim;

    public float run_speed = 1.0f;
    public float jump_height = 1.0f;
    public bool is_player_grounded = false;
    #endregion

    #region methods
    private void Awake()
    {
        inputhandler = GetComponent<scr_inputhandler>();
        win_loss_cond = FindAnyObjectByType<scr_win_loss_condition>();
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        inputhandler.dodge_left();
        inputhandler.dodge_right();
        inputhandler.interact();
        inputhandler.jump();
        inputhandler.open_pause_menu();
        inputhandler.close_pause_menu();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("obstacle"))
        {
            win_loss_cond.gameover();
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("ground"))
        {
            inputhandler.is_grounded();
            is_player_grounded = true;
            anim.SetBool("is_jumping", false);
        }
    }
    #endregion
}