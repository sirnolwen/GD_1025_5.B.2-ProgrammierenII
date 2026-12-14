using NUnit.Framework.Internal;
using UnityEngine;

public class scr_game_manager : MonoBehaviour
{
    private scr_game_settings_inp_canvas game_settings_inp_canvas;
    private scr_bomb_trigger bomb_trigger;
    private scr_ground_movement ground_movement;

    #region methods
    private void Awake()
    {
        bomb_trigger = FindAnyObjectByType<scr_bomb_trigger>();
        ground_movement = FindAnyObjectByType<scr_ground_movement>();
        game_settings_inp_canvas = FindAnyObjectByType<scr_game_settings_inp_canvas>();
    }
    private void OnEnable()
    {
        game_settings_inp_canvas.difficulty_mode += difficulty;
        game_settings_inp_canvas.resolution_mode += resolution;
    }
    private void OnDisable()
    {
        game_settings_inp_canvas.difficulty_mode -= difficulty;
        game_settings_inp_canvas.resolution_mode -= resolution;
    }

    private void difficulty()
    {
        if (game_settings_inp_canvas.difficult == 0)
        {
            bomb_trigger.bomb_cost_value = 60;
            ground_movement.ground_speed = -14;
            bomb_trigger.update_bomb_cost_text_asset();
            Debug.Log("Cat Lover wurde ausgewählt");
        }
        else if (game_settings_inp_canvas.difficult == 1)
        {
            bomb_trigger.bomb_cost_value = 120;
            ground_movement.ground_speed = -20;
            bomb_trigger.update_bomb_cost_text_asset();
            Debug.Log("Tough Guy wurde ausgewählt");
        }
    }

    private void resolution()
    {
        if (game_settings_inp_canvas.resolution == 0)
        {
            Debug.Log("16:9 wurde ausgewählt");
        }
        else if (game_settings_inp_canvas.resolution == 1)
        {
            Debug.Log("21:9 wurde ausgewählt");
        }
    }
    #endregion
}
