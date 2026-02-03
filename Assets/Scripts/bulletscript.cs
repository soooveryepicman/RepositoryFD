using UnityEngine;

public class bulletscript : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        if (other != null && other.CompareTag("Monster1"))
        {
            monsterscript m = other.GetComponent<monsterscript>();
            if (m != null)
            {
                m.resistance -= 2;
            }
            Destroy(gameObject);
        }
    }
}
