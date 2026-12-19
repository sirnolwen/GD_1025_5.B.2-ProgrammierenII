using UnityEngine;
using UnityEngine.UI;

public class scr_hunter_life_bar : MonoBehaviour
{
    #region Skript Input, Deklaration
    private Slider hunter_life_bar;
    private scr_inputhandler inputhandler;

    private float hunter_life = 1;
    #endregion

    #region methods
    private void Awake()
    {
        hunter_life_bar = GetComponent<Slider>();
        inputhandler = FindAnyObjectByType<scr_inputhandler>();
        hunter_life_bar.value = 1;
    }

    private void OnEnable()
    {
        scr_bomb_trigger.on_bomb_drop += hunter_take_damage;
    }

    private void OnDisable()
    {
        scr_bomb_trigger.on_bomb_drop -= hunter_take_damage;
    }

    private void hunter_take_damage()
    {
        if(inputhandler.drop_bomb == true)
        {
            inputhandler.drop_bomb = false;
            hunter_life = hunter_life - 0.33f;
            hunter_life_bar.value = hunter_life;
        }    
    }
    #endregion
}