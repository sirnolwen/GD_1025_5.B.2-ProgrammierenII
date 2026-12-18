using System.Collections;
using TMPro;
using UnityEngine;
using System;

public class scr_game_ui : MonoBehaviour
{
    #region SerializeField und Deklaration
    private scr_bomb_trigger bomb_trigger;
    private scr_coin_trigger coin_trigger;
    private scr_win_loss_condition win_loss_cond;

    [SerializeField] private TMP_Text moneyscore_text_asset;
    [SerializeField] private TMP_Text bomb_amount_text_asset;
    [SerializeField] private TMP_Text notes_text_asset;
    [SerializeField] private GameObject notes_gameobj;

    public static event Action send_if_moneyscore_greater_than_bomb_cost;

    public static event Action send_if_moneyscore_less_than_bomb_cost;
    public int money_score { get; private set; } = 0;
    #endregion

    #region methods

    private void OnEnable()
    {
        coin_trigger = FindAnyObjectByType<scr_coin_trigger>();
        bomb_trigger = FindAnyObjectByType<scr_bomb_trigger>();
        win_loss_cond = FindAnyObjectByType<scr_win_loss_condition>();
        scr_coin_trigger.on_coin_collect += add_money;
        scr_bomb_trigger.on_bomb_collect += substract_money;
        scr_bomb_trigger.on_bomb_collect_failed += update_note_not_enough_money;
        scr_bomb_trigger.on_bomb_drop += substract_bomb_amount;
        scr_bomb_trigger.on_bomb_collect += update_note_bomb_collected;
        scr_bomb_trigger.on_bomb_drop += update_note_damage_hunter;
    }

    private void OnDisable()
    {
        scr_coin_trigger.on_coin_collect -= add_money;
        scr_bomb_trigger.on_bomb_collect -= substract_money;
        scr_bomb_trigger.on_bomb_collect_failed -= update_note_not_enough_money;
        scr_bomb_trigger.on_bomb_drop -= substract_bomb_amount;
        scr_bomb_trigger.on_bomb_collect -= update_note_bomb_collected;
        scr_bomb_trigger.on_bomb_drop -= update_note_damage_hunter;
    }

    private void add_money()
    {
        money_score = money_score + coin_trigger.coin_money_value;
        moneyscore_text_asset.text = money_score.ToString();
        
        if (money_score >= bomb_trigger.bomb_cost_value)
        {
            send_if_moneyscore_greater_than_bomb_cost?.Invoke();
        }
        else
        {
            send_if_moneyscore_less_than_bomb_cost?.Invoke();
        }
    }

    private void substract_money()
    { 
        bomb_trigger.collect_bomb();
        money_score = money_score - bomb_trigger.bomb_cost_value;
        moneyscore_text_asset.text = money_score.ToString();
        bomb_amount_text_asset.text = bomb_trigger.inventory_bomb_amount.ToString();
       
        Debug.Log(bomb_trigger.inventory_bomb_amount);

        if (money_score < bomb_trigger.bomb_cost_value)
        {
            send_if_moneyscore_less_than_bomb_cost?.Invoke();
        }
        else
        {
            send_if_moneyscore_greater_than_bomb_cost?.Invoke();
        }
    }

    private void update_note_not_enough_money()
    {
        notes_gameobj.SetActive(true);
        notes_text_asset.text = "not enough money";
        notes_text_asset.color = Color.red;
        StartCoroutine(notes_fadeout());
    }    

    private void update_note_bomb_collected()
    {
        notes_gameobj.SetActive(true);
        notes_text_asset.text = "bomb collected";
        notes_text_asset.color = Color.green;
        StartCoroutine(notes_fadeout());
    }

    private void update_note_damage_hunter()
    {
        notes_gameobj.SetActive(true);
        notes_text_asset.text = "bomb was dropped";
        notes_text_asset.color = Color.green;
        StartCoroutine(notes_fadeout());
    }

    private void substract_bomb_amount()
    {
        bomb_amount_text_asset.text = bomb_trigger.inventory_bomb_amount.ToString();

        if(bomb_trigger.dropped_bomb_amount == 3)
        {
            win_loss_cond.win();
        }
    }
    IEnumerator notes_fadeout()
    {
        yield return new WaitForSeconds(4f);
        notes_gameobj.SetActive(false);
        notes_text_asset.color = Color.white;
    }
    #endregion
}