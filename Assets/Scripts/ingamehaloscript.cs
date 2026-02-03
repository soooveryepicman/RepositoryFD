using UnityEngine;

public class ingamehaloscript : MonoBehaviour
{
    public GameObject haloeffect;

    public PlayerMovement playerMovement;
    public GameObject haloobj;
    public bool pickedup = false;
    private void OnTriggerEnter(Collider other)
    {
        if (other != null && other.CompareTag("Player"))
        {
            pickedup = true;
            haloobj.SetActive(false);
            haloeffect.SetActive(true);
            playerMovement.moveSpeed += 2f;
        }
        
             
  

    }

}