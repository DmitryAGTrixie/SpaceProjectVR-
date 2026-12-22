using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.SceneManagement;

public enum VRButtonAction
{
    LoadScene,   
    ShowPanel,   
    Quit        
}

public class VRButton : MonoBehaviour
{
    [Header("Настройки цвета")]
    public Color normalColor = new Color(1f, 1f, 1f, 0.5f);
    public Color hoverColor = new Color(0.5f, 0.8f, 1f, 0.8f);

    [Header("Действие кнопки")]
    public VRButtonAction action = VRButtonAction.LoadScene;
    public string sceneToLoad;          
    public GameObject panelToToggle;    

    private XRSimpleInteractable interactable;
    private Renderer buttonRenderer;
    private Color originalColor;

    void Start()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        buttonRenderer = GetComponent<Renderer>();

        if (buttonRenderer != null)
            originalColor = buttonRenderer.material.color;

        if (interactable != null)
        {
            interactable.hoverEntered.AddListener(OnHoverEnter);
            interactable.hoverExited.AddListener(OnHoverExit);
            interactable.selectEntered.AddListener(OnPress);
        }
    }

    private void OnHoverEnter(HoverEnterEventArgs args)
    {
        if (buttonRenderer != null) buttonRenderer.material.color = hoverColor;
    }

    private void OnHoverExit(HoverExitEventArgs args)
    {
        if (buttonRenderer != null) buttonRenderer.material.color = originalColor;
    }

    private void OnPress(SelectEnterEventArgs args)
    {
        Debug.Log($"Нажата кнопка: {gameObject.name}, действие: {action}");

        switch (action)
        {
            case VRButtonAction.LoadScene:
                if (!string.IsNullOrEmpty(sceneToLoad))
                    SceneManager.LoadScene(sceneToLoad);
                break;

            case VRButtonAction.ShowPanel:
                if (panelToToggle != null)
                    panelToToggle.SetActive(!panelToToggle.activeSelf);
                break;

            case VRButtonAction.Quit:
                Application.Quit();
                break;
        }
    }
}