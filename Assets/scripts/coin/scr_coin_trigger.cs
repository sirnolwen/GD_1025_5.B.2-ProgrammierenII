using System;
using UnityEngine;

public class scr_coin_trigger : MonoBehaviour
{
    #region Events, Deklaration

    public static event Action on_coin_collect;

    public int coin_money_value { get; private set; } = 1;
    #endregion

    #region methods
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
            on_coin_collect?.Invoke();
        }
    }
    #endregion
}