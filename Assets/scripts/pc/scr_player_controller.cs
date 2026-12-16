using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class scr_player_controller : MonoBehaviour
{
    #region Skript Inputs, SerializeField, Events, Deklaration
    private scr_inputhandler inputhandler;
    private Animator anim;

    public float run_speed { get; private set; } = 1.0f;
    public float jump_height { get; private set; } = 1.0f;
    #endregion

    #region methods
    private void Awake()
    {
        inputhandler = GetComponent<scr_inputhandler>();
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
    #endregion
}