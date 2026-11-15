using System;
using TMPro;
using UnityEngine;

public class scr_game_settings_inp_canvas : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown diff_dropdown;
    [SerializeField] private TMP_Dropdown resolution_dropdown;

    [SerializeField] private TMP_Text save_text_asset;
    public event Action<int> difficulty_mode;

    public event Action<int> resolution_mode;


    public void send_settings_event()
    {
        int difficult = diff_dropdown.value;
        int canvas_res = resolution_dropdown.value;
        //difficulty_mode.Invoke(difficult);
        //resolution_mode.Invoke(canvas_res);
        save_text_asset.text = "saved!";
        save_text_asset.color = Color.green;
    }

    public void change_settings_save_button()
    {
        save_text_asset.color = Color.black;
        save_text_asset.text = "save settings";
    }
}
