using NUnit.Framework;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class scr_obstacles_spawner : MonoBehaviour
{
    [SerializeField] private GameObject obstacle;

    private float start_delay = 0f;

    private int[] spawn_repeat = new int[4];

    private float[] spawn_pos = new float[3];
    private float actual_spawn_pos_of_obstacle;
    private int actual_spawn_repeat = 2;

    private int test;

    private void Awake()
    {
        spawn_pos[0] = -2.5f;
        spawn_pos[1] = 0f;
        spawn_pos[2] = 2.5f;

        spawn_repeat[0] = 2;
        spawn_repeat[1] = 4;
        spawn_repeat[2] = 6;
        spawn_repeat[3] = 12;

        InvokeRepeating("obstacle_spawn", start_delay, actual_spawn_repeat);
        Debug.Log(actual_spawn_repeat);
    }

    private void obstacle_spawn()
    {
        int randomIndex_pos = Random.Range(0, 3);
        actual_spawn_pos_of_obstacle = spawn_pos[randomIndex_pos];

        int randomIndex_repeat = Random.Range(0, 4);
        actual_spawn_repeat = spawn_repeat[randomIndex_repeat];

        Debug.Log(actual_spawn_repeat);
        Instantiate(obstacle, new Vector3(actual_spawn_pos_of_obstacle, 3.41f, 285.26f), obstacle.transform.rotation);
    }
}