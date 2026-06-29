using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryCounter : BaseCounter
{
    public static DeliveryCounter instance {  get ; private set; }
    private void Awake()
    {
        instance = this; 
    }
    public override void Interact(Player player)
    {
        if(player.HasKitchenObjects())
        {
            if(player.GetKitchenObjects().TryGetPlate(out PlateKitchenObject plateKitchenObject)) 
            {
                DeliveryManager.instance.DeliverRecipe(plateKitchenObject); 
                player.GetKitchenObjects().SelfDestroy();

            }
        }
    }
}
