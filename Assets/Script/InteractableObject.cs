using UnityEngine;
using UnityEngine.InputSystem;

public class InteractableObject : MonoBehaviour
{
    public bool playerInRange;
    public string ItemName;
    
    private bool _isPlaying = false;
    
    [Header("Input Actions")]
    public InputActionProperty attackAction;
    
    
    private void OnEnable()
    {
        attackAction.action.Enable();
        GameManager.Instance.OnStateChanged += currentState;
    }

    private void OnDisable()
    {
        attackAction.action.Disable();
        GameManager.Instance.OnStateChanged -= currentState;
    }
    
    public void currentState(GameManager.GameState state)
    {
        _isPlaying = state == GameManager.GameState.Playing;
    }
    
    public string GetItemName()
    {
        return ItemName;
    }

    private void Update()
    {
        if (_isPlaying && attackAction.action.WasPressedThisFrame() && playerInRange && SelectionManager.instance.onTarget && SelectionManager.instance.selectedObject == gameObject)
        {
            if (!InventorySystem.Instance.CheckIfFull())
            {
                Debug.Log("Item Adding into Inventory ==> "+ItemName);
                InventorySystem.Instance.AddToInventory(ItemName);
                Destroy(gameObject);
            }
            else
            {
                Debug.Log("Inventory is Full");
            }
            
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
    
    
}
