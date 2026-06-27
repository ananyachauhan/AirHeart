using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ExercisesGUI : MonoBehaviour
{
    public ActivityCheck ACscript;
    public Button[] ActivityButtons;
    public GameObject[] ActivityPanels;

    [Header("Activity 1 Components")]
    public TMP_InputField[] Activity_01;

    [Header("Activity 2 Components")]
    public TMP_InputField[] Activity_02;
    public GameObject Activity_02_panel;
    
    [Header("Activity 3 Components")]
    public TMP_InputField[] Activity_03;

    [Header("Activity 4 Components")]
    public TMP_InputField[] Activity_04;

    [Header("Activity 5 Components")]
    public TMP_InputField[] Activity_05;

    [Header("Activity 6 Components")]
    public TMP_InputField[] Activity_06;
    
    [Header("Activity 7 Components")]
    public TMP_InputField[] Activity_07;

    [Header("Activity 8 Components")]
    public TMP_InputField[] Activity_08;

    void Start()
    {
        CloseAllPanels();
    }

    // Update is called once per frame
    void Update()
    {
        if (ACscript.CheckComplete)
        {
            ACscript.CheckComplete = false;
            
            UpdateButtons();
        }
    }

    public void UpdateButtons()
    {
        if (ACscript.Level_01reader != "2")
        {
            ActivityButtons[0].interactable = false;
        }
        if (ACscript.Level_02reader != "2")
        {
            ActivityButtons[1].interactable = false;
        }
        if (ACscript.Level_03reader != "2")
        {
            ActivityButtons[2].interactable = false;
        }
        if (ACscript.Level_04reader != "2")
        {
            ActivityButtons[3].interactable = false;
        }
        if (ACscript.Level_05reader != "2")
        {
            ActivityButtons[4].interactable = false;
        }
        if (ACscript.Level_06reader != "2")
        {
            ActivityButtons[5].interactable = false;
        }
        if (ACscript.Level_07reader != "2")
        {
            ActivityButtons[6].interactable = false;
        }
        if (ACscript.Level_08reader != "2")
        {
            ActivityButtons[7].interactable = false;
        }        
    }

    public void CloseAllPanels()
    {
        ClosePanel(0);
        ClosePanel(1);
        ClosePanel(2);
        ClosePanel(3);
        ClosePanel(4);
        ClosePanel(5);
        ClosePanel(6);
        ClosePanel(7);
        Activity_02_panel.SetActive(false);
    }

    public void OpenPanel(int num)
    {
        ActivityPanels[num].SetActive(true);
    }

    public void ClosePanel(int num)
    {
        ActivityPanels[num].SetActive(false);
    }

    public void NextPanel()
    {
        Activity_02_panel.SetActive(true);
    }

    public void PrevPanel()
    {
        Activity_02_panel.SetActive(false);
    }

    public void BackButton()
    {
        SceneManager.LoadScene("HomeScene");
    }

    public void insertActivity01(int num)
    {
        ACscript.insert_activity(Activity_01[num].text, "1");
    }

    public void insertActivity02(int num)
    {
        ACscript.insert_activity(Activity_02[num].text, "2");
    }

    public void insertActivity03(int num)
    {
        ACscript.insert_activity(Activity_03[num].text, "");
    }

    public void insertActivity04(int num)
    {
        ACscript.insert_activity(Activity_04[num].text, "4");
    }

    public void insertActivity05(int num)
    {
        ACscript.insert_activity(Activity_05[num].text, "5");
    }

    public void insertActivity06(int num)
    {
        ACscript.insert_activity(Activity_06[num].text, "6");
    }

    public void insertActivity07(int num)
    {
        ACscript.insert_activity(Activity_07[num].text, "7");
    }

    public void insertActivity08(int num)
    {
        ACscript.insert_activity(Activity_08[num].text, "8");
    }

}
