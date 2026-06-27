using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MoodTrackerGUI : MonoBehaviour
{
    public DailyQInsert checkLevel;
    public TMP_Text MoodTrackerText;
    public string PosText, NeutralText, NegText, FirstText;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    void Update()
    {
        if (checkLevel.GotTotal)
        {
            checkLevel.GotTotal = false;

            SetText();
        }

        if (checkLevel.DBReady)
        {
            checkLevel.DBReady = false;

            checkLevel.read_CurrentTotal();

        }
    }

    public void BackButton()
    {
        SceneManager.LoadScene("HomeScene");
    }

    public void JournalButton()
    {
        SceneManager.LoadScene("Journal-1");
    }

    public void SetText()
    {
        if (checkLevel.TotalInt > checkLevel.LastTotalInt)
        {
            MoodTrackerText.text = NegText;
        }

        else if (checkLevel.TotalInt < checkLevel.LastTotalInt)
        {
            MoodTrackerText.text = PosText;
        }

        else if (checkLevel.TotalInt == checkLevel.LastTotalInt)
        {
            MoodTrackerText.text = NeutralText;
        }

        else
        {
            MoodTrackerText.text = FirstText;
        }
    }
}
