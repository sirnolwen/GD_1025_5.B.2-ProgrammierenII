using System;
using UnityEngine;

public class scr_coin_trigger : MonoBehaviour
{
    #region Deklaration
    private AudioSource audio_source;

    public static event Action on_coin_collect;

    public int coin_money_value = 1;
    #endregion

    private void Awake()
    {
        audio_source = GetComponent<AudioSource>();
    }
    #region method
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
}
    #endregion