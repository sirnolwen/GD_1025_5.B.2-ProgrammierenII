using NUnit.Framework.Internal;
using UnityEngine;

public class scr_game_manager : MonoBehaviour
{
    private scr_game_settings_inp_canvas scr_game_settings;

    private void OnEnable()
    {
        scr_game_settings = FindAnyObjectByType<scr_game_settings_inp_canvas>();
        scr_game_settings.difficulty_mode += difficulty;
        scr_game_settings.resolution_mode += resolution;
    }
    private void OnDisable()
    {
        scr_game_settings.difficulty_mode -= difficulty;
        scr_game_settings.resolution_mode -= resolution;
    }

    private void difficulty()
    {
        if (scr_game_settings.difficult == 0)
        {
            Debug.Log("Cat Lover wurde ausgewählt");
        }
        else if (scr_game_settings.difficult == 1)
        {
            Debug.Log("Tough Guy wurde ausgewählt");
        }
    }

    private void resolution()
    {
        if (scr_game_settings.resolution == 0)
        {
            Debug.Log("16:9 wurde ausgewählt");
        }
        else if (scr_game_settings.resolution == 1)
        {
            Debug.Log("21:9 wurde ausgewählt");
        }
    }

}
