using UnityEngine;

public class scr_obstacles_spawner : MonoBehaviour
{
    [SerializeField] private GameObject obstacle;

    private Vector3 spawnpos = new Vector3(0, 3.41f, 18.26f);

    public float startdelay = 2f;

    public float repeat = 2f;
    private void Start()
    {
        InvokeRepeating("obstacle_spawn", startdelay, repeat);

    }

    private void obstacle_spawn()
    {
        Instantiate(obstacle, spawnpos, obstacle.transform.rotation);
    }
}
