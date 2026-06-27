using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoginGUIcontrol : MonoBehaviour
{
    public static LoginGUIcontrol instance;

    //Screen object variables
    public GameObject loginUI;
    public GameObject registerUI;
    public GameObject TermsUI;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != null)
        {
            Debug.Log("Instance already exists, destroying object!");
            Destroy(this);
        }
    }

    void Start()
    {
        LoginScreen();
    }

    public void startLevel(string level)
    {
        SceneManager.LoadScene(level);
        Debug.Log("loading scene");
    }

    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    //Functions to change the login screen UI
    public void LoginScreen() //Back button
    {
        loginUI.SetActive(true);
        registerUI.SetActive(false);
        TermsUI.SetActive(false);
    }
    public void RegisterScreen() // Regester button
    {
        loginUI.SetActive(false);
        registerUI.SetActive(true);
        TermsUI.SetActive(false);
    }

    public void TermsScreen()
    {
        TermsUI.SetActive(true);
    }

    public void QuitUI()
    {
        TermsUI.SetActive(false);
    }

}
