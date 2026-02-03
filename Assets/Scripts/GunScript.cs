using System.Collections;
using TMPro;
using UnityEngine;

public class GunScript : MonoBehaviour
{
    public GameObject hitScan;
    public Transform firePoint;
    public Animator animator;
    public bool shot;
    public int ammo = 20;
    public bool empty;
    public TextMeshProUGUI ammoDisplay;
    public AudioSource shootSound;

    public void Shoot()
    {
        StartCoroutine(shootsequence());
    }
    private void Update()
    {
        ammoDisplay.text = ammo.ToString();
        if (ammo <= 0)
        {
            empty = true;
        }
        else
        {
            empty = false;
        }

    }
    IEnumerator shootsequence()
    {
        if (shot) yield break;
        if (empty) yield break;
        shot = true;
        ammo -= 1;
        animator.SetTrigger("shoot");
        shootSound.Play();
        GameObject hit = Instantiate(hitScan, firePoint.position, firePoint.rotation);
        Destroy(hit, 0.1f);
        yield return new WaitForSeconds(0.5f);
        shot = false;
    }

    public void PickUp()
    {
        Debug.Log("Ammo picked up");
        ammo += 10;
        
    }
}
