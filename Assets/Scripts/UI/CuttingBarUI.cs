using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CuttingBarUI : MonoBehaviour
{
    [SerializeField]
    private GameObject hasGameObjectProgress;
    [SerializeField]
    private Image barImage;
    private IHasProgress hasProgress;
    private void Start()
    {
        hasProgress = hasGameObjectProgress.GetComponent<IHasProgress>();
        if(hasProgress == null) 
        {
            Debug.LogError("This Game Object does not have IHasProgress");
        }
        hasProgress.OnProgressChanged += HasProgress_OnProgressChanged;
        barImage.fillAmount = 0f;
        Hide();
    }

    private void HasProgress_OnProgressChanged(object sender, IHasProgress.OnProgressChangedEventArgs e)
    {
        barImage.fillAmount = e.NomralizedProgress;
        if(e.NomralizedProgress==0f||e.NomralizedProgress==1f)
        {
            Hide();
        }
        else
        {
            Show();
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
