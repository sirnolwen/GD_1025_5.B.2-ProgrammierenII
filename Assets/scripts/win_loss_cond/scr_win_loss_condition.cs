using UnityEngine;

public class scr_win_loss_condition : MonoBehaviour
{
    [SerializeField] private GameObject gameoverscreen;

    [SerializeField] private GameObject pause_menu;

    public void win()
    {

    }

    public void gameover()
    {
        Time.timeScale = 0f;
        gameoverscreen.SetActive(true);
        pause_menu.SetActive(true);
    }
}
