using Unity.VisualScripting;
using UnityEngine;

public class scr_ground_generator : MonoBehaviour
{
    [SerializeField] GameObject ground;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Instantiate(ground, new Vector3(0, 1.82f, 18.23328f), Quaternion.identity);
        }
    }
}
