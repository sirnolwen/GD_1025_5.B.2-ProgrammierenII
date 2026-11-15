using Unity.VisualScripting;
using UnityEngine;

public class scr_ground_delete : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("destroy"))
        {
            Destroy(gameObject);
            Debug.Log("Hallo");
        }
    }


}
