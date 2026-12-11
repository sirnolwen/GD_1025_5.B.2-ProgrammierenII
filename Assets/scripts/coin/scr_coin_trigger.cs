using System;
using UnityEngine;

public class scr_coin_trigger : MonoBehaviour
{
    #region Deklaration
    public int coin_money_value = 1;

    public static event Action on_coin_collect;
    #endregion

    #region method
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
            on_coin_collect?.Invoke();


        }
    }

    ontrigg
}
    #endregion