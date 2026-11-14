using TMPro;
using UnityEngine;

public class scr_cost_value : MonoBehaviour
{
    [SerializeField] public int bomb_cost_value = 5;
    private TMP_Text text_asset;

    private void Awake()
    {
        text_asset = GameObject.Find("text_asset").GetComponent<TMP_Text>();
        Debug.Log(text_asset);
        text_asset.text = "Cost: " + bomb_cost_value.ToString() + "C";
    }
}
