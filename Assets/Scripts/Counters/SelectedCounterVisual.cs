using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectedCounterVisual : MonoBehaviour
{
    [SerializeField]
    private BaseCounter baseCounter;
    [SerializeField]
    private GameObject[] visualGameObject;
    // Start is called before the first frame update
    void Start()
    {
        Player.Instance.OnSelectedEventCounterChanged += Player_OnSelectedEventCounterChanged;
    }

    private void Player_OnSelectedEventCounterChanged(object sender, Player.OnSelectedEventCounterChangedEventArgs e)
    {
        if (e.SelectedCounter == baseCounter)
        {
            for (int i = 0; i < visualGameObject.Length; i++)
            {
                visualGameObject[i].SetActive(true);
            }
        }
        else
        {
            for (int i = 0; i < visualGameObject.Length; ++i) {
                visualGameObject[i].SetActive(false); 
            }
        }
    }

}
