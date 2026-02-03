using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponScript : MonoBehaviour
{
    public int selected = 1;
    public Animator axeanim;
    public Animator gunanimator;
    public int rng = 1;
    public GameObject gun1;
    public GameObject axe;
    public Transform gunpoint;
    public Transform axepoint;
    public Transform Storage;
    public TextMeshProUGUI weaponDisplay;
    public bool HasAxe;
    void Start()
    {
        
    }
    IEnumerator rnge()
    {
        yield return new WaitForSeconds(0.5f);
        rng = UnityEngine.Random.Range(1, 3);
    }
    // Update is called once per frame
    void Update()
    {
       StartCoroutine(rnge());
        // Weapon switching logic
        if (selected == 1)
        {
            weaponDisplay.text = "Glock";
          gun1.transform.position = gunpoint.position;
          axe.transform.position = Storage.position;
        }
        else if (selected == 2)
        {
            weaponDisplay.text = "Axe";
            axe.transform.position = axepoint.position;
          gun1.transform.position = Storage.position;
        }

        if (Keyboard.current != null && selected == 1 && Keyboard.current.qKey.wasPressedThisFrame && HasAxe)
        {
            axeanim.SetTrigger("pull");
            selected = 2;
        }
        else if (Keyboard.current != null && selected == 2 && Keyboard.current.qKey.wasPressedThisFrame)
        {
            gunanimator.SetTrigger("draw");
            selected = 1;
        }

        //Attacks logic
        if(Mouse.current != null && selected == 1 && Mouse.current.leftButton.isPressed)
        {
            gun1.GetComponent<GunScript>().Shoot();
        }
        else if (Mouse.current != null && selected == 2 && Mouse.current.leftButton.isPressed && rng == 1)
        {
            axe.GetComponent<AxeScript>().Swing();
        }
        else if (Mouse.current != null && selected == 2 && Mouse.current.leftButton.isPressed && rng == 2)
        {
            axe.GetComponent<AxeScript>().Swing2();
        }
    }
}
