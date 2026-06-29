using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateKitchenObject : KitchenObjects
{
    public event EventHandler<OnAddedIngrediantsEventArgs> OnAddedIngrediants;
    public class OnAddedIngrediantsEventArgs: EventArgs
    {
        public KitchenObjectSO kitchenObjectSO;
    }
    [SerializeField]
    private List<KitchenObjectSO> validKitchenObjectSOList;
    private List<KitchenObjectSO> kitchenObjectSOList;
    private void Awake()
    {
        kitchenObjectSOList=new List<KitchenObjectSO>();
    }
    public bool AddIngrediant(KitchenObjectSO kitchenObjectSO)
    {
        if(!validKitchenObjectSOList.Contains(kitchenObjectSO)) 
        {
            return false; 
        }
        if (kitchenObjectSOList.Contains(kitchenObjectSO))
        {
            return false;
        }
        else
        {
            kitchenObjectSOList.Add(kitchenObjectSO);
            OnAddedIngrediants?.Invoke(this, new OnAddedIngrediantsEventArgs
            {
                kitchenObjectSO = kitchenObjectSO
            }) ;
            return true;
        }
    }
    public List<KitchenObjectSO> GetKitchenObjectSOList()
    {
        return kitchenObjectSOList; 
    }
}
