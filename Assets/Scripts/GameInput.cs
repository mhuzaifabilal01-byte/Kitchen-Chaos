using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public enum Binding
    {
        Move_UP,
        Move_Down,
        Move_Left,
        Move_Right,
        Interact,
        Interact_Alternate,
        Pause
    }
    public static GameInput instance { get; private set; }
    private PlayerControllerActions playercontrollerActions;
    public event EventHandler OnInteractAction;
    public event EventHandler OnInteractAlternateAction;
    public event EventHandler OnPauseAction;
    public event EventHandler OnBindingRebind;

    // Start is called before the first frame update
    void Awake()
    {
        instance = this;
        playercontrollerActions=new PlayerControllerActions();
        if(PlayerPrefs.HasKey("InputBindings"))
        {
            playercontrollerActions.LoadBindingOverridesFromJson(PlayerPrefs.GetString("InputBindings"));
        }
        playercontrollerActions.Player.Enable();
        playercontrollerActions.Player.Interact.performed += Interact_performed;
        playercontrollerActions.Player.InteractAlternate.performed += InteractAlternate_performed;
        playercontrollerActions.Player.Pause.performed += Pause_performed;
    }
    private void OnDestroy()
    {
        playercontrollerActions.Player.Interact.performed -= Interact_performed;
        playercontrollerActions.Player.InteractAlternate.performed -= InteractAlternate_performed;
        playercontrollerActions.Player.Pause.performed -= Pause_performed;

        playercontrollerActions.Dispose();
    }

    private void Pause_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnPauseAction?.Invoke(this,EventArgs.Empty);
    }

    private void InteractAlternate_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnInteractAlternateAction?.Invoke(this, EventArgs.Empty);
    }

    private void Interact_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnInteractAction?.Invoke(this, EventArgs.Empty);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public Vector2 GameInputNormalized()
    {
       
        Vector2 inputVector = playercontrollerActions.Player.Move.ReadValue<Vector2>();
        inputVector = inputVector.normalized;
        return inputVector;
    }
    public string GetBindingText(Binding binding)
    {
        switch(binding)
        {
            default:
            case Binding.Move_UP:
                return playercontrollerActions.Player.Move.bindings[1].ToDisplayString();

            case Binding.Move_Down:
                return playercontrollerActions.Player.Move.bindings[2].ToDisplayString();
            case Binding.Move_Left:
                return playercontrollerActions.Player.Move.bindings[3].ToDisplayString();
            case Binding.Move_Right:
                return playercontrollerActions.Player.Move.bindings[4].ToDisplayString();
            case Binding.Interact:
                return playercontrollerActions.Player.Interact.bindings[0].ToDisplayString();
            case Binding.Interact_Alternate:
                return playercontrollerActions.Player.InteractAlternate.bindings[0].ToDisplayString();
            case Binding.Pause:
                return playercontrollerActions.Player.Pause.bindings[0].ToDisplayString();

        }
    }
    public void RebindBinding(Binding binding,Action onActionRebound)
    {
        playercontrollerActions.Player.Disable();
        InputAction inputAction;
        int bindingIndex;
        switch(binding)
        {
            default:
            case Binding.Move_UP:
                inputAction = playercontrollerActions.Player.Move;
                bindingIndex = 1;
                break;
            case Binding.Move_Down:
                inputAction = playercontrollerActions.Player.Move;
                bindingIndex = 2;
                break;
            case Binding.Move_Left:
                inputAction = playercontrollerActions.Player.Move;
                bindingIndex = 3;
                break;
            case Binding.Move_Right:
                inputAction = playercontrollerActions.Player.Move;
                bindingIndex = 4;
                break;
            case Binding.Interact:
                inputAction = playercontrollerActions.Player.Interact;
                bindingIndex = 0;
                break;
            case Binding.Interact_Alternate:
                inputAction = playercontrollerActions.Player.InteractAlternate;
                bindingIndex = 0;
                break;
            case Binding.Pause:
                inputAction = playercontrollerActions.Player.Pause;
                bindingIndex = 0;
                break;
          
        }
       inputAction.PerformInteractiveRebinding(bindingIndex).OnComplete(callback =>
        {
            callback.Dispose();
            playercontrollerActions.Player.Enable();
            onActionRebound();
            PlayerPrefs.SetString("InputBindings",playercontrollerActions.SaveBindingOverridesAsJson());
            PlayerPrefs.Save();
            OnBindingRebind?.Invoke(this, EventArgs.Empty);

        }).Start();
    }
}
