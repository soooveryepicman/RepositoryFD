using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class exitscript : MonoBehaviour
{
    public Animator animator;
    void OnTriggerEnter(Collider other)
    {
        if (other != null && other.CompareTag("Player"))
        {
      StartCoroutine(WaitAndLoad());
        }
    }
    IEnumerator WaitAndLoad()
    {
        animator.enabled = true;
        yield return new WaitForSeconds(2);
        UnityEngine.SceneManagement.SceneManager.LoadScene("Lvl1");
    }
}
