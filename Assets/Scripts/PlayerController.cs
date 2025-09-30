using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    public NavMeshAgent agent;
    public Camera playerCamera;
    public LayerMask interactableLayer;
    public PlayerInput playerInput;
    
    [Header("Settings")]
    public float stoppingDistance = 1.5f;
    
    private Interactable currentTarget;
    private bool isMovingToInteractable = false;

    private void Start()
    {
        GameInput.Instance.OnPlayerInteractPress += OnInteractPerformed;
    }

    void OnInteractPerformed(object _, InputAction.CallbackContext callbackContext)
    {
        Debug.Log("Interaction Performed");
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = playerCamera.ScreenPointToRay(mousePosition);
        RaycastHit hit;
        float maxInteractionDistance = 50f;
        if (Physics.Raycast(ray, out hit, Mathf.Infinity, interactableLayer))
        {
            Interactable interactable = hit.collider.GetComponent<Interactable>();
            if (interactable != null)
            {
                SetInteractionTarget(interactable);
            }
        }
    }
    
    void Update()
    {
        CheckInteractionRange();
    }
    
    void SetInteractionTarget(Interactable target)
    {
        currentTarget = target;
        isMovingToInteractable = true;
        
        // Move to the interactable object
        agent.SetDestination(target.transform.position);
        agent.stoppingDistance = stoppingDistance;
    }
    
    void CheckInteractionRange()
    {
        if (isMovingToInteractable && currentTarget != null)
        {
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                PerformInteraction();
                isMovingToInteractable = false;
            }
        }
    }
    
    void PerformInteraction()
    {
        if (currentTarget != null)
        {
            currentTarget.Interact();
            currentTarget = null;
        }
    }
}