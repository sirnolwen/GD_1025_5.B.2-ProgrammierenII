using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class scr_bomb_trigger : MonoBehaviour
{
    #region Skript Inputs, SerializeField, Events, Deklaration
    private scr_game_ui game_ui;
    private scr_obstacle_collectible_spawner spawner;

    [SerializeField] private TMP_Text bomb_cost_value_textasset;
    [SerializeField] private GameObject bomb_to_drop;
    
    public static event Action on_bomb_drop;
    public static event Action on_bomb_collect;
    public static event Action on_bomb_collect_failed;

    public int inventory_bomb_amount { get; private set; } = 0;
    public int dropped_bomb_amount { get; private set; } = 0;
    public int bomb_cost_value = 60;
    #endregion 

    #region methods
    private void Awake()
    {
        bomb_cost_value_textasset.text = "Cost: " + bomb_cost_value.ToString() + "C$";
        color_bomb_cost_textasset_red();
        game_ui = FindAnyObjectByType<scr_game_ui>();
        spawner = FindAnyObjectByType<scr_obstacle_collectible_spawner>();
    }

    private void OnEnable()
    {
        scr_inputhandler.is_dropping_bomb += drop_bomb;
        scr_game_ui.send_if_moneyscore_less_than_bomb_cost += color_bomb_cost_textasset_red;
        scr_game_ui.send_if_moneyscore_greater_than_bomb_cost += color_bomb_cost_textasset_green;
        on_bomb_collect += collect_bomb;
    }

    private void OnDisable()
    {
        scr_inputhandler.is_dropping_bomb -= drop_bomb;
        scr_game_ui.send_if_moneyscore_less_than_bomb_cost -= color_bomb_cost_textasset_red;
        scr_game_ui.send_if_moneyscore_greater_than_bomb_cost -= color_bomb_cost_textasset_green;
        on_bomb_collect -= collect_bomb;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {

            if (game_ui.money_score >= bomb_cost_value)
            {
                Destroy(gameObject);
                on_bomb_collect?.Invoke();
                return;
            }

            if (game_ui.money_score < bomb_cost_value)
            {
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
            on_bomb_drop?.Invoke();
        }
    }
    public void collect_bomb()
    {
        inventory_bomb_amount++;
        Debug.Log("bomb_collect");
    }
}
    #endregion