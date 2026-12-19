using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class scr_player_controller : MonoBehaviour
{
    #region Skript Inputs, SerializeField, Events, Deklaration
    private scr_inputhandler inputhandler;
    #endregion

    #region methods
    private void Awake()
    {
        inputhandler = GetComponent<scr_inputhandler>();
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