using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
     
    public float speed = 12f;
    public float gravity = -9.81f * 2;
    public float jumpHeight = 3f;
     
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    [Header("Input Actions")]
    public InputActionProperty MoveAction;
    public InputActionProperty JumpAction;
     
    Vector3 velocity;
    bool isGrounded;
    
    private bool _isPlaying = false;

    private void OnEnable()
    {
        MoveAction.action.Enable();
        JumpAction.action.Enable();
        GameManager.Instance.OnStateChanged += currentState;
    }

    private void OnDisable()
    {
        MoveAction.action.Disable();
        JumpAction.action.Disable();
        GameManager.Instance.OnStateChanged -= currentState;
    }
    
    public void currentState(GameManager.GameState state)
    {
        _isPlaying = state == GameManager.GameState.Playing;
    }
    
    void FixedUpdate()
    {
        if (!_isPlaying) return;
        
        //checking if we hit the ground to reset our falling velocity, otherwise we will fall faster the next time
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
 
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        Vector2 moveInput = MoveAction.action.ReadValue<Vector2>();
        float x = moveInput.x;
        float z = moveInput.y;
 
        //right is the red Axis, foward is the blue axis
        Vector3 move = transform.right * x + transform.forward * z;
 
        controller.Move(move * speed * Time.deltaTime);
 
        //check if the player is on the ground so he can jump
        if (JumpAction.action.WasPressedThisFrame() && isGrounded)
        {
            //the equation for jumping
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
 
        velocity.y += gravity * Time.deltaTime;
 
        controller.Move(velocity * Time.deltaTime);
    }
}
