using System.Collections;
using UnityEngine;

public class SceneThing : MonoBehaviour
{
   public GameObject dialoguel;
    private void Awake()
    {
        StartCoroutine(wait());

    }
    IEnumerator wait()
    {
    
        dialoguel.SetActive(true);
        yield return new WaitForSeconds(8f);
        dialoguel.SetActive(false);
    }
}
