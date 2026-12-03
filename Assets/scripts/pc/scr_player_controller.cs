using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class player_controller : MonoBehaviour
{
    [SerializeField] private scr_inputhandler player_inp;

    [SerializeField] public float run_speed = 1.0f;

    [SerializeField] public float jump_height = 1.0f;

    private scr_win_loss_condition win_loss_cond;

    private void Awake()
    {
        player_inp = GetComponent<scr_inputhandler>();
        win_loss_cond = FindAnyObjectByType<scr_win_loss_condition>();
    }

    private void Update()
    {
        player_inp.dodge_left();
        player_inp.dodge_right();
        player_inp.interact();
        player_inp.jump();
        player_inp.open_pause_menu();
        player_inp.close_pause_menu();
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("tst");
        if (other.gameObject.CompareTag("blockade"))
        {
            win_loss_cond.gameover();
            Debug.Log("kollision");
        }
    }
}
