using UnityEngine;

public class scr_title_screen : MonoBehaviour
{
    #region SerializeField
    [SerializeField] private GameObject titlescreen;

    [SerializeField] private GameObject settingsscreen;

    [SerializeField] private GameObject controlscreen;
    #endregion
    #region Methods
    public void show_control()
    {
        //Klickt der Spieler auf die Schaltfläche Controls
        //wird der Titlescreen ausgeblendet und der controlscreen eingblendet
        titlescreen.SetActive(false);
        controlscreen.SetActive(true);
    }

    public void open_settings()
    {
        //Klickt der Spieler auf die Schaltfläche Settings
        //wird der Titlescreen ausgeblendet und der settingsscreen eingblendet
        titlescreen.SetActive(false);
        settingsscreen.SetActive(true);
    }

    public void close_panel()
    {
        //Klickt der Spieler auf die Schaltfläche zurück
        //wird der Titlescreen eingblendet und der settingsscreen und der controlscreen ausgeblendet
        //Das ist der zurück Button
        controlscreen.SetActive(false);
        settingsscreen.SetActive(false);
        titlescreen.SetActive(true);
    }
    #endregion
}
