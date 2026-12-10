using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class HandColliderControl : MonoBehaviour
{
    public XRDirectInteractor directInteractor;
    public Collider handCollider;

    void Start()
    {
        if (directInteractor == null) directInteractor = GetComponent<XRDirectInteractor>();
        if (handCollider == null) handCollider = GetComponent<Collider>();

        directInteractor.selectEntered.AddListener(OnGrab);
        directInteractor.selectExited.AddListener(OnRelease);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        if (handCollider != null) handCollider.enabled = false;
    }

    void OnRelease(SelectExitEventArgs args)
    {
        if (handCollider != null) handCollider.enabled = true;
    }
}