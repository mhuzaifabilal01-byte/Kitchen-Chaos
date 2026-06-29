using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateCompleteVisual : MonoBehaviour
{
    [Serializable]
    public struct KitchenObjectSO_GameObject
    {
        public KitchenObjectSO kitchenObjectSO;
        public GameObject gameObject;
    }
    [SerializeField]
    private List<KitchenObjectSO_GameObject> kitchenObjectSOGameObjectList;
    [SerializeField]
    private PlateKitchenObject platekitchenObject;
    private void Start()
    {
        platekitchenObject.OnAddedIngrediants += PlatekitchenObject_OnAddedIngrediants;
        foreach (KitchenObjectSO_GameObject kitchenObjectSOGameObject in kitchenObjectSOGameObjectList)
        {
            
                kitchenObjectSOGameObject.gameObject.SetActive(false);
            
        }
    }

    private void PlatekitchenObject_OnAddedIngrediants(object sender, PlateKitchenObject.OnAddedIngrediantsEventArgs e)
    {
        foreach(KitchenObjectSO_GameObject kitchenObjectSOGameObject in kitchenObjectSOGameObjectList)
        {
            if(kitchenObjectSOGameObject.kitchenObjectSO==e.kitchenObjectSO)
            {
                kitchenObjectSOGameObject.gameObject.SetActive(true);
            }
        }

    }
}
