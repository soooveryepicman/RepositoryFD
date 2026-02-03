using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed;
   
    public float groundDrag;

    public float jumpForce;
    public float jumpCooldown;
    public float airMultiplier;
    bool readyToJump;

     public float walkSpeed;
    public float sprintSpeed;

    [Header("Keybinds")]
    public KeyCode jumpKey = KeyCode.Space; // fallback for legacy input
    [Header("Input System")]
    public InputActionReference movementAction;

    public InputActionReference jumpAction;

    [Header("Move Settings")]

    public bool isrunning;

    public bool canrun = true;

    public float stamina = 100f;

    bool grounded;

    public AudioSource footstepSound;

    public Transform orientation;

    public bool isWalking;
    [Header("Ground Check")]

    public float playerHeight;

    public LayerMask whatIsGround;



    float stepTimer;

    public float stepInterval = 0.5f;

    float horizontalInput;

    float verticalInput;



    Vector3 moveDirection;
    [Header("Displays")]
    public TextMeshProUGUI staminatxt;
    public string sceneName;
    Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        readyToJump = true;
    }

    private void OnEnable()
    {
        if (movementAction != null && movementAction.action != null)
            movementAction.action.Enable();

        if (jumpAction != null && jumpAction.action != null)
        {
            jumpAction.action.Enable();
            jumpAction.action.performed += OnJumpPerformed;
        }
    }

    private void OnDisable()
    {
        if (movementAction != null && movementAction.action != null)
            movementAction.action.Disable();

        if (jumpAction != null && jumpAction.action != null)
        {
            jumpAction.action.performed -= OnJumpPerformed;
            jumpAction.action.Disable();
        }
    }

    private void Update()
    {
        sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        staminatxt.text = "Stamina: " + Mathf.RoundToInt(stamina).ToString();
        isWalking = grounded && (Mathf.Abs(horizontalInput) > 0.1f || Mathf.Abs(verticalInput) > 0.1f);
        if (Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed && canrun && stamina > 0f && isWalking)
        {
            isrunning = true;
            moveSpeed = 10;
            stamina -= 5f * Time.deltaTime;
        }
        else if (Keyboard.current != null && !Keyboard.current.leftShiftKey.isPressed)
        {
            isrunning = false;
            moveSpeed = 5;
            if (stamina < 100f)
            {
                stamina += 5f * Time.deltaTime;
            }
        }
        if (isrunning)
        {
            stepInterval = 0.25f;
        }
        else
        {
            stepInterval = 0.5f;
        }
        if (isWalking)
        {
            stepTimer -= Time.deltaTime;

            if (stepTimer <= 0f)
            {
                footstepSound.Play();
                stepTimer = stepInterval;
            }
        }
        else
        {
            stepTimer = 0f;
        }
        if (stamina <= 0f)
        {
            canrun = false;
            isrunning = false;
            moveSpeed = 5;
        }
        else if (stamina >= 5f)
        {
            canrun = true;
        }
            // ground check
            grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.3f, whatIsGround);

        MyInput();
        SpeedControl();

        // handle drag
        if (grounded)
            rb.linearDamping = groundDrag;
        else
            rb.linearDamping = 0;
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void MyInput()
    {
        // read movement from new Input System if assigned, otherwise fallback to legacy
        if (movementAction != null && movementAction.action != null)
        {
            Vector2 mv = movementAction.action.ReadValue<Vector2>();
            horizontalInput = mv.x;
            verticalInput = mv.y;
        }
        else
        {
            horizontalInput = Input.GetAxisRaw("Horizontal");
            verticalInput = Input.GetAxisRaw("Vertical");
        }

        // legacy jump fallback (new Input System handled via performed callback)
        if ((jumpAction == null || jumpAction.action == null) && Input.GetKey(jumpKey) && readyToJump && grounded)
        {
            readyToJump = false;

            Jump();

            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void OnJumpPerformed(InputAction.CallbackContext ctx)
    {
        if (readyToJump && grounded)
        {
            readyToJump = false;
            Jump();
            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void MovePlayer()
    {
        // calculate movement direction
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        // on ground
        if (grounded)
        {
       
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
        }

        // in air
        else if (!grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMultiplier, ForceMode.Force);
    }

    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        // limit velocity if needed
        if (flatVel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
       
        }
    }

    private void Jump()
    {
        // reset y velocity
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }
    private void ResetJump()
    {
        readyToJump = true;
    }
 
  
}