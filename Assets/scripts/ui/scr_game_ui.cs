using UnityEngine;

public class scr_game_ui : MonoBehaviour
{
    private scr_bomb_trigger bomb_cost_value;

    private scr_coin_trigger coin_value;

    private void Awake()
    {
        coin_value = FindFirstObjectByType<scr_coin_trigger>();
        coin_value.on_coin_collect += test;
    }

    void test(int money_score)
    {
       Debug.Log(money_score);
    }

}
