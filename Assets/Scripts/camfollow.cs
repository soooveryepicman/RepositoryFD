using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class camfollow : MonoBehaviour
{
    public Transform orientation;

    void Update()
    {
        transform.position = orientation.position;
    }
}
