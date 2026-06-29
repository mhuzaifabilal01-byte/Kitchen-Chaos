using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;

public class GameStartCountDownUI : MonoBehaviour
{
    private Animator animator;
    [SerializeField]
    private TextMeshProUGUI countdownText;
    private int previousCountDownNumber;
    private void Start()
    {
        animator = GetComponent<Animator>();
        KitchenGameManager.instance.OnStateChanged += Game_OnStateChanged;
        Hide();
    }
   

    private void Game_OnStateChanged(object sender, System.EventArgs e)
    {
        if(KitchenGameManager.instance.IsCountDownToStartActive())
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
        int countDownNumber = Mathf.CeilToInt(KitchenGameManager.instance.GetCountDownToStartTimer());
        countdownText.text= countDownNumber.ToString();
        if(previousCountDownNumber!=countDownNumber)
        {
            previousCountDownNumber=countDownNumber;
            animator.SetTrigger("Number PopUP");
            SoundManager.instance.PlayCountDownSound();
        }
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

