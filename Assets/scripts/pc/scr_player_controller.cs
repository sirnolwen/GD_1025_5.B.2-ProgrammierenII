using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class player_controller : MonoBehaviour
{
    [SerializeField] private scr_inputhandler player_inp;

    [SerializeField] private float run_speed = 1.0f;

    [SerializeField] private float jump_height = 1.0f;


    private void Awake()
    {
        player_inp = GetComponent<scr_inputhandler>();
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
}
