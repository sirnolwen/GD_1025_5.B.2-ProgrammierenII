using UnityEngine;

public class scr_win_loss_condition : MonoBehaviour
{
    [SerializeField] private GameObject gameoverscreen;

    [SerializeField] private GameObject pause_menu;

    [SerializeField] private GameObject win_screen;
    private scr_bomb_trigger bomb_trigger;

    private void Awake()
    {
        bomb_trigger = FindAnyObjectByType<scr_bomb_trigger>();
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
        gameoverscreen.SetActive(true);
        pause_menu.SetActive(true);
    }
}
