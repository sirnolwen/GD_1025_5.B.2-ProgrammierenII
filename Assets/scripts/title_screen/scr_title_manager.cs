using UnityEngine;
using UnityEngine.SceneManagement;

public class scr_title_manager : MonoBehaviour
{
    

    public void start_game()
    {
        SceneManager.LoadScene(1);
        Debug.Log("Loaded Scene 1");

    }

    public void exit_game()
    {
        Application.Quit();
        Debug.Log("Game quited");
    }
}
