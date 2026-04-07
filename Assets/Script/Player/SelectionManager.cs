using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class SelectionManager : MonoBehaviour
{
    public static SelectionManager instance;
    public bool onTarget = false;
    public GameObject interaction_Info_UI;
    private TextMeshProUGUI interaction_text;

    public GameObject selectedObject;
    
    private bool _isPlaying = false;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }

        instance = this;
    }

    private void OnEnable()
    {
        GameManager.Instance.OnStateChanged += currentState;
    }

    private void OnDisable()
    {
        GameManager.Instance.OnStateChanged -= currentState;
    }

    public void currentState(GameManager.GameState state)
    {
        _isPlaying = state == GameManager.GameState.Playing;
    }

    private void Start()
    {
        interaction_text = interaction_Info_UI.GetComponent<TextMeshProUGUI>();
    }
 
    void Update()
    {
        if (!_isPlaying) return;
        
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            var selectionTransform = hit.transform;
            InteractableObject interactableObject = selectionTransform.GetComponent<InteractableObject>();
            if (interactableObject && interactableObject.playerInRange)
            {
                onTarget = true;
                selectedObject = interactableObject.gameObject;
                interaction_text.text = interactableObject.GetItemName();
                interaction_Info_UI.SetActive(true);
            }
            else
            { 
                onTarget = false;
                interaction_Info_UI.SetActive(false);
            }
        }
        else
        {
            onTarget = false;
            interaction_Info_UI.SetActive(false);
        }
    }
}
