using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class monsterscript : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform player;
    public LayerMask whatIsPlayer;

    public float speed = 3.5f;
    public float sightRange = 10f;
    private bool playerInSightRange;
    public int resistance = 8;
    public Transform location;
    public GameObject mobject;
    public CapsuleCollider monstercollider;
    public AudioSource monsterAudio;
    void Awake()
    {
     
        GameObject playerObj = GameObject.Find("Player");
        if (playerObj != null) player = playerObj.transform;

        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if(resistance <= 0)
        {
            transform.position = location.position;
            resistance = 8;
            resistance += 4;
        }
       
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);

        if (playerInSightRange)
        {
            ChasePlayer();
        }
        else
        {
         
            agent.SetDestination(transform.position);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other != null && other.CompareTag("Player"))
        {
          StartCoroutine( ResetLocation());
        }
    }
    private void ChasePlayer()
    {
        agent.speed = speed;
        agent.SetDestination(player.position);
   
    }

 
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, sightRange);
    }
    IEnumerator ResetLocation()
    {
        monsterAudio.enabled = false;
        monstercollider.enabled = false;
        mobject.SetActive(false);
        yield return new WaitForSeconds(3);
        monsterAudio.enabled = true;
        monstercollider.enabled = true;
        mobject.SetActive(true);
        transform.position = location.position;
    }
    
}