using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HelpGUIControl : MonoBehaviour
{
    public GameObject[] PopUPs;

    [Header("Section 1 Components")]
    public GameObject[] Section_01_dropdown;

    [Header("Section 4 Components")]
    public GameObject[] Section_04_dropdown;
    public TMP_InputField[] Section_04_IF;

    [Header("Section 5 Components")]
    public GameObject[] Section_05_dropdown;
    public TMP_InputField[] Section_05_IF;

    // Start is called before the first frame update
    void Start()
    {
        StopAllMain();
        StopAllSec_01();
        StopSec_04(0);
        StopSec_05(0);
    }

    private void StopAllMain()
    {
        PopUPs[0].SetActive(false);
        PopUPs[1].SetActive(false);
        PopUPs[2].SetActive(false);
        PopUPs[3].SetActive(false);
        PopUPs[4].SetActive(false);
    }

    private void StopAllSec_01()
    {
       Section_01_dropdown[0].SetActive(false);
       Section_01_dropdown[1].SetActive(false);
       Section_01_dropdown[2].SetActive(false);
       Section_01_dropdown[3].SetActive(false);
       Section_01_dropdown[4].SetActive(false); 
    }

    public void BackButton()
    {
        SceneManager.LoadScene("HomeScene");
    }

    public void StartPopUp(int num)
    {
        PopUPs[num].SetActive(true);
    }

    public void StopPopUp(int num)
    {
        PopUPs[num].SetActive(false);
    }

    public void StartSec_01(int num)
    {
        Section_01_dropdown[num].SetActive(true);
    }

    public void StopSec_01(int num)
    {
        Section_01_dropdown[num].SetActive(false);
    }

    public void StartSec_04(int num)
    {
        Section_04_dropdown[num].SetActive(true);
    }

    public void StopSec_04(int num)
    {
        Section_04_dropdown[num].SetActive(false);
    }

    public void StartSec_05(int num)
    {
        Section_05_dropdown[num].SetActive(true);
    }

    public void StopSec_05(int num)
    {
        Section_05_dropdown[num].SetActive(false);
    }
}
