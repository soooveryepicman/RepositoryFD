using System.Collections;
using UnityEngine;

public class AxeScript : MonoBehaviour
{
    public GameObject axeHitBox;
    public Transform firePoint;
    public Animator animator;
    public bool swung;
public AudioSource swingSound;
    private void Start()
    {
     
    }
    public void Swing()
    {
     StartCoroutine(atksequence());
    }
    public void Swing2()
    {
        StartCoroutine(atksequence2());
    }
    IEnumerator atksequence()
    {
        if (swung) yield break;
        swung = true;
        GameObject axeHit = Instantiate(axeHitBox, firePoint.position, firePoint.rotation);
        animator.SetTrigger("attack");
        float pitch = swingSound.pitch;
        pitch = Random.Range(0.9f, 1.1f);
        swingSound.Play();
        Destroy(axeHit, 0.3f);
        yield return new WaitForSeconds(0.8f);
        swung = false;
    }
    IEnumerator atksequence2()
    {
        if (swung) yield break;
        swung = true;
        GameObject axeHit = Instantiate(axeHitBox, firePoint.position, firePoint.rotation);
        animator.SetTrigger("attack2");
        float pitch = swingSound.pitch;
        pitch = Random.Range(0.9f, 1.1f);
        swingSound.Play();
        Destroy(axeHit, 0.3f);
        yield return new WaitForSeconds(0.8f);
        swung = false;
    }
}
