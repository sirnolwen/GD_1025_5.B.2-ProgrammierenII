using TMPro;
using UnityEngine;

public class scr_game_ui : MonoBehaviour
{

    [SerializeField] private TMP_Text cost_text_asset;
    private scr_bomb_trigger bomb_cost_value;
    private scr_coin_trigger coin_value;

    

    private void OnEnable()
    {
        coin_value = FindFirstObjectByType<scr_coin_trigger>();
        bomb_cost_value = FindFirstObjectByType<scr_bomb_trigger>();
        coin_value.on_coin_collect += add_money;
        bomb_cost_value.on_bomb_collect += substract_money;
    }

    private void OnDisable()
    {
        coin_value.on_coin_collect -= add_money;
        bomb_cost_value.on_bomb_collect -= substract_money;
    }

    private void add_money(int money_score)
    {
        money_score = money_score + money_score;
        Debug.Log(money_score);
    }

    private void substract_money(int money_score)
    {
        money_score = money_score - bomb_cost_value.bomb_cost_value;
        Debug.Log(money_score);
    }
}
