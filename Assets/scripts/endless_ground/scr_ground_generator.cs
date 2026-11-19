using Unity.VisualScripting;
using UnityEngine;

public class scr_ground_generator : MonoBehaviour
{
    [SerializeField] GameObject ground_asset;

    private void OnTriggerEnter(Collider other)
    {
        //Wenn der Spieler in die Triggerbox coll_ground_createinstance kollidiert, dann wird an der in Vector 3
        //angegebene Position eine Instance des Ground Assets erzeugt. 
        if (other.gameObject.CompareTag("Player"))
        {
            Instantiate(ground_asset, new Vector3(0, 1.82f, 18.23328f), Quaternion.identity);
        }
    }
}
