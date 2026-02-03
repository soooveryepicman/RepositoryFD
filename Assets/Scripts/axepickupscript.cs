using UnityEngine;

public class axepickupscript : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other != null && other.CompareTag("Player"))
        {
            Destroy(gameObject, 0.1f);
        }
    }
}
