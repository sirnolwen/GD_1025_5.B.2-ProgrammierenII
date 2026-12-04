using UnityEngine;

public class scr_win_loss_condition : MonoBehaviour
{
    [SerializeField] private GameObject gameoverscreen;

    [SerializeField] private GameObject pause_menu;

    private scr_bomb_trigger bomb_trigger;

    private void Awake()
    {
        bomb_trigger = FindAnyObjectByType<scr_bomb_trigger>();
    }

    public void win()
    {
        if(bomb_trigger.dropped_bomb_amount == 3)
        {
            Debug.Log("win");
        }
    }

    public void gameover()
    {
        Time.timeScale = 0f;
        gameoverscreen.SetActive(true);
        pause_menu.SetActive(true);
    }
}
