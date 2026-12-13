using System.Collections;
using TMPro;
using UnityEngine;

public class scr_game_ui : MonoBehaviour
{
    #region SerializeField und Deklaration
    //Input des cost_value_text_asset des game_ui
    [SerializeField] private TMP_Text moneyscore_text_asset;
    [SerializeField] private TMP_Text bomb_amount_text_asset;
    [SerializeField] private TMP_Text notes_text_asset;
    [SerializeField] private GameObject notes_gameobj;

    //Verweis auf die Scripte der Bombe und des Coins
    private scr_bomb_trigger bomb_trigger;
    private scr_coin_trigger coin_trigger;

    private scr_win_loss_condition win_loss_cond;

    //Eine lokale Variable, die den money score angeben soll. 
    public int money_score = 0;

    #endregion

    #region methods

    private void OnEnable()
    {
        coin_trigger = FindAnyObjectByType<scr_coin_trigger>();
        bomb_trigger = FindAnyObjectByType<scr_bomb_trigger>();
        win_loss_cond = FindAnyObjectByType<scr_win_loss_condition>();
        scr_coin_trigger.on_coin_collect += add_money;
        scr_bomb_trigger.on_bomb_collect += substract_money;
        scr_bomb_trigger.on_bomb_collect_failed += notes;
        scr_bomb_trigger.on_bomb_drop += substract_bomb_amount;
    }

    private void OnDisable()
    {
        scr_coin_trigger.on_coin_collect -= add_money;
        scr_bomb_trigger.on_bomb_collect -= substract_money;
        scr_bomb_trigger.on_bomb_collect_failed -= notes;
        scr_bomb_trigger.on_bomb_drop -= substract_bomb_amount;
    }

    private void add_money()
    {
        money_score = money_score + coin_trigger.coin_money_value;
        moneyscore_text_asset.text = money_score.ToString();
        
        if (money_score >= bomb_trigger.bomb_cost_value)
        {
            bomb_trigger.greencolored_bomb_textasset();
        }
        else
        {
            bomb_trigger.redcolored_bomb_textasset();
        }
    }

    private void substract_money()
    { 
        money_score = money_score - bomb_trigger.bomb_cost_value;
        moneyscore_text_asset.text = money_score.ToString();
        bomb_amount_text_asset.text = bomb_trigger.inventory_bomb_amount.ToString();
        if (money_score < bomb_trigger.bomb_cost_value)
        {
            bomb_trigger.redcolored_bomb_textasset();
        }
        else
        {
            bomb_trigger.greencolored_bomb_textasset();
        }
    }

    private void notes()
    {
            notes_gameobj.SetActive(true);
            notes_text_asset.text = "not enough money";
            notes_text_asset.color = Color.red;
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