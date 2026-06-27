using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Complex_GUI_Control : MonoBehaviour
{
    public GameObject[] UI;
    public GameObject[] PopUP;
    
    [Header("Panel 1 Components")]
    public GameObject[] Panel_01_Unlocked;
    public TMP_Text[] Panel_01_Banner_Text;
    public GameObject[] Panel_01_Balloon;
    
    [Header("Panel 2 Components")]
    public GameObject[] Panel_02_Unlocked;
    public TMP_Text[] Panel_02_Banner_Text;
    public GameObject[] Panel_02_Balloon;
    
    [Header("Panel 3 Components")]
    public GameObject[] Panel_03_Unlocked;
    public TMP_Text[] Panel_03_Banner_Text;
    public GameObject[] Panel_03_Balloon;

    // Start is called before the first frame update
    void Start()
    {
        startNextPanel(0, 1, 2);
        stopAllPopUps(0, 1, 2);
    }

    public void startGUI(int UInum)
    {
        UI[UInum].SetActive(true);
    }

    public void stopGUI(int UInum)
    {
        UI[UInum].SetActive(false);
    }

    public void startNextPanel(int UInum01, int UInum02, int UInum03)
    {
        UI[UInum01].SetActive(true);
        UI[UInum02].SetActive(false);
        UI[UInum03].SetActive(false);
    }

    public void Panel01button()
    {
        startNextPanel(0, 1, 2);
    }

    public void Panel02button()
    {
        startNextPanel(1, 0, 2);
    }

    public void Panel03button()
    {
        startNextPanel(2, 1, 0);
    }

    public void startPopUp(int Pnum)
    {
        PopUP[Pnum].SetActive(true);
    }

    public void stopPopUp(int Pnum)
    {
        PopUP[Pnum].SetActive(false);
    }

    public void stopAllPopUps(int Pnum01, int Pnum02, int Pnum03)
    {
        PopUP[Pnum01].SetActive(false);
        PopUP[Pnum02].SetActive(false);
        PopUP[Pnum03].SetActive(false);
    }

    public void setText1(string textReplacement, int textNum)
    {
        Panel_01_Banner_Text[textNum].text = textReplacement;
    }

    public void setText2(string textReplacement, int textNum)
    {
        Panel_02_Banner_Text[textNum].text = textReplacement;
    }

    public void setText3(string textReplacement, int textNum)
    {
        Panel_03_Banner_Text[textNum].text = textReplacement;
    }

    public void startLevel(string level)
    {
        SceneManager.LoadScene(level);
        Debug.Log("loading scene");
    }

}
