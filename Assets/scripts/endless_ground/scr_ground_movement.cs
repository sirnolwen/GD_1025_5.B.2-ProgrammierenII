using UnityEngine;

public class scr_ground_movement : MonoBehaviour
{
    public int ground_speed = -14;

    private void Update()
    {
        //Das Ground Asset wird mit einer Geschwindigkeit, die in ground_speed angegeben ist, auf der Z Achse bewegt
        transform.position += new Vector3(0, 0, ground_speed) * Time.deltaTime;
    }
}

