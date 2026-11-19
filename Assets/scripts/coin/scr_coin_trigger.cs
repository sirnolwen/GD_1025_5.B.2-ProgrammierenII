using System;
using UnityEngine;

public class scr_coin_trigger : MonoBehaviour
{
    #region Deklaration
    //Deklaration der Integer Variable, die den Coin Geldwert speichern soll.
    [SerializeField] public int coin_money_value = 1;

    //Deklaration Event, soll integer coin_money_value an scr_game_ui übergeben
    public static event Action on_coin_collect;
    #endregion

    #region method
    //Wenn der Spieler in den Collider des Coins läuft, wird der Coin
    //zerstört und der coin_money_value wird weitergegeben
    private void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
        on_coin_collect?.Invoke();
    }
}
    #endregion