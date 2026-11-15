using UnityEngine;

public class scr_title_screen : MonoBehaviour
{
    [SerializeField] private GameObject titlescreen;

    [SerializeField] private GameObject settingsscreen;

    [SerializeField] private GameObject controlscreen;

    public void show_control()
    {
        titlescreen.SetActive(false);
        controlscreen.SetActive(true);

    }

    public void open_settings()
    {
        titlescreen.SetActive(false);
        settingsscreen.SetActive(true);

    }

    public void close_panel()
    {
        controlscreen.SetActive(false);
        settingsscreen.SetActive(false);
        titlescreen.SetActive(true);
    }
}
