using UnityEngine;
using UnityEngine.SceneManagement;

public class scr_scene_manager : MonoBehaviour
{
    public void start_game()
    {
        SceneManager.LoadScene(1);
        Time.timeScale = 1;
        Debug.Log("Loaded Scene 1");

    }

    public void exit_game()
    {
        Application.Quit();
        Debug.Log("Game quited");
    }

    public void backto_title_screen()
    {
        SceneManager.LoadScene(0);
        Debug.Log("Back To Title Screen");
    }
    
}
