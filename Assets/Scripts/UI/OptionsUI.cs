using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class OptionsUI : MonoBehaviour
{
    public static OptionsUI instance { get; private set; }
    [SerializeField]
    private Button soundButton;
    [SerializeField]
    private Button musicButton;
    [SerializeField]
    private Button closeButton;
    [SerializeField]
    private Button moveUPButton; 
    [SerializeField]
    private Button moveDownButton; 
    [SerializeField]
    private Button moveRightButton; 
    [SerializeField]
    private Button moveLeftButton; 
    [SerializeField]
    private Button interactButton; 
    [SerializeField]
    private Button interactAlternateButton; 
    [SerializeField]
    private Button pauseButton;
    [SerializeField]
    private TextMeshProUGUI soundText;
    [SerializeField]
    private TextMeshProUGUI musicText;
    [SerializeField]
    private TextMeshProUGUI moveUP;
    [SerializeField]
    private TextMeshProUGUI moveDown;
    [SerializeField]
    private TextMeshProUGUI moveLeft; 
    [SerializeField]
    private TextMeshProUGUI moveRight;
    [SerializeField]
    private TextMeshProUGUI Interact;
    [SerializeField]
    private TextMeshProUGUI interactAlternate; 
    [SerializeField]
    private TextMeshProUGUI pause;
    [SerializeField]
    private Transform pressAKeyToRebind;

    private Action onCloseButtonAction;
    private void Awake()
    {
        instance = this;
        soundButton.onClick.AddListener(() =>
        {
            SoundManager.instance.ChangeVolume();
            UpdateVisual();

        });
        musicButton.onClick.AddListener(() =>
        {
            MusicManager.instance.ChangeVolume();
            UpdateVisual();
        });
        closeButton.onClick.AddListener(() =>
        {
            Hide();
            onCloseButtonAction();
        });
        moveUPButton.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Binding.Move_UP);
        });
        moveDownButton.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Binding.Move_Down);
        });
        moveLeftButton.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Binding.Move_Left);
        }); 
        moveRightButton.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Binding.Move_Right);
        }); 
        interactButton.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Binding.Interact);
        }); 
        interactAlternateButton.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Binding.Interact_Alternate);
        }); 
        pauseButton.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Binding.Pause);
        });

    }
    private void Start()
    {
        KitchenGameManager.instance.OnGameUnPaused += KitchenGameObject_OnGameUnPaused;
        UpdateVisual();
        Hide();
        HidePressKeyToRebind();
    }

    private void KitchenGameObject_OnGameUnPaused(object sender, System.EventArgs e)
    {
        Hide();
    }

    private void UpdateVisual()
    {
        soundText.text = "Sound Effect: " + Mathf.Round(SoundManager.instance.GetVolume() * 10);
        musicText.text= "Music: " + Mathf.Round(MusicManager.instance.GetVolume() * 10);
        moveUP.text = GameInput.instance.GetBindingText(GameInput.Binding.Move_UP);
        moveDown.text = GameInput.instance.GetBindingText(GameInput.Binding.Move_Down);
        moveLeft.text = GameInput.instance.GetBindingText(GameInput.Binding.Move_Left);
        moveRight.text = GameInput.instance.GetBindingText(GameInput.Binding.Move_Right);
        Interact.text = GameInput.instance.GetBindingText(GameInput.Binding.Interact);
        interactAlternate.text = GameInput.instance.GetBindingText(GameInput.Binding.Interact_Alternate);
        pause.text = GameInput.instance.GetBindingText(GameInput.Binding.Pause);

    }
    public void Show(Action onCloseButtonAction)
        
    {
        this.onCloseButtonAction= onCloseButtonAction;
        gameObject.SetActive(true);
        soundButton.Select();
    }
    private void Hide()
    {
        gameObject.SetActive(false);
    }
    private void HidePressKeyToRebind()
    {
      pressAKeyToRebind.gameObject.SetActive(false);
    }
    private void ShowPressKeyToRebind()
    {
        pressAKeyToRebind.gameObject.SetActive(true);
    }
    private void RebindBinding(GameInput.Binding binding)
    {
      
        ShowPressKeyToRebind();
        GameInput.instance.RebindBinding(binding,()=>
        {
            HidePressKeyToRebind();
            UpdateVisual();
            });
    }
}
