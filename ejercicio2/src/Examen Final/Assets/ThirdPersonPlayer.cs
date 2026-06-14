using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonPlayer : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;
    public float gravity = -9.81f;
    public float jumpHeight = 2f;

    public Transform cameraTransform;

    private CharacterController controller;
    private Vector3 velocity;

    private Animator animator;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.aKey.isPressed)
            horizontal -= 1f;

        if (Keyboard.current.dKey.isPressed)
            horizontal += 1f;

        if (Keyboard.current.sKey.isPressed)
            vertical -= 1f;

        if (Keyboard.current.wKey.isPressed)
            vertical += 1f;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        Vector3 move =
            forward * vertical +
            right * horizontal;

        bool isMoving = move.magnitude > 0.1f;

        animator.SetBool("isWalking", isMoving);

        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            animator.SetTrigger("isDancing");
        }

        if (move.magnitude > 0.1f)
        {
            move.Normalize();

            if (move.sqrMagnitude > 0.01f)
            {
                float targetAngle =
                    Mathf.Atan2(
                        move.x,
                        move.z
                    ) * Mathf.Rad2Deg;

                Quaternion targetRotation =
                    Quaternion.Euler(
                        0f,
                        targetAngle,
                        0f
                    );

                transform.rotation =
                    Quaternion.Slerp(
                        transform.rotation,
                        targetRotation,
                        rotationSpeed * Time.deltaTime
                    );
            }

            controller.Move(
                move *
                moveSpeed *
                Time.deltaTime
            );
        }

        if (controller.isGrounded)
        {
            velocity.y = -2f;

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                velocity.y =
                    Mathf.Sqrt(
                        jumpHeight * -2f * gravity
                    );
            }
        }

        velocity.y += gravity * Time.deltaTime;

        controller.Move(
            velocity * Time.deltaTime
        );
    }
}