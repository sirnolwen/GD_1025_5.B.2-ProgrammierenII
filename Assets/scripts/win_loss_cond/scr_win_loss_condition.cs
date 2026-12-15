using UnityEngine;

public class scr_win_loss_condition : MonoBehaviour
{
    [SerializeField] private GameObject game_over_screen;

    [SerializeField] private GameObject pause_menu;

    [SerializeField] private GameObject win_screen;

    private void Awake()
    {
        win_screen.SetActive(false);
    }

    public void win()
    {
        Time.timeScale = 0f;
        win_screen.SetActive(true);
    }

    public void gameover()
    {
        Time.timeScale = 0f;
        game_over_screen.SetActive(true);
        pause_menu.SetActive(true);
    }
}
