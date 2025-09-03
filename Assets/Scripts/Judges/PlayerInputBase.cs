using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerInputBase : MonoBehaviour
{
    [SerializeField] InputAction keyInput;

    public void Initialize()
    {
        keyInput.Enable();
    }
    
    public void SetInputAction(InputAction action)
    {
        keyInput = action;
    }
    
    public void SubscribeKeyInput(System.Action<InputAction.CallbackContext> action)
    {
        keyInput.performed += action;
    }
}