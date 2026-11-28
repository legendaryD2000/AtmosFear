using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJump : MonoBehaviour
{
    [Header("Jump")]
    [SerializeField] private InputActionProperty jumpButton;
    [SerializeField] private float jumpHeight = 3f;

    [Header("References")]
    [SerializeField] private CharacterController cc;
    [SerializeField] private LayerMask groundLayers;

    [Header("Wall Jump")]
    [SerializeField] private float wallJumpControlTime = 0.15f;

    private float gravity = Physics.gravity.y;

    private Vector3 movement;
    private Vector3 wallJumpVelocity;

    private bool isWallRunning;
    private float wallJumpTimer;

    private void Update()
    {
        bool isGrounded = IsGrounded();

        // Normal ground jump
        if (jumpButton.action.WasPressedThisFrame() && isGrounded)
        {
            Jump();
        }

        // Normal gravity
        if (!isWallRunning)
        {
            movement.y += gravity * Time.deltaTime;
        }
        else
        {
            movement.y = 0f;
        }

        // Wall jump push gradually disappears
        if (wallJumpTimer > 0f)
        {
            wallJumpTimer -= Time.deltaTime;

            wallJumpVelocity = Vector3.Lerp(
                wallJumpVelocity,
                Vector3.zero,
                Time.deltaTime / wallJumpControlTime
            );
        }
        else
        {
            wallJumpVelocity = Vector3.zero;
        }

        Vector3 finalMovement = movement + wallJumpVelocity;

        cc.Move(finalMovement * Time.deltaTime);
    }

    private void Jump()
    {
        movement.y = Mathf.Sqrt(jumpHeight * -3.0f * gravity);
    }

    public void SetWallRunning(bool value)
    {
        isWallRunning = value;

        if (value)
        {
            movement.y = 0f;
            wallJumpVelocity = Vector3.zero;
        }
    }

    public void WallJump(Vector3 jumpVelocity)
    {
        // Vertical part becomes the normal jump velocity
        movement.y = jumpVelocity.y;

        // Horizontal part is only temporary
        wallJumpVelocity = new Vector3(
            jumpVelocity.x,
            0f,
            jumpVelocity.z
        );

        wallJumpTimer = wallJumpControlTime;

        isWallRunning = false;
    }

    private bool IsGrounded()
    {
        return Physics.CheckSphere(
            transform.position,
            0.2f,
            groundLayers
        );
    }
}