using System;
using System.ComponentModel.Design.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class scr_scene_manager : MonoBehaviour
{
    [SerializeField] private GameObject titlescreen;

    [SerializeField] private GameObject game_ui;

    [SerializeField] private GameObject pause_menu;

    [SerializeField] private GameObject gameover_screen;

    [SerializeField] private GameObject hunter_live_bar;

    [SerializeField] private GameObject win_screen;
    private void Awake()
    {
        titlescreen.SetActive(true);
        game_ui.SetActive(true);
        pause_menu.SetActive(false);
        hunter_live_bar.SetActive(false);
        win_screen.SetActive(false);
        Time.timeScale = 0;
    }
    public void start_game()
    {
        titlescreen.SetActive(false);
        hunter_live_bar.SetActive(true);
        Time.timeScale = 1;
    }

    public void exit_game()
    {
        Application.Quit();
    }

    public void backto_title_screen()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 0;
    }

    public void restart()
    {
        SceneManager.LoadScene(0);
        start_game();
    }
}