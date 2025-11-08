using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed;
    public float groundDrag;
    public float jumpForce;
    public float jumpCooldown;
    public float airMultiplyer;
    bool canJump;
    private Vector3 savedVelo;

    [Header("Keybinds")]
    public KeyCode jumpkey = KeyCode.Space;

    [Header("Ground Check")]
    public float PlayerHeight;
    public LayerMask whatIsGround;
    bool grounded;

    [Header("misc")]
    public Transform orientation;
    float horizontalInput;
    float verticalInput;
    Vector3 moveDirection;
    Rigidbody rb;
    public Transform cam;
    public bool activeGrapple;

    [Header("moveStates")]
    public bool freeze;
    
    private void Start() {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        resetJump();
    }
    private void grabInputs() {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        if (Input.GetKey(jumpkey) && canJump && grounded) {
            canJump = false;
            jump();
            Invoke(nameof(resetJump), jumpCooldown);
        }
    }
    private void Update() {
        //ground check
        if (!Physics.Raycast(transform.position, Vector3.down, PlayerHeight * 0.5f + 0.05f, whatIsGround)) {
            grounded = Physics.Raycast(transform.position, Vector3.down, PlayerHeight * 0.5f + 0.2f, whatIsGround);
        } else {
            grounded = true;
        }

        grabInputs();
        speedControl();
        //grapple
        savedVelo = rb.velocity;
        if (freeze) {
            Debug.Log("freeze");
            rb.velocity = Vector3.zero;
        } else {
            rb.velocity = savedVelo;
        }
        //handle drag
        if (grounded && !activeGrapple) {
            rb.drag = groundDrag;
        } else {
            rb.drag = 0;
        }
    }
    private void FixedUpdate() {
        movePlayer();
    }
    private void movePlayer() {
        if (activeGrapple) {return;}
        // calculate movement direction
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;
        if (grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
        else if (!grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMultiplyer, ForceMode.Force);
    }
    private void speedControl() {
        if (activeGrapple) {return;}
        Vector3 flatVelo = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        if (flatVelo.magnitude > moveSpeed) {
            Vector3 limitedVelo = flatVelo.normalized * moveSpeed;
            rb.velocity = new Vector3(limitedVelo.x, rb.velocity.y, limitedVelo.z);
        }
    }
    private void jump() {
        Debug.Log("calljump");
        // reset y velocity
        rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }
    private void resetJump() {
        canJump = true;
    }

    private Vector3 velocityToSet;
    private void SetVelocity() {
        enableMovementOnNextTouch = true;
        rb.velocity = velocityToSet;

        //cam.DoFov(grappleFov);
    }
    // method that jumps player to grapple position
    private bool enableMovementOnNextTouch;
    /*public void JumpToPosition(Vector3 targetPosition, float trajectoryHeight)
    {
        activeGrapple = true;

        velocityToSet = CalculateJumpVelocity(transform.position, targetPosition, trajectoryHeight);
        Invoke(nameof(SetVelocity), 0.1f);

        Invoke(nameof(ResetRestrictions), 3f);
    }*/
    // very complicated math.
    public Vector3 CalculateJumpVelocity(Vector3 startPoint, Vector3 endPoint, float trajectoryHeight) {
        float gravity = Physics.gravity.y;
        float displacementY = endPoint.y - startPoint.y;
        Vector3 displacementXZ = new Vector3(endPoint.x - startPoint.x, 0f, endPoint.z - startPoint.z);

        Vector3 velocityY = Vector3.up * Mathf.Sqrt(-2 * gravity * trajectoryHeight);
        Vector3 velocityXZ = displacementXZ / (Mathf.Sqrt(-2 * trajectoryHeight / gravity) 
            + Mathf.Sqrt(2 * (displacementY - trajectoryHeight) / gravity));

        return velocityXZ + velocityY;
    }
}
