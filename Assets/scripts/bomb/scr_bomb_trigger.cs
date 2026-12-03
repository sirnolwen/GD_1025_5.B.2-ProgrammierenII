using System;
using TMPro;
using UnityEngine;

public class scr_bomb_trigger : MonoBehaviour
{
    #region Deklaration und SerializeField
    public int bomb_cost_value;

    [SerializeField] private TMP_Text cost_value_text_asset;
    private scr_game_ui game_ui;

    private scr_inputhandler inputhandler;

    public static event Action on_bomb_collect;
    public static event Action on_bomb_collect_failed;

    public int inventory_bomb_amount = 0;


    #endregion
    #region methods
    private void Awake()
    {
        cost_value_text_asset.text = "Cost: " + bomb_cost_value.ToString() + "C$";
        redcolored_bomb_textasset();
        game_ui = FindAnyObjectByType<scr_game_ui>();
        inputhandler = FindAnyObjectByType<scr_inputhandler>();
    }

    private void OnTriggerStay(Collider other)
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

    public void update_text_asset()
    {
        cost_value_text_asset.text = "Cost: " + bomb_cost_value.ToString() + "C$";
    }

    public void redcolored_bomb_textasset()
    {
        cost_value_text_asset.color = Color.red;
    }

    public void greencolored_bomb_textasset()
    {
        cost_value_text_asset.color = Color.green;
    }
}
    #endregion