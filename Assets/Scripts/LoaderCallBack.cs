using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class LoaderCallBack : MonoBehaviour
{

    private bool isFirstScene = true;
    private void Update()
    {
        if (isFirstScene)
        {
            isFirstScene = false;
            Loader.LoaderCallBack();
        }
    }
}
