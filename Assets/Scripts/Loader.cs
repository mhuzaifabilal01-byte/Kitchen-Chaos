using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Loader : MonoBehaviour
{
    
    public static void Load()
    {
        SceneManager.LoadScene("Loading Scene");
       
    }
    public static void LoaderCallBack()
    {
        SceneManager.LoadScene("Kitchen Chaos");
    }
    public static void LoadMainMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
