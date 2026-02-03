using UnityEngine;

public class exitlvl : MonoBehaviour
{
    public Animator animator;
    private void OnTriggerEnter(Collider other)
    {
        if(other != null && other.CompareTag("Player"))
        {
            animator.enabled = true;
        }
    }
}
