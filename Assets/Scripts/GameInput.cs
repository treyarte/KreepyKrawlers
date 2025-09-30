using System;
using UnityEngine;
using UnityEngine.InputSystem;
public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }
    private InputSystem_Actions inputActions;
    public event EventHandler<InputAction.CallbackContext> OnPlayerInteractPress;

    private void Awake()
    {
        Instance = this;
        // inputActions = new InputSystem_Actions();
        // inputActions.Enable();
        // inputActions.Player.Interact.performed += OnPlayer_InteractionPerformed;
    }

    private void OnPlayer_InteractionPerformed(InputAction.CallbackContext obj)
    {
       
        OnPlayerInteractPress?.Invoke(this, obj);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    

    private void OnEnable()
    {
        if (inputActions == null)
            inputActions = new InputSystem_Actions();

        inputActions.Player.Enable();
        inputActions.Player.Interact.performed += OnPlayer_InteractionPerformed;
        inputActions.Player.Jump.performed += JumpOnperformed;
    }

    private void JumpOnperformed(InputAction.CallbackContext obj)
    {
        Debug.Log("Jump Performed");
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }
}
