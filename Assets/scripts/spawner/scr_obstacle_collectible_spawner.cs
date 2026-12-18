using NUnit.Framework;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;


public class scr_obstacle_collectible_spawner : MonoBehaviour
{
    #region SerializeField, Deklaration
    [SerializeField] private GameObject asset;
    [SerializeField] private float spawn_posZ = 285.26f;
    [SerializeField] private float spawn_posY = 3.41f;
    [SerializeField] int[] spawn_chances = new int[4];

    private float spawn_delay = 0f;
    private float[] spawn_posX = new float[3];
    private float current_spawn_posX;
    private float current_spawn_chances = 1;
    #endregion

    #region methods
    private void Awake()
    {
        spawn_posX[0] = -2.5f;
        spawn_posX[1] = 0f;
        spawn_posX[2] = 2.5f;

        invoke_repeating();
    }

    private void obstacle_spawn()
    {
        int randomIndex_pos = Random.Range(0, 3);
        current_spawn_posX = spawn_posX[randomIndex_pos];
        
        int randomIndex_repeat = Random.Range(0, 4);
        current_spawn_chances = spawn_chances[randomIndex_repeat];
        spawn_delay = current_spawn_chances;

        Instantiate(asset, new Vector3(current_spawn_posX, spawn_posY, spawn_posZ), asset.transform.rotation);
        
        CancelInvoke();
        invoke_repeating();
    }
    private void invoke_repeating()
    {
        InvokeRepeating("obstacle_spawn", spawn_delay, current_spawn_chances);
    }
    #endregion
}