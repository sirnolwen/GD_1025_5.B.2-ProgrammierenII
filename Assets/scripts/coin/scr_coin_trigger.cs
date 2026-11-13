using UnityEngine;

public class coin_trigger : MonoBehaviour
{
    public int money_score = 0;


    private void OnTriggerEnter(Collider other)
    {
        money_score++;
        Destroy(gameObject);
        Debug.Log(money_score);
    }
}
