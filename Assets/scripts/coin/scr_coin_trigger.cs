using System;
using UnityEngine;

public class scr_coin_trigger : MonoBehaviour
{
    public int money_score { get; private set; } = 0;

    //Statt Delegate kürze ich mit Action ab
    public event Action<int> on_coin_collect;

    private void OnTriggerEnter(Collider other)
    {
        money_score++;
        Destroy(gameObject);
        on_coin_collect?.Invoke(money_score);
        
    }
}
