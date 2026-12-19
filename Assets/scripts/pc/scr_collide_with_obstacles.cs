using UnityEngine;

public class scr_collide_with_obstacles : MonoBehaviour
{
    #region Skript Input
    private scr_win_loss_condition win_loss_cond;
    #endregion

    #region methods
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
    #endregion
}
