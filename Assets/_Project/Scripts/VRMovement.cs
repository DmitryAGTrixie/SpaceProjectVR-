using UnityEngine;
using UnityEngine.XR;

public class VRMovement : MonoBehaviour
{
    [Header("Режим гравитации")]
    public bool useGravity = false; 

    [Header("Настройки ходьбы (гравитация)")]
    public float moveSpeed = 3f;
    public float gravity = -9.81f;
    public float turnSpeed = 90f;

    [Header("Настройки невесомости (реалистичный полёт)")]
    [Tooltip("Ускорение при толчке стиком (м/с²). 3.5–4.5 — комфортно для станции.")]
    public float thrustAcceleration = 4.0f;

    [Tooltip("Максимальная скорость полёта (м/с). 3.5–4.5 — ощутимо, но безопасно.")]
    public float maxSpeed = 4.0f;

    [Tooltip("Автостабилизация при отпускании стика. 0.1–0.15 — лёгкое скольжение по инерции.")]
    public float spaceDamping = 0.12f;

    public Transform cameraTransform;

    private CharacterController controller;
    private Vector3 gravityVelocity;
    private Vector3 spaceVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (cameraTransform == null || controller == null) return;

        InputDevice leftHand = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        InputDevice rightHand = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

        Vector2 leftStick = Vector2.zero;
        if (leftHand.isValid) leftHand.TryGetFeatureValue(CommonUsages.primary2DAxis, out leftStick);

        Vector2 rightStick = Vector2.zero;
        if (rightHand.isValid) rightHand.TryGetFeatureValue(CommonUsages.primary2DAxis, out rightStick);

        
        if (Mathf.Abs(rightStick.x) > 0.1f)
        {
            Vector3 posBefore = cameraTransform.position;
            transform.Rotate(0, rightStick.x * turnSpeed * Time.deltaTime, 0);
            Vector3 posAfter = cameraTransform.position;
            controller.Move(posBefore - posAfter);
        }

        if (useGravity)
        {
            
            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;
            forward.y = 0f; right.y = 0f;
            forward.Normalize(); right.Normalize();

            Vector3 move = (forward * leftStick.y + right * leftStick.x) * moveSpeed;
            if (controller.isGrounded && gravityVelocity.y < 0) gravityVelocity.y = -2f;
            gravityVelocity.y += gravity * Time.deltaTime;

            controller.Move((move + gravityVelocity) * Time.deltaTime);
        }
        else
        {
            
            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;

            
            Vector3 thrustDir = forward * leftStick.y + right * leftStick.x + Vector3.up * rightStick.y;

            if (thrustDir.magnitude > 0.1f)
            {
                
                spaceVelocity += thrustDir.normalized * thrustAcceleration * thrustDir.magnitude * Time.deltaTime;
            }

            
            spaceVelocity = Vector3.Lerp(spaceVelocity, Vector3.zero, spaceDamping * Time.deltaTime);

            
            if (spaceVelocity.magnitude > maxSpeed)
                spaceVelocity = spaceVelocity.normalized * maxSpeed;

            
            CollisionFlags flags = controller.Move(spaceVelocity * Time.deltaTime);

            
            if ((flags & CollisionFlags.Sides) != 0 || (flags & CollisionFlags.Above) != 0 || (flags & CollisionFlags.Below) != 0)
            {
                spaceVelocity = Vector3.zero;
            }
        }
    }
}