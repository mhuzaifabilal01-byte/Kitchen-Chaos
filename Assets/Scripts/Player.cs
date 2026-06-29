using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour,IKitchenObjectParent
{
    public event EventHandler OnPickedSomething;
    public static Player Instance { get; private set; }
    public event EventHandler<OnSelectedEventCounterChangedEventArgs> OnSelectedEventCounterChanged;
    public class OnSelectedEventCounterChangedEventArgs : EventArgs
    {
        public BaseCounter SelectedCounter;
    }
    private float _speed=7;
    private bool iswalking;
    [SerializeField]
    private GameInput _gameInput;
    private Vector3 InteractDirection;
    public LayerMask counterLayerMask;
    private BaseCounter SelectedCounter;
    [SerializeField]
    private Transform kitchenObjectHoldPoint;
    private KitchenObjects kitchenObjects;
    private void Awake()
    {
        if(Instance!=null)
        {
            Debug.LogError("There is more than one player instance");
        }
        Instance = this;
    }

    void Start()
    {
        _gameInput.OnInteractAction += _gameInput_OnInteractAction;
        _gameInput.OnInteractAlternateAction += _gameInput_OnInteractAlternateAction;
    }

    private void _gameInput_OnInteractAlternateAction(object sender, EventArgs e)
    {
        if (!KitchenGameManager.instance.IsGamePlaying())
        {
            return;
        }

        if (SelectedCounter != null)
        {
            SelectedCounter.InteractAlternate(this);
        }

    }

    private void _gameInput_OnInteractAction(object sender, System.EventArgs e)
    {
        if (!KitchenGameManager.instance.IsGamePlaying())
            return;
        if(SelectedCounter!= null)
        {
            SelectedCounter.Interact(this);
        }
       
    }

    // Update is called once per frame
    void Update()
    {
       HandleMovement();
       HandleInteraction();
    }
    void HandleInteraction()
    {
        Vector2 inputVector = _gameInput.GameInputNormalized();
        Vector3 InputDirection = new Vector3(inputVector.x, 0, inputVector.y).normalized;
        if (InputDirection != Vector3.zero)
        {
            InteractDirection = InputDirection;
        }
        float interactDistance = 2f;
        if (Physics.Raycast(transform.position, InteractDirection, out RaycastHit raycasthit, interactDistance, counterLayerMask))
        {
            if (raycasthit.transform.TryGetComponent(out BaseCounter baseCounter))
            {
                if(baseCounter!=SelectedCounter)
                {
                    OnSelectedCounter ( baseCounter);
                 
                    
                }
                else
                {
                    OnSelectedCounter ( null);
                   
                }
            }
            else
            {
                OnSelectedCounter(null);
                
            }
            
        }
    }
    void HandleMovement()
    {
        Vector2 inputVector = _gameInput.GameInputNormalized();
        Vector3 InputDirection = new Vector3(inputVector.x, 0, inputVector.y).normalized;
        float moveDistance = _speed * Time.deltaTime;
        float playerRadius = 0.7f;
        float playerHeight = 2f;
        bool CanMove = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight, playerRadius, InputDirection, moveDistance);
        if (!CanMove)
        {
            Vector3 MoveDirX = new Vector3(InputDirection.x, 0, 0);
            CanMove = InputDirection.x != 0 &&!Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight, playerRadius, MoveDirX, moveDistance);
            if (CanMove)
            {
                InputDirection = MoveDirX;
            }
            else
            {
                Vector3 MoveDirZ = new Vector3(0, 0, InputDirection.z).normalized;
                CanMove =InputDirection.z != 0 && !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight, playerRadius, MoveDirZ, moveDistance);
                if (CanMove)
                {
                    InputDirection = MoveDirZ;
                }
            }

        }
        if (CanMove)
        {

            transform.position += InputDirection * moveDistance;
        }

        iswalking = InputDirection != Vector3.zero;

        transform.forward = Vector3.Slerp(transform.forward, InputDirection, Time.deltaTime * _speed);

    }
    public bool IsWalking()
    {
        return iswalking;
    }
    private void OnSelectedCounter(BaseCounter selectedCounter)
    {
        this.SelectedCounter = selectedCounter;
        OnSelectedEventCounterChanged?.Invoke(this, new OnSelectedEventCounterChangedEventArgs
        {
            SelectedCounter = SelectedCounter
        });
    }

    public Transform GetKitchenObjectFollowTransform()
    {
        return kitchenObjectHoldPoint;
    }
    public void SetKitchenObjects(KitchenObjects kitchenObjects)
    {
        this.kitchenObjects = kitchenObjects;
        if(kitchenObjects != null)
        {
            OnPickedSomething?.Invoke(this, EventArgs.Empty);
        }
    }
    public KitchenObjects GetKitchenObjects()
    {
        return kitchenObjects;
    }
    public void ClearKitchenObjects()
    {
        kitchenObjects = null;
    }
    public bool HasKitchenObjects()
    {
        return (kitchenObjects != null);
    }
}
