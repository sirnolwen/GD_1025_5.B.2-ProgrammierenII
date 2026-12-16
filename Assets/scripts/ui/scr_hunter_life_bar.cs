using UnityEngine;
using UnityEngine.UI;

public class scr_hunter_life_bar : MonoBehaviour
{
    private Slider hunter_life_bar;

    private float hunter_life = 1;

    private void Awake()
    {
        hunter_life_bar = GetComponent<Slider>();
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
        hunter_life = hunter_life - 0.33f;
        //hunter_life_bar.value = hunter_life;
        Debug.Log(hunter_life);
        Debug.Log("hhh");
    }
}