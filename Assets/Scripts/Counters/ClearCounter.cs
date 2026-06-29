using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearCounter : BaseCounter
{
    
    
    void Start()
    {
        
    }

    
   
    public override void Interact(Player player)
    {
        if (!HasKitchenObjects())
        {
            if (player.HasKitchenObjects())
            {
                player.GetKitchenObjects().SetKitchenObjectParent(this);
            }
            else
            {

            }

        }
        else
        {


            if (player.HasKitchenObjects())
            {
                if(player.GetKitchenObjects().TryGetPlate(out PlateKitchenObject plateKitchenObject))
                {
                    if (plateKitchenObject.AddIngrediant(GetKitchenObjects().GetKitchenObjectSO()))
                    {
                        GetKitchenObjects().SelfDestroy();
                    } 
                }
                else
                {
                    if(GetKitchenObjects().TryGetPlate(out  plateKitchenObject))
                    {
                        if(plateKitchenObject.AddIngrediant(player.GetKitchenObjects().GetKitchenObjectSO()))
                        {
                            player.GetKitchenObjects().SelfDestroy();
                        }
                    }
                }
            }
            else
            {
                GetKitchenObjects().SetKitchenObjectParent(player);
            }
        }
    }
   
}
