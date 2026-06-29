using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class PlatesIconUI : MonoBehaviour
{
    [SerializeField]
    private PlateKitchenObject plateKitchenObject;
    [SerializeField]
    private Transform iconTemplate;
    private void Awake()
    {
        iconTemplate.gameObject.SetActive(false);
    }
    private void Start()
    {
        plateKitchenObject.OnAddedIngrediants += PlateKitchenObject_OnAddedIngrediants;
    }

    private void PlateKitchenObject_OnAddedIngrediants(object sender, PlateKitchenObject.OnAddedIngrediantsEventArgs e)
    {
        UpdateVisual();
    }
    private void UpdateVisual()
    {
        foreach(Transform child in transform)
        {
            if(child==iconTemplate) 
            {
                continue;
            }
            Destroy(child.gameObject);
        }
        foreach(KitchenObjectSO kitchenObjectSO in plateKitchenObject.GetKitchenObjectSOList())
        {
            Transform icontransform = Instantiate(iconTemplate, transform);
            icontransform.gameObject.SetActive(true);
            icontransform.GetComponent<PlateIconSingleUI>().SetKitchenObjectSO(kitchenObjectSO);
        }
    }
}
