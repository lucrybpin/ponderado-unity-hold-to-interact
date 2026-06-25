using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UIInteraction : MonoBehaviour
{
    [SerializeField] InputAction _inputAction;
    [SerializeField] Image _interactionBar;

    void OnEnable()
    {
        _inputAction.Enable();
        _inputAction.performed += OnInteractPerformed;
        _inputAction.canceled += OnInteractCanceled;
    }

    void OnDisable()
    {
        _inputAction.performed -= OnInteractPerformed;
        _inputAction.canceled -= OnInteractCanceled;
    }

    void Update()
    {
        if(_inputAction.phase == InputActionPhase.Started)
        {
            _interactionBar.fillAmount = _inputAction.GetTimeoutCompletionPercentage();
        }
    }

    void OnInteractPerformed(InputAction.CallbackContext context)
    {
        _interactionBar.fillAmount = 1f;
        Debug.Log($">>>> Interact Performed!");
    }

    void OnInteractCanceled(InputAction.CallbackContext context)
    {
        _interactionBar.fillAmount = 0f;
        Debug.Log($">>>> Interact Canceled.");
        
    }

}
