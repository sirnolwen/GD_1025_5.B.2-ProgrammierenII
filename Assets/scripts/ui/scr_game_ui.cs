using TMPro;
using UnityEngine;

public class scr_game_ui : MonoBehaviour
{
    #region SerializeField und Deklaration
    //Input des cost_value_text_asset des game_ui
    [SerializeField] private TMP_Text moneyscore_text_asset;

    //Verweis auf die Scripte der Bombe und des Coins
    private scr_bomb_trigger scr_bomb_trigger;
    private scr_coin_trigger scr_coin_trigger;

    //Eine lokale Variable, die den money score angeben soll. 
    private int money_score = 0;
    #endregion
    #region methods
    private void OnEnable()
    {
        //Methode abonniert das Event der Bombe und des Coins und führt das Event
        //add_money bei Coin oder substract_money bei der Bombe
        scr_coin_trigger = FindAnyObjectByType<scr_coin_trigger>();
        scr_bomb_trigger = FindAnyObjectByType<scr_bomb_trigger>();
        scr_coin_trigger.on_coin_collect += add_money;
        scr_bomb_trigger.on_bomb_collect += substract_money;
    }

    private void OnDisable()
    {

        //Die Events werden deabonniert
        scr_coin_trigger.on_coin_collect -= add_money;
        scr_bomb_trigger.on_bomb_collect -= substract_money;
    }

    private void add_money()
    {
        //Die Methode berechnet den aktuellen money score + den coin_money_value. 
        //Der coin_money_value ist eine Variable aus dem Coin Trigger script und gibt den Wert
        //des Coins an. 
        money_score = money_score + scr_coin_trigger.coin_money_value;
        moneyscore_text_asset.text = money_score + "C$";
    }

    private void substract_money()
    {
        //Die Methode berechnet den aktuellen money score - den bomb_cost_value. 
        //Der bomb_cost_value ist eine Variable aus dem Coin Trigger script und gibt den Wert
        //des Coins an. 
        money_score = money_score - scr_bomb_trigger.bomb_cost_value;
        moneyscore_text_asset.text = money_score + "C$";
    }
    #endregion
}