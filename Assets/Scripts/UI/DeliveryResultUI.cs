using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeliveryResultUI : MonoBehaviour
{
    private Animator animator;
    [SerializeField]
    private Image backgroundImage;
    [SerializeField]
    private Image iconImage;
    [SerializeField]
    private TextMeshProUGUI messageText;
    [SerializeField]
    private Color successColor;
    [SerializeField]
    private Color failedColor;
    [SerializeField]
    private Sprite successSprite;
    [SerializeField]
    private Sprite failedSprite;
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void Start()
    {
        DeliveryManager.instance.OnRecipeSuccess += DeliveryManager_OnRecipeSuccess;
        DeliveryManager.instance.OnRecipeFailure += GameManager_OnRecipeFailure;
        gameObject.SetActive(false);
    }

    private void GameManager_OnRecipeFailure(object sender, System.EventArgs e)
    {
        gameObject.SetActive(true);
        animator.SetTrigger("PopUP");
        backgroundImage.color = failedColor;
        iconImage.sprite = failedSprite;
        messageText.text = "DELIVERY\nFAILED";
    }

    private void DeliveryManager_OnRecipeSuccess(object sender, System.EventArgs e)
    {
        gameObject.SetActive(true);
        animator.SetTrigger("PopUP");
        backgroundImage.color = successColor;
        iconImage.sprite = successSprite;
        messageText.text = "DELIVERY\nSUCCESS";
    }
}
