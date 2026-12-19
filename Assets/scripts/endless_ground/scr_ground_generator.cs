using System;
using Unity.VisualScripting;
using UnityEngine;

public class scr_ground_generator : MonoBehaviour
{
    #region SerializeField, Deklaration
    [SerializeField] private GameObject ground_asset;
    [SerializeField] private GameObject ground_pos;

    private float posY_ground = 0;
    private float posZ_ground = 0;
    #endregion
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            posY_ground = ground_pos.transform.position.y;
            posZ_ground = ground_pos.transform.position.z;
            Instantiate(ground_asset, new Vector3(0, posY_ground, posZ_ground), Quaternion.identity);
        }
    }
}
