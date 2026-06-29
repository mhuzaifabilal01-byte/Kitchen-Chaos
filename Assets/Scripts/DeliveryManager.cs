using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryManager : MonoBehaviour
{
    public event EventHandler OnRecipeSpawned;
    public event EventHandler OnRecipeCompleted;
    public event EventHandler OnRecipeSuccess;
    public event EventHandler OnRecipeFailure;


    public static DeliveryManager instance { get; private set; }
    [SerializeField]
    private RecipeListSO recipeListSO;
    private List<RecipeSO> waitingrecipeSOList;
    private float spawnRecipeTimer;
    private float spawnRecipeTimerMax=4f;
    private int waitingRecipeMax = 4;
    private int successfullRecipeAmount;
    private void Awake()
    {
        instance = this;
        waitingrecipeSOList=new List<RecipeSO>();
    }
    private void Update()
    {
        spawnRecipeTimer -= Time.deltaTime;
        if(spawnRecipeTimer<=0)
        {
            spawnRecipeTimer = spawnRecipeTimerMax;
            if(KitchenGameManager.instance.IsGamePlaying() && waitingrecipeSOList.Count < waitingRecipeMax )
            {
                RecipeSO waitingRecipeSO = recipeListSO.Recipes[UnityEngine.Random.Range(0, recipeListSO.Recipes.Count)];
                waitingrecipeSOList.Add(waitingRecipeSO);
                OnRecipeSpawned?.Invoke(this, EventArgs.Empty);           
            }
        }
    }
    public void DeliverRecipe(PlateKitchenObject plateKitchenObject)
    {
        for(int i=0;i<waitingrecipeSOList.Count;i++)
        {
            RecipeSO waitingRecipeSO = waitingrecipeSOList[i];
            if(waitingRecipeSO.kitchenObjectSOList.Count==plateKitchenObject.GetKitchenObjectSOList().Count)
            {
                bool plateContentMatchesRecipe = true;
                foreach(KitchenObjectSO recipeKitchenObjectSO in waitingRecipeSO.kitchenObjectSOList)
                {
                    bool ingrediantFound = false;
                    foreach(KitchenObjectSO plateKitchenObjectSO in plateKitchenObject.GetKitchenObjectSOList())
                    {
                        if(plateKitchenObjectSO==recipeKitchenObjectSO)
                        {
                            ingrediantFound=true;
                            break;
                        }
                    }
                    if(!ingrediantFound)
                    {
                        plateContentMatchesRecipe=false;
                    }
                }
                if(plateContentMatchesRecipe)
                {
                    successfullRecipeAmount++;
                    waitingrecipeSOList.RemoveAt(i);
                    OnRecipeCompleted?.Invoke(this, EventArgs.Empty);
                    OnRecipeSuccess?.Invoke(this, EventArgs.Empty);

                    return;
                }
            }
        }
        OnRecipeFailure?.Invoke(this, EventArgs.Empty);

    }
    public List<RecipeSO> GetWaitingRecipeSOList()
    {
        return waitingrecipeSOList;
    }
    public int GetSuccessRecipeAmount()
    {
        return successfullRecipeAmount;
    }

}
