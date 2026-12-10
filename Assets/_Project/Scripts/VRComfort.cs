using UnityEngine;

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
        float turn = Input.GetAxis("Horizontal2");
        float targetFOV = Mathf.Abs(turn) > 0.1f ? comfortFOV : normalFOV;
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFOV, Time.deltaTime * transitionSpeed);
    }
}