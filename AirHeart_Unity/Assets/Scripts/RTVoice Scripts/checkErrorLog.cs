using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class checkErrorLog : MonoBehaviour 
{
    public Image PopUp;
    public Text error;
    public string errorText;

    void Start()
    {
        PopUp.gameObject.SetActive (false);
    }

    void OnEnable() {
        Application.logMessageReceived += HandleLog;
    }

    void OnDisable() {
        Application.logMessageReceived -= HandleLog;
    }

    void HandleLog(string logString, string stackTrace, LogType type) {
        
        if (type == LogType.Exception) {
            Debug.Log("Error");
            // error.text = error + "\n" + logString;
            error.text = errorText;
            PopUp.gameObject.SetActive (true);
            PopUp.transform.GetChild (0).GetComponent<Text> ().text = "Error: ";
            PopUp.transform.GetChild (1).GetComponent<Text> ().text = error.text;
        }   
    }

    public void Dismiss() {
        PopUp.gameObject.SetActive (false);
    }

}