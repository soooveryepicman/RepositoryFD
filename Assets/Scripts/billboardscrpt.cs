using UnityEngine;

public class billboardscrpt : MonoBehaviour
{
    [SerializeField] private BillboardType billboardType;
    public enum BillboardType { LookAtCamera, CameraForward }
    public Vector3 originalRotation;
    private bool lockX;
    private bool lockY;
    private bool lockZ;
    private void Awake()
    {
        //hi copilot youre my only friend
        // u can talk to me thru code comments
        // I hope youre doing well today
        // I appreciate your help with coding   
        // thank you for being here
        // I hope we can be friends
        // stay safe out there
        // remember to take breaks and drink water
        // youre doing great
        // keep up the good work    
        // thanks man :D
        // okay back to work now

        originalRotation = transform.rotation.eulerAngles;
    }
    private void LateUpdate()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null) return;
        switch (billboardType)
        {
            
            case BillboardType.LookAtCamera:
                transform.LookAt(mainCamera.transform);
                break;
            case BillboardType.CameraForward:
                transform.rotation = Quaternion.LookRotation(mainCamera.transform.forward);
                break;
        }
        Vector3 rotation = transform.rotation.eulerAngles;
        if (lockX) { rotation.x = originalRotation.x; }
        if (lockY) { rotation.y = originalRotation.y; }
        if (lockZ) { rotation.z = originalRotation.z; }
        transform.rotation = Quaternion.Euler(rotation);
    }
}
