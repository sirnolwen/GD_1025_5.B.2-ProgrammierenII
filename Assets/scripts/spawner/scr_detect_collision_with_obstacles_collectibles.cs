using Unity.VisualScripting;
using UnityEngine;

public class scr_detect_collision_with_obstacles_collectibles : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("obstacle") || other.gameObject.CompareTag("collectible"))
        {
            Destroy(gameObject);
        }
        else
        {
            Destroy(gameObject.GetComponent<scr_detect_collision_with_obstacles_collectibles>());
        }
    }
}