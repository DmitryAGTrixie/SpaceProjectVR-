using UnityEngine;

public class VRMovement : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float turnSpeed = 90f;
    public float gravity = -9.81f;
    public Transform cameraTransform;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (cameraTransform == null || controller == null) return;

        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        float moveY = Input.GetAxis("Vertical");
        float moveX = Input.GetAxis("Horizontal");
        if (Mathf.Abs(moveY) < 0.1f) moveY = 0f;
        if (Mathf.Abs(moveX) < 0.1f) moveX = 0f;

        Vector3 move = (forward * moveY + right * moveX) * moveSpeed;
        velocity.y += gravity * Time.deltaTime;
        controller.Move((move + velocity) * Time.deltaTime);

        float turn = Input.GetAxis("Horizontal2");
        if (Mathf.Abs(turn) > 0.1f)
        {
            Vector3 cameraPositionBefore = cameraTransform.position;
            transform.Rotate(0, turn * turnSpeed * Time.deltaTime, 0);
            Vector3 cameraPositionAfter = cameraTransform.position;
            Vector3 offset = cameraPositionBefore - cameraPositionAfter;
            controller.Move(offset);
        }
    }
}