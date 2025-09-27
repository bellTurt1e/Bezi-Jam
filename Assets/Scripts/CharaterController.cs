using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float acceleration = 50f;
    public float deceleration = 50f;
    
    [Header("Interaction Settings")]
    public float interactionRange = 2f;
    public LayerMask interactableLayer = 1;
    
    [Header("Fishing Settings")]
    public float fishingRange = 3f;
    public LayerMask fishingLayer = 1;
    
    private Rigidbody2D rb2D;
    private PlayerInputActions inputActions;
    private Vector2 moveInput;
    private bool isFishing = false;
    public LayerMask interactablesLayer;
    public LayerMask fishingSpotsLayer;

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        inputActions = new PlayerInputActions();
        
        inputActions.Player.Move.performed += OnMovePerformed;
        inputActions.Player.Move.canceled += OnMoveCanceled;
        inputActions.Player.Interact.performed += OnInteractPerformed;
        inputActions.Player.Fish.performed += OnFishPerformed;
    }
    
    private void OnEnable()
    {
        inputActions.Enable();
    }
    
    private void OnDisable()
    {
        inputActions.Disable();
    }
    
    private void FixedUpdate()
    {
        HandleMovement();
    }
    
    private void HandleMovement()
    {
        if (isFishing) return;
        
        Vector2 targetVelocity = moveInput * moveSpeed;
        Vector2 velocityDifference = targetVelocity - rb2D.linearVelocity;
        
        float accelerationRate = (Mathf.Abs(targetVelocity.x) > 0.01f) ? acceleration : deceleration;
        
        Vector2 movement = velocityDifference * accelerationRate * Time.fixedDeltaTime;
        rb2D.linearVelocity += movement;
        
        if (moveInput.x != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(moveInput.x), 1, 1);
        }
    }
    
    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
    
    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        moveInput = Vector2.zero;
    }
    
    private void OnInteractPerformed(InputAction.CallbackContext context)
    {
        Debug.Log("Interact button pressed!");
        TryInteract();
    }
    
    private void OnFishPerformed(InputAction.CallbackContext context)
    {
        TryFish();
    }
    
    private void TryInteract()
    {
        Debug.Log("Checking for interactables...");
        Collider2D[] nearbyInteractables = Physics2D.OverlapCircleAll(transform.position, interactionRange, interactablesLayer);
        Debug.Log("Found " + nearbyInteractables.Length + " interactables");
        Collider2D closestInteractable = null;
        float closestDistance = float.MaxValue;
        
        foreach (Collider2D interactable in nearbyInteractables)
        {
            float distance = Vector2.Distance(transform.position, interactable.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestInteractable = interactable;
            }
        }
        
        if (closestInteractable != null)
        {
            IInteractable interactableComponent = closestInteractable.GetComponent<IInteractable>();
            if (interactableComponent != null)
            {
                interactableComponent.Interact(this);
            }
        }
    }
    
    private void TryFish()
    {
        if (isFishing) return;
        
        Collider2D[] fishingSpots = Physics2D.OverlapCircleAll(transform.position, fishingRange, fishingLayer);
        
        if (fishingSpots.Length > 0)
        {
            StartFishing();
        }
    }
    
    private void StartFishing()
    {
        isFishing = true;
        rb2D.linearVelocity = Vector2.zero;
        Debug.Log("Started fishing!");
    }
    
    public void StopFishing()
    {
        isFishing = false;
        Debug.Log("Stopped fishing!");
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
        
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, fishingRange);
    }
}
