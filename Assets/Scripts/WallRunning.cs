using UnityEngine;
using UnityEngine.InputSystem;

public class WallRunning : MonoBehaviour
{
    [Header("Wall Running")]
    [SerializeField] private LayerMask whatIsWall;
    [SerializeField] private float wallCheckDistance = 0.8f;
    [SerializeField] private float wallRunSpeed = 6f;
    [SerializeField] private float wallStickForce = 1.5f;
    [SerializeField] private float maxWallRunTime = 2f;

    [Header("Wall Jump")]
    [SerializeField] private InputActionProperty jumpButton;
    [SerializeField] private float wallJumpUpForce = 7f;
    [SerializeField] private float wallJumpAwayForce = 5f;

    [Header("Reference")]
    [SerializeField] private Transform orientation;

    private CharacterController cc;
    private PlayerJump playerJump;

    private RaycastHit leftWallHit;
    private RaycastHit rightWallHit;

    private bool wallLeft;
    private bool wallRight;

    private bool isWallRunning;
    private float wallRunTimer;

    private void Start()
    {
        cc = GetComponent<CharacterController>();
        playerJump = GetComponent<PlayerJump>();
    }

    private void Update()
    {
        CheckForWall();

        // Start wall running when airborne and next to a wall
        if (!isWallRunning)
        {
            if (!cc.isGrounded && (wallLeft || wallRight))
            {
                StartWallRun();
            }

            return;
        }

        // Count down wall-run time
        wallRunTimer -= Time.deltaTime;

        // Stop wall running
        if ((!wallLeft && !wallRight) ||
            cc.isGrounded ||
            wallRunTimer <= 0f)
        {
            StopWallRun();
            return;
        }

        // Wall jump
        if (jumpButton.action.WasPressedThisFrame())
        {
            WallJump();
            return;
        }

        WallRunMovement();
    }

    private void CheckForWall()
    {
        Vector3 rayOrigin = cc.bounds.center;

        wallLeft = Physics.Raycast(
            rayOrigin,
            -orientation.right,
            out leftWallHit,
            wallCheckDistance,
            whatIsWall
        );

        wallRight = Physics.Raycast(
            rayOrigin,
            orientation.right,
            out rightWallHit,
            wallCheckDistance,
            whatIsWall
        );

        Debug.DrawRay(
            rayOrigin,
            -orientation.right * wallCheckDistance,
            wallLeft ? Color.green : Color.red
        );

        Debug.DrawRay(
            rayOrigin,
            orientation.right * wallCheckDistance,
            wallRight ? Color.green : Color.red
        );
    }

    private void StartWallRun()
    {
        isWallRunning = true;
        wallRunTimer = maxWallRunTime;

        playerJump.SetWallRunning(true);
    }

    private void StopWallRun()
    {
        if (!isWallRunning)
            return;

        isWallRunning = false;

        playerJump.SetWallRunning(false);
    }

    private void WallRunMovement()
    {
        RaycastHit wallHit = GetWallHit();

        Vector3 forward = orientation.forward;
        forward.y = 0f;
        forward.Normalize();

        // Direction along the wall
        Vector3 wallDirection =
            Vector3.Cross(wallHit.normal, Vector3.up);

        // Make sure the player moves forward
        if (Vector3.Dot(wallDirection, forward) < 0f)
        {
            wallDirection = -wallDirection;
        }

        // Move along the wall
        Vector3 movement = wallDirection * wallRunSpeed;

        // Keep the player against the wall
        movement += -wallHit.normal * wallStickForce;

        // No vertical movement while wall running
        movement.y = 0f;

        cc.Move(movement * Time.deltaTime);
    }

    private void WallJump()
    {
        RaycastHit wallHit = GetWallHit();

        // Push away from wall + upward
        Vector3 jumpVelocity =
            wallHit.normal * wallJumpAwayForce +
            Vector3.up * wallJumpUpForce;

        playerJump.WallJump(jumpVelocity);

        StopWallRun();
    }

    private RaycastHit GetWallHit()
    {
        if (wallLeft && wallRight)
        {
            return leftWallHit.distance < rightWallHit.distance
                ? leftWallHit
                : rightWallHit;
        }

        if (wallLeft)
        {
            return leftWallHit;
        }

        return rightWallHit;
    }
}