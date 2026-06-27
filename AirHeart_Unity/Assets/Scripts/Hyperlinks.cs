using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Hyperlinks : MonoBehaviour
{
    public void OpenLink(string link)
    {
        Application.OpenURL(link);
    }

    public void startLevel(string level)
    {
        SceneManager.LoadScene(level);
        Debug.Log("loading scene");
    } 
}
