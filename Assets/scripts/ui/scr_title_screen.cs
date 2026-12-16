using UnityEngine;

public class scr_title_screen : MonoBehaviour
{
    #region SerializeField
    [SerializeField] private GameObject titlescreen;

    [SerializeField] private GameObject controlscreen;
    #endregion
    #region Methods
    public void show_control()
    {
        titlescreen.SetActive(false);
        controlscreen.SetActive(true);
    }

    public void open_settings()
    {
        titlescreen.SetActive(false);
    }

    public void close_panel()
    {
        controlscreen.SetActive(false);
        titlescreen.SetActive(true);
    }
    #endregion
}
