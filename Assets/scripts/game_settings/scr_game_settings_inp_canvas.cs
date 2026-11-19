using System;
using TMPro;
using UnityEngine;

public class scr_game_settings_inp_canvas : MonoBehaviour
{
    #region SerializeField und Deklaration
    //Input der Canvas Dropdown Inputs
    [SerializeField] private TMP_Dropdown diff_dropdown;
    [SerializeField] private TMP_Dropdown resolution_dropdown;
    [SerializeField] private TMP_Text save_text_asset;

    public int difficult = 0;
    public int resolution = 0;

    //Deklaration zweier Events, die die Einstellungen für den Schwierigkeitsgrad und der
    //Bildschirmauflösung an den scr_game_manager weitergeben sollen.
    public event Action difficulty_mode;
    public event Action resolution_mode;
    #endregion
    #region Methods
    public void send_settings()
    {
        difficult = diff_dropdown.value; //difficulty = 0 ist cat lover 1 ist tough guy
        resolution = resolution_dropdown.value; //resolution = 0 ist 16:9 1 ist 21:9
        difficulty_mode?.Invoke();
        resolution_mode?.Invoke();
        save_text_asset.text = "saved!";
        save_text_asset.color = Color.green;
    }

    public void change_settings_save_button()
    {
        save_text_asset.color = Color.black;
        save_text_asset.text = "save settings";
    }
    #endregion
}
