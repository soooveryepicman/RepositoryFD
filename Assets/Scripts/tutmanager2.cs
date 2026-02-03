using UnityEngine;

public class tutmanager2 : MonoBehaviour
{
    public GameObject tut2dialogue;
    private void OnTriggerEnter(Collider other)
    {
        if (other != null && other.CompareTag("Player"))
        {
            tut2dialogue.SetActive(true);
            Destroy(tut2dialogue, 8f);
        }
     
    }
}
