using UnityEngine;
using UnityEngine.XR;

public class VRComfort : MonoBehaviour
{
    public float comfortFOV = 60f;
    public float transitionSpeed = 8f;
    private float normalFOV;
    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        normalFOV = cam.fieldOfView;
    }

    void Update()
    {
        InputDevice rightHand = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        Vector2 turnInput = Vector2.zero;
        if (rightHand.isValid)
            rightHand.TryGetFeatureValue(CommonUsages.primary2DAxis, out turnInput);

        float targetFOV = Mathf.Abs(turnInput.x) > 0.1f ? comfortFOV : normalFOV;
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFOV, Time.deltaTime * transitionSpeed);
    }
}