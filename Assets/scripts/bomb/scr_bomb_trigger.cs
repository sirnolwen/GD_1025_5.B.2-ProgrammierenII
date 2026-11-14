using System;
using TMPro;
using UnityEngine;

public class scr_bomb_trigger : MonoBehaviour
{
    //Statt Delegate kürze ich mit Action ab
    public event Action<int> on_bomb_collect;

    public scr_cost_value cost_value;

    private void Awake()
    {
        cost_value.GetComponent<scr_cost_value>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
        on_bomb_collect?.Invoke(cost_value.bomb_cost_value);
        Debug.Log(cost_value.bomb_cost_value);
    }
}
