using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GUIcontrol : MonoBehaviour
{

    public GameObject UI;
    private bool UIquit = false;
    private bool UIstart = false;

    void Start()
    {
        UI.SetActive(false);
        Debug.Log("UI is off");
    }

    void Update()
    {
        if (UIquit)
        {
            UIquit = false;

            UI.SetActive(false);
            Debug.Log("quitting UI menu");
        }

        if (UIstart)
        {
            UIstart = false;

            UI.SetActive(true);
            Debug.Log("opening UI menu");
        }
    }
    
    public void startLevel(string level)
    {
        SceneManager.LoadScene(level);
        Debug.Log("loading scene");
    }

    public void exitApp()
    {
        Application.Quit();
        Debug.Log("Quitting the App");
    }

    public void quitUI()
    {
        UIquit = true;
    }

    public void startUI()
    {
        UIstart = true;
    }

    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
}
