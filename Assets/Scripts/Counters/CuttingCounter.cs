using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CuttingCounter : BaseCounter,IHasProgress
{
    public static event EventHandler OnAnyCut;
    public event EventHandler <IHasProgress.OnProgressChangedEventArgs> OnProgressChanged;
   new public static void ResetStaticData()
    {
        OnAnyCut = null;
    }
    
    public event EventHandler OnCut;
    [SerializeField]
    private CuttingRecipeSO[] cuttingRecipeSOArray;
    private int cuttingProgress;
    public override void Interact(Player player)
      
    {
        if (!HasKitchenObjects())
        {
            if (player.HasKitchenObjects())
            {
                if (HasRecipeWithInput(player.GetKitchenObjects().GetKitchenObjectSO()))
                {
                    player.GetKitchenObjects().SetKitchenObjectParent(this);
                    cuttingProgress = 0;
                    CuttingRecipeSO cuttingRecipeSO = GetCuttingRecipeSOWithInput(GetKitchenObjects().GetKitchenObjectSO());

                    OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                    {
                        NomralizedProgress = (float)cuttingProgress / cuttingRecipeSO.maxCuttingSlice
                    }) ;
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
                    }
                } 
            }
            else
            {
                GetKitchenObjects().SetKitchenObjectParent(player);
            }
        }
    }
    public override void InteractAlternate(Player player)
    {
        if (HasKitchenObjects()&& HasRecipeWithInput(GetKitchenObjects().GetKitchenObjectSO()))   
        {
            cuttingProgress++;
            OnCut?.Invoke(this,EventArgs.Empty);
            OnAnyCut?.Invoke(this, EventArgs.Empty);

            CuttingRecipeSO cuttingRecipeSO = GetCuttingRecipeSOWithInput(GetKitchenObjects().GetKitchenObjectSO());
            OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
            {
                NomralizedProgress = (float)cuttingProgress / cuttingRecipeSO.maxCuttingSlice
            });
            if (cuttingProgress >= cuttingRecipeSO.maxCuttingSlice)
            {
                KitchenObjectSO outputKitchenObjectSO = GetOutputForInput(GetKitchenObjects().GetKitchenObjectSO());
                GetKitchenObjects().SelfDestroy();
                KitchenObjects.SpwanKitchenObject(this, outputKitchenObjectSO);
            }
        }
    }
    private KitchenObjectSO GetOutputForInput(KitchenObjectSO kitchenObjectSO)
    {
        CuttingRecipeSO cuttingRecipeSO = GetCuttingRecipeSOWithInput(kitchenObjectSO);
        if (cuttingRecipeSO != null)
        {
            return cuttingRecipeSO.output;
        }
        else
        {
            return null;
        }
        
    }
    private bool HasRecipeWithInput(KitchenObjectSO kitchenObjectSO)
    {
        CuttingRecipeSO cuttingRecipeSO = GetCuttingRecipeSOWithInput(kitchenObjectSO);
        return cuttingRecipeSO != null;
        
    }
    private CuttingRecipeSO GetCuttingRecipeSOWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        foreach (CuttingRecipeSO cuttingRecipeSO in cuttingRecipeSOArray)
        {
            if (cuttingRecipeSO.input == inputKitchenObjectSO)
            {
                return cuttingRecipeSO;
            }

        }
        return null;
    }
}
