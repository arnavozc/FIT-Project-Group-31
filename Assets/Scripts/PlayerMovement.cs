
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float rotationSpeed = 100f;
    [SerializeField] private float acceleration = 8f;
    [SerializeField] private float gravity = -9.81f;

    private CharacterController controller;
    private float verticalVelocity;
    private float currentSpeed;

    public float CurrentSpeed => Mathf.Abs(currentSpeed);

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // Rotation
        transform.Rotate(Vector3.up * horizontal * rotationSpeed * Time.deltaTime);

        // Smooth acceleration and deceleration
        currentSpeed = Mathf.MoveTowards(
            currentSpeed,
            vertical * moveSpeed,
            acceleration * Time.deltaTime
        );

        // Movement
        Vector3 movement = transform.forward * currentSpeed;
        controller.Move(movement * Time.deltaTime);

        // Gravity
        if (controller.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;
        controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);
    }
}
