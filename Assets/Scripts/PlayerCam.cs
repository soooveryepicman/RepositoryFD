using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCam : MonoBehaviour
{
    float sensX = 40f;
    float sensY = 40f;
    public Transform orientation;
    public InputActionReference lookAction;
    float xRotation;
    float yRotation;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; 
        Cursor.visible = false;
    }

    private void OnEnable()
    {
        if (lookAction != null && lookAction.action != null)
            lookAction.action.Enable();
    }

    private void OnDisable()
    {
        if (lookAction != null && lookAction.action != null)
            lookAction.action.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX;
        float mouseY;

        if (lookAction != null && lookAction.action != null)
        {
            Vector2 look = lookAction.action.ReadValue<Vector2>();
            mouseX = look.x * Time.deltaTime * sensX;
            mouseY = look.y * Time.deltaTime * sensY;
        }
        else
        {
            mouseX = Input.GetAxis("Mouse X") * Time.deltaTime * sensX;
            mouseY = Input.GetAxis("Mouse Y") * Time.deltaTime * sensY;
        }

        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);

        orientation.rotation = Quaternion.Euler(0, yRotation, 0);
    }
}
