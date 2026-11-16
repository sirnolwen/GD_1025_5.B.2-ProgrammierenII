using System;
using UnityEngine;

public class scr_coin_trigger : MonoBehaviour
{
    #region Deklaration
    public int money_score { get; private set; } = 0;

    //Deklaration des Events, dass die übergabe des coin_values übergeben soll.
    public event Action<int> on_coin_collect;
    #endregion
    #region method
    //Wenn der Spieler in den Collider des Coins läuft, wird der Coin
    //zerstört und der moneyscore wird weitergegeben
    private void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
        on_coin_collect?.Invoke(money_score);
    }
}
    #endregion