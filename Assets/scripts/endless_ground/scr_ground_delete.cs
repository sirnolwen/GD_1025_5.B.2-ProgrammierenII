using Unity.VisualScripting;
using UnityEngine;

public class scr_ground_delete : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        //Wenn das Ground Asset mit der Triggerbox kollidiert, wird das Ground Asset gelöscht.
        if (other.gameObject.CompareTag("destroy"))
        {
            Destroy(gameObject);
        }
    }
}
