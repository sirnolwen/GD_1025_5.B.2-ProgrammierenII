using System;
using TMPro;
using UnityEngine;

public class scr_bomb_trigger : MonoBehaviour
{
    #region Deklaration und SerializeField
    //Die Kosten der Bomben soll einfach anpassbar sein.
    [SerializeField] public int bomb_cost_value = 5;
    //Das Text Asset der Bombe wird über ein SerializeField reingeladen. Damit der
    //cost value übergeben und über der Bombe angezeigt werden kann. 
    [SerializeField] private TMP_Text cost_value_text_asset;

    //Deklaration eines Events, dass die übergabe des cost_values der Bombe ermöglicht. 
    //
    public event Action<int> on_bomb_collect;
    #endregion
    #region methods
    private void Awake()
    {
        cost_value_text_asset = GameObject.Find("cost_value_text_asset").GetComponent<TMP_Text>();
        cost_value_text_asset.text = "Cost: " + bomb_cost_value.ToString() + "C";
    }
    //Wenn der Spieler in den Collider der Bombe läuft, wird sie zerstört und der cost_value
    //wird über ein Event weitergegeben.
    public void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
        on_bomb_collect?.Invoke(bomb_cost_value);
    }
}
    #endregion