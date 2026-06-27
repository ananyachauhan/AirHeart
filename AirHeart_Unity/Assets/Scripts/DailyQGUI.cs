using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DailyQGUI : MonoBehaviour
{
    public DailyQInsert questionInsert;
    public GameObject WaitPanel;
    public GameObject[] QuestionPanels;

    // Start is called before the first frame update
    void Start()
    {
        CloseAllQs();
    }

    private void CloseAllQs()
    {
        QuestionPanels[0].SetActive(false);
        QuestionPanels[1].SetActive(false);
        QuestionPanels[2].SetActive(false);
        QuestionPanels[3].SetActive(false);
        QuestionPanels[4].SetActive(false);
        QuestionPanels[5].SetActive(false);
        QuestionPanels[6].SetActive(false);
        QuestionPanels[7].SetActive(false);
        WaitPanel.SetActive(false);
    }

    public void StartPanel(int num)
    {
        QuestionPanels[num].SetActive(true);
    }

    public void StopPanel(int num)
    {
        QuestionPanels[num].SetActive(false);
    }

    public void BackButton()
    {
        SceneManager.LoadScene("HomeScene");
    }

    public void insertDate()
    {
        questionInsert.insert_Date();
    }

    private void insertQ(string Qnum, string value)
    {
        questionInsert.update_Answer(Qnum, value);
    }

    public void updateQ1(string value)
    {
        insertQ(value, "Q1");
    }

    public void updateQ2(string value)
    {
        insertQ(value, "Q2");
    }

    public void updateQ3(string value)
    {
        insertQ(value, "Q3");
    }

    public void updateQ4(string value)
    {
        insertQ(value, "Q4");
    }

    public void updateQ5(string value)
    {
        insertQ(value, "Q5");
    }

    public void updateQ6(string value)
    {
        insertQ(value, "Q6");
    }

    public void updateQ7(string value)
    {
        insertQ(value, "Q7");
    }

    public void updateQ8(string value)
    {
        insertQ(value, "Q8");
    }

    public void finishButton()
    {
        StartCoroutine(SumTotal());
    }

    private IEnumerator SumTotal()
    {
        questionInsert.combine_Total();

        WaitPanel.SetActive(true);
        yield return new WaitUntil(() => questionInsert.Total != String.Empty);

        updateTotal(questionInsert.Total);
    }

    private void updateTotal(string value)
    {
        questionInsert.update_Total(value);
        SceneManager.LoadScene("MoodTracker");
    }
}
