using Unity.VisualScripting;
using UnityEngine;

public class soundthing : MonoBehaviour
{
    public AudioSource swingSound;
    public AudioSource metalSound;
    public AudioSource fleshSound;
    public AudioSource woodSound;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject != null &&  other.gameObject.CompareTag("Metal"))
        {
            metalSound.Play();
        }
    
        else if (other.gameObject != null && other.gameObject.CompareTag("Wood"))
        {
            woodSound.Play();
        }

    }
}
