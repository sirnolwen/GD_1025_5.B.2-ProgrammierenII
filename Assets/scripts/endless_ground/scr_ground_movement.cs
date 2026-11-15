using UnityEngine;

public class scr_ground_movement : MonoBehaviour
{

    private GameObject ground;

    public int ground_speed = -14;

    private void Update()
    {
        transform.position += new Vector3(0, 0, ground_speed) * Time.deltaTime;
    }


}
