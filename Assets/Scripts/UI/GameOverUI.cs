using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI numberofRecipesDelivered;
    private void Start()
    {
        KitchenGameManager.instance.OnStateChanged += Game_OnStateChanged;
        Hide();
    }


    private void Game_OnStateChanged(object sender, System.EventArgs e)
    {
        if (KitchenGameManager.instance.IsGameOver())
        {
            Show();
        }
        else
        {
            Hide();
        }
    }
    private void Update()
    {
       numberofRecipesDelivered.text =DeliveryManager.instance.GetSuccessRecipeAmount().ToString();
    }
    private void Show()
    {
        gameObject.SetActive(true);
    }
    private void Hide()
    {
        gameObject.SetActive(false);

    }
}
