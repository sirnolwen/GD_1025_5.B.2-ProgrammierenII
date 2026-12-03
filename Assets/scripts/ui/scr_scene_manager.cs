using System;
using System.ComponentModel.Design.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class scr_scene_manager : MonoBehaviour
{
    [SerializeField] private GameObject titlescreen;

    [SerializeField] private GameObject game_ui;

    [SerializeField] private GameObject coin_amount;

    private void Awake()
    {
        Time.timeScale = 0;
        game_ui.SetActive(false);
    }
    public void start_game()
    {
        titlescreen.SetActive(false);
        game_ui.SetActive(true);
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
        Debug.Log("game restart");
    }
}