using UnityEngine;
using UnityEngine.SceneManagement;

public class scr_scene_manager : MonoBehaviour
{
    public void start_game()
    {
        //Wenn das Game startet, dann wird die Scene 1 (mainScene) geladen
        // Die Zeit wird auf 1 gesetzt
        SceneManager.LoadScene(1);
        Time.timeScale = 1;
    }

    public void exit_game()
    {
        //Das Programm schließt sich
        Application.Quit();
    }

    public void backto_title_screen()
    {
        //Es wird auf Scene 0 (title-scene) gewechselt
        SceneManager.LoadScene(0);
    }
    
}
