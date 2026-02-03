using UnityEngine;

public class haloscript : MonoBehaviour
{
    public GameObject haloobj;
    public GameObject haloeffect;
    public GameObject TutDialogue1;
    public Animator open;
    public PlayerMovement playerMovement;
    public bool pickedup = false;
    void OnTriggerEnter(Collider other)
    {
        if (other != null && other.CompareTag("Player"))
        {
            pickedup = true;
            Debug.Log(other.name);
            open.SetTrigger("open");
           TutDialogue1.SetActive(true);
            Destroy( TutDialogue1, 8f);
            haloobj.SetActive(false);
            haloeffect.SetActive(true);
            playerMovement.moveSpeed += 2f;
        }
       
    }
}
