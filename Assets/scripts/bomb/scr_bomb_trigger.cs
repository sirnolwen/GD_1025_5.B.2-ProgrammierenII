using System;
using TMPro;
using UnityEngine;

public class scr_bomb_trigger : MonoBehaviour
{
    #region Deklaration und SerializeField
    [SerializeField] public int bomb_cost_value = 5;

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
            Debug.Log("Bombe aufgesammelt");
            return;
        }

        if (game_ui.money_score < bomb_cost_value && inputhandler.is_interact == true)
        {
            inputhandler.is_interact = false;
            on_bomb_collect_failed?.Invoke();
            Debug.Log("failed");
        }
    }
}
    #endregion