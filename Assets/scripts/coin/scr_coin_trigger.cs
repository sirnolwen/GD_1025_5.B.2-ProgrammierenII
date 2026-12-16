using System;
using UnityEngine;

public class scr_coin_trigger : MonoBehaviour
{
    #region Skript Inputs, Deklaration
    private AudioSource audio_source;

    public static event Action on_coin_collect;

    public int coin_money_value { get; private set; } = 1;
    #endregion

    #region methods
    private void Awake()
    {
        audio_source = GetComponent<AudioSource>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
            audio_source.enabled = true;
            audio_source.Play();
            
            on_coin_collect?.Invoke();
        }
    }
    #endregion
}