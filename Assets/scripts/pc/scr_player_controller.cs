using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class player_controller : MonoBehaviour
{
    scr_inputhandler inputhandler;

    [SerializeField] public float run_speed = 1.0f;

    [SerializeField] public float jump_height = 1.0f;

    private scr_win_loss_condition win_loss_cond;

    public bool is_player_grounded = false;

    Animator anim;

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
        if (other.gameObject.CompareTag("blockade"))
        {
            win_loss_cond.gameover();
        }
    }

    private void OnTriggerStay(Collider other)
    {
        Debug.Log("23");
        if (other.gameObject.CompareTag("ground"))
        {
            Debug.Log("h");
            inputhandler.is_grounded();
            is_player_grounded = true;
            anim.SetBool("is_jumping", false);
        }
    }
}
