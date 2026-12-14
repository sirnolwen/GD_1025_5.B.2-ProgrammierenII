using System;
using TMPro;
using UnityEngine;

public class scr_game_settings_inp_canvas : MonoBehaviour
{
    #region SerializeField, Events, Deklaration
    [SerializeField] private TMP_Dropdown diff_dropdown;
    [SerializeField] private TMP_Dropdown resolution_dropdown;
    [SerializeField] private TMP_Text save_text_asset;

    public event Action difficulty_mode;
    public event Action resolution_mode;

    public int difficult = 0;
    public int resolution = 0;
    #endregion

    #region Methods
    public void send_settings()
    {
        difficult = diff_dropdown.value; 
        resolution = resolution_dropdown.value; 
        difficulty_mode?.Invoke();
        resolution_mode?.Invoke();
        save_text_asset.text = "saved!";
        save_text_asset.color = Color.green;
    }

    public void reset_settings_save_button()
    {
        save_text_asset.color = Color.black;
        save_text_asset.text = "save settings";
    }
    #endregion
}
