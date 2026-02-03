using System.Collections;
using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class PlayerManager : MonoBehaviour
{
    [Header("Halo Settings")]
    public haloscript haloscript;

    public ingamehaloscript mainhaloscript;

    public GameObject visualhalo;

    public BoxCollider boxCollider;

    [Header("External Scripts")]
    public PlayerMovement playerMovement;

    public WeaponScript weaponScript;

    public GunScript gunScript;

    public ingamehaloscript ighs;
    [Header("Components")]


    public Animator animator;

    [Header("Displays")]

    public float sanity;

    public TextMeshProUGUI sanitytxt;

 

    public string sceneName;

   
    private void Start()
    {
        sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
    }
    private void Update()
    {
        sanitytxt.text = sanity.ToString();
        if(sanity <= 0f)
        {
            SceneManager.LoadScene(sceneName);
        }
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other != null && other.CompareTag(("deployHalo")) && haloscript.pickedup == false)
        {
            haloscript.pickedup = true;
            Debug.Log(other.name);
            visualhalo.SetActive(false);
            ighs.pickedup = true;
            boxCollider.enabled = false;
            mainhaloscript.haloeffect.SetActive(true);
        }
        if (sceneName == "TutorialScene")
        {
            if (other != null && other.CompareTag("deployHalo") && haloscript.pickedup == true)
            {

                haloscript.pickedup = false;
                Debug.Log(other.name);
                visualhalo.SetActive(true);
                haloscript.pickedup = false;
                boxCollider.enabled = false;
                haloscript.haloeffect.SetActive(false);
                animator.enabled = true;
                playerMovement.moveSpeed -= 2f;
            }

        } else
        {
            if (other != null && other.CompareTag("deployHalo") && ighs.pickedup == true)
            {

                mainhaloscript.pickedup = false;
                Debug.Log(other.name);
                visualhalo.SetActive(true);
                ighs.pickedup = false;
                boxCollider.enabled = false;
                mainhaloscript.haloeffect.SetActive(false);
                animator.enabled = true;
                playerMovement.moveSpeed -= 2f;
            }
        }



        if (other != null && other.CompareTag("ammoBox"))
        {

            if (gunScript != null)
            {
                gunScript.PickUp();
                Destroy(other.gameObject);
            }
        }
        if(other != null && other.CompareTag("pickupaxe"))
        {
            weaponScript.HasAxe = true;
            weaponScript.selected = 2;
        }
        if(other != null && other.CompareTag("Monster1"))
        {
            sanity -= 4f;
        }
    }
}
