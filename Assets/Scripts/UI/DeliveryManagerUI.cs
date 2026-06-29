using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class DeliveryManagerUI : MonoBehaviour
{
    [SerializeField]
    private Transform container;
    [SerializeField]
    private Transform recipeTemplate;
    private void Awake()
    {
        recipeTemplate.gameObject.SetActive(false); 
    }
    private void Start()
    {
        DeliveryManager.instance.OnRecipeSpawned += Delivery_OnRecipeSpawned;
        DeliveryManager.instance.OnRecipeCompleted += Delivery_OnRecipeCompleted;
        UpdateVisual();
    }

    private void Delivery_OnRecipeCompleted(object sender, System.EventArgs e)
    {
        UpdateVisual();
    }

    private void Delivery_OnRecipeSpawned(object sender, System.EventArgs e)
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        foreach(Transform child in container)
        {
            if (child == recipeTemplate)
                continue;
            Destroy(child.gameObject);
        }
        foreach(RecipeSO recipeSO in DeliveryManager.instance.GetWaitingRecipeSOList())
        {
            Transform recipeTransform = Instantiate(recipeTemplate, container);
            recipeTransform.gameObject.SetActive(true);
            recipeTransform.GetComponent<DeliveryManagerSingleUI>().SetRecipeSO(recipeSO);
        }
    }
}
