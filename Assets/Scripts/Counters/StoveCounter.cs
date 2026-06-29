using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using static CuttingCounter;

public class StoveCounter : BaseCounter,IHasProgress
{
    public event EventHandler<IHasProgress.OnProgressChangedEventArgs> OnProgressChanged;

    public event EventHandler<OnStateChangedEventArgs> OnStateChanged;
    public class OnStateChangedEventArgs: EventArgs
        {
        public State state;
        }
    public enum State
    {
        Idle,Frying,Fried,Burned
    }
    [SerializeField]
    private FryingRecipeSO[] fryingRecipeSOArray;
    [SerializeField]
    private BurningRecipeSO[] burningRecipeSOArray;
    private float fryingTimer;
    private float burningTimer;
    private FryingRecipeSO fryingRecipeSO;
    private BurningRecipeSO burningRecipeSO;
    private State state;
    private void Start()
    {
        state = State.Idle;
    }
    private void Update()
    {
        if(HasKitchenObjects())
        {
            switch(state)
            {
                case State.Idle:
                    break; 
                case State.Frying:
                    fryingTimer += Time.deltaTime;
                    OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                    {
                        NomralizedProgress = fryingTimer / fryingRecipeSO.maxFryingTime
                    });
                    if (fryingTimer > fryingRecipeSO.maxFryingTime)
                    {
                        
                        GetKitchenObjects().SelfDestroy();
                        KitchenObjects.SpwanKitchenObject(this, fryingRecipeSO.output);
                        state = State.Fried;
                        burningTimer = 0;
                        burningRecipeSO=GetBurningRecipeSOWithInput(GetKitchenObjects().GetKitchenObjectSO());
                        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
                        {
                            state = state
                        }) ;
                    }
                    break;
                case State.Fried:
                    burningTimer += Time.deltaTime;
                    OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                    {
                        NomralizedProgress = burningTimer / burningRecipeSO.maxBurningTime
                    });
                    if (burningTimer > burningRecipeSO.maxBurningTime)
                    {

                        GetKitchenObjects().SelfDestroy();
                        KitchenObjects.SpwanKitchenObject(this, burningRecipeSO.output);
                        state = State.Burned;
                        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
                        {
                            state = state
                        });
                        OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                        {
                            NomralizedProgress = 0f
                        }) ;
                    }
                    break;
                case State.Burned:
                    break;
            }
           
        }
    }
    public override void Interact(Player player)

    {
        if (!HasKitchenObjects())
        {
            if (player.HasKitchenObjects())
            {
                if (HasRecipeWithInput(player.GetKitchenObjects().GetKitchenObjectSO()))
                {
                    player.GetKitchenObjects().SetKitchenObjectParent(this);
                    fryingRecipeSO = GetFryingRecipeSOWithInput(GetKitchenObjects().GetKitchenObjectSO());
                    state = State.Frying;
                    fryingTimer = 0;
                    OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
                    {
                        state = state
                    });
                    OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                    {
                        NomralizedProgress = fryingTimer / fryingRecipeSO.maxFryingTime
                    });

                }
            }
            else
            {

            }

        }
        else
        {


            if (player.HasKitchenObjects())
            {
                if (player.GetKitchenObjects().TryGetPlate(out PlateKitchenObject plateKitchenObject))
                {
                    if (plateKitchenObject.AddIngrediant(GetKitchenObjects().GetKitchenObjectSO()))
                    {
                        GetKitchenObjects().SelfDestroy();
                   
                        state = State.Idle;
                        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
                        {
                            state = state
                        });
                        OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                        {
                            NomralizedProgress = 0f
                        });
                    }
                }
            }
            else
            {
                GetKitchenObjects().SetKitchenObjectParent(player);
                state= State.Idle;
                OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
                {
                    state = state
                });
                OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                {
                    NomralizedProgress = 0f
                });
            }
        }
    }
    private KitchenObjectSO GetOutputForInput(KitchenObjectSO kitchenObjectSO)
    {
        FryingRecipeSO fryingRecipeSO = GetFryingRecipeSOWithInput(kitchenObjectSO);
        if (fryingRecipeSO != null)
        {
            return fryingRecipeSO.output;
        }
        else
        {
            return null;
        }

    }
    private bool HasRecipeWithInput(KitchenObjectSO kitchenObjectSO)
    {
        FryingRecipeSO fryingRecipeSO = GetFryingRecipeSOWithInput(kitchenObjectSO);
        return fryingRecipeSO != null;

    }
    private FryingRecipeSO GetFryingRecipeSOWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        foreach (FryingRecipeSO fryingRecipeSO in fryingRecipeSOArray)
        {
            if (fryingRecipeSO.input == inputKitchenObjectSO)
            {
                return fryingRecipeSO;
            }

        }
        return null;
    }
    private BurningRecipeSO GetBurningRecipeSOWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        foreach (BurningRecipeSO burningRecipeSO in burningRecipeSOArray)
        {
            if (burningRecipeSO.input == inputKitchenObjectSO)
            {
                return burningRecipeSO;
            }

        }
        return null;
    }
}
