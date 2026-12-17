using UnityEngine;
using UnityEngine.XR; 

public class VRMovement : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float turnSpeed = 90f;
    public float gravity = -9.81f;
    public Transform cameraTransform;

    private CharacterController controller;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (cameraTransform == null || controller == null) return;

        
        InputDevice leftHand = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        InputDevice rightHand = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

        
        Vector2 moveInput = Vector2.zero;
        if (leftHand.isValid)
            leftHand.TryGetFeatureValue(CommonUsages.primary2DAxis, out moveInput);

        Vector2 turnInput = Vector2.zero;
        if (rightHand.isValid)
            rightHand.TryGetFeatureValue(CommonUsages.primary2DAxis, out turnInput);

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f; right.y = 0f;
        forward.Normalize(); right.Normalize();

        
        Vector3 move = (forward * moveInput.y + right * moveInput.x) * moveSpeed;
        velocity.y += gravity * Time.deltaTime;
        controller.Move((move + velocity) * Time.deltaTime);

        
        if (Mathf.Abs(turnInput.x) > 0.1f)
        {
            Vector3 cameraPositionBefore = cameraTransform.position;
            transform.Rotate(0, turnInput.x * turnSpeed * Time.deltaTime, 0);
            Vector3 cameraPositionAfter = cameraTransform.position;
            controller.Move(cameraPositionBefore - cameraPositionAfter);
        }
    }
}