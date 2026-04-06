using UnityEngine;
using UnityEngine.InputSystem;

public class MouseMovement : MonoBehaviour
{
    public float mouseSensitivity = 100f;
     
    float xRotation = 0f;
    float YRotation = 0f;

    [Header("Input Actions")]
    public InputActionProperty LookAction;

    private void OnEnable()
    {
        LookAction.action.Enable();
    }

    private void OnDisable()
    {
        LookAction.action.Disable();
    }
     
    void Update()
    {
        if (InventorySystem.Instance.isOpen) return;
        
        Vector2 lookInput = LookAction.action.ReadValue<Vector2>();
        float mouseX = lookInput.x * mouseSensitivity * Time.deltaTime;
        float mouseY = lookInput.y * mouseSensitivity * Time.deltaTime;
     
        //control rotation around x axis (Look up and down)
        xRotation -= mouseY;
  
        //we clamp the rotation so we cant Over-rotate (like in real life)
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
  
        //control rotation around y axis (Look up and down)
        YRotation += mouseX;
  
        //applying both rotations
        transform.localRotation = Quaternion.Euler(xRotation, YRotation, 0f);
    }
}
