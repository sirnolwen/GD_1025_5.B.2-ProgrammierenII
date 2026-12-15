using UnityEngine;

public class scr_collide_with_obstacles : MonoBehaviour
{
    private scr_win_loss_condition win_loss_cond;

    private void Awake()
    {
        win_loss_cond = FindAnyObjectByType<scr_win_loss_condition>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("obstacle"))
        {
            win_loss_cond.gameover();
        }
    }
}
