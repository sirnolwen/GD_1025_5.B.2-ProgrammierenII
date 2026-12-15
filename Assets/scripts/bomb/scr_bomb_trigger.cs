using System;
using TMPro;
using UnityEngine;

public class scr_bomb_trigger : MonoBehaviour
{
    #region Skript Inputs, SerializeField, Events, Deklaration
    private scr_game_ui game_ui;
    private scr_inputhandler inputhandler;

    [SerializeField] private TMP_Text bomb_cost_value_textasset;
    [SerializeField] private GameObject bomb_to_drop;
    
    public static event Action on_bomb_drop;
    public static event Action on_bomb_collect;
    public static event Action on_bomb_collect_failed;

    public int inventory_bomb_amount = 0;
    public int dropped_bomb_amount = 0;
    public int bomb_cost_value = 60;
    #endregion

    #region methods
    private void Awake()
    {
        bomb_cost_value_textasset.text = "Cost: " + bomb_cost_value.ToString() + "C$";
        color_bomb_cost_textasset_red();
        game_ui = FindAnyObjectByType<scr_game_ui>();
        inputhandler = FindAnyObjectByType<scr_inputhandler>();

        if (game_ui.money_score >= bomb_cost_value)
        {
            color_bomb_cost_textasset_green();
        }
        else
        {
            color_bomb_cost_textasset_red();
        }
    }

    private void OnEnable()
    {
        scr_inputhandler.is_dropping_bomb += drop_bomb;
        on_bomb_collect += collect_bomb;
    }

    private void OnDisable()
    {
        scr_inputhandler.is_dropping_bomb -= drop_bomb;
        on_bomb_collect -= collect_bomb;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {

            if (game_ui.money_score >= bomb_cost_value && inputhandler.is_interact == true)
            {
                inputhandler.is_interact = false;
                Destroy(gameObject);
                on_bomb_collect?.Invoke();
                return;
            }

            if (game_ui.money_score < bomb_cost_value && inputhandler.is_interact == true)
            {
                inputhandler.is_interact = false;
                on_bomb_collect_failed?.Invoke();
            }
        }
    }

    public void update_bomb_cost_text_asset()
    {
        bomb_cost_value_textasset.text = "Cost: " + bomb_cost_value.ToString() + "C$";
    }

    public void color_bomb_cost_textasset_red()
    {
        bomb_cost_value_textasset.color = Color.red;
    }

    public void color_bomb_cost_textasset_green()
    {
        bomb_cost_value_textasset.color = Color.green;
    }

    public void drop_bomb()
    {
        if (inventory_bomb_amount >= 1)
        {
            inventory_bomb_amount--;
            dropped_bomb_amount++;
            //Instantiate(bomb_to_drop);
            //bomb_to_drop.transform.position = new Vector3(-0.04731f, 0.901f, 0.5783f);
            on_bomb_drop?.Invoke();
            //playsound
        }
    }
    public void collect_bomb()
    {
        inventory_bomb_amount++;
    }
}
    #endregion