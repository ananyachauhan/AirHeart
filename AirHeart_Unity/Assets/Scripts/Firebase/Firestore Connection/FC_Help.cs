using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase.Firestore;
using Firebase.Auth;
using System;

public class FC_Help : MonoBehaviour
{
    FirebaseFirestore db;
    FirebaseAuth auth;
    Dictionary<string, object> ErrorReport;
    Dictionary<string, object> ContactReport;
    public HelpGUIControl HQ;
    private string userID;

    // Start is called before the first frame update
    void Start()
    {
        db = FirebaseFirestore.DefaultInstance;
        auth = FirebaseAuth.DefaultInstance;
        FirebaseUser user = auth.CurrentUser;
        if (user != null)
        {
            userID = user.UserId;
        }
    }

    public void sendReport()
    {
        string date = DateTime.Now.ToString("yyyy-MM-dd");
        string time = DateTime.Now.ToString("HH:mm:ss");

        ErrorReport = new Dictionary<string, object>
        {
            {"userID", userID},
            { "Name", HQ.Section_04_IF[0].text},
            { "Email", HQ.Section_04_IF[1].text},
            { "Topic", HQ.Section_04_IF[2].text},
            { "Message", HQ.Section_04_IF[3].text},
            {"date", date},
            {"time", time}
        };

        db.Collection("ErrorReport").Document(userID).Collection(date).Document().SetAsync(ErrorReport).ContinueWith(task =>
        {
            if (task.IsCompleted)
            {
                Debug.Log("added to db");
            }
            else
            {
                Debug.Log("not added to db");
            }
        });
    }

    public void sendContact()
    {
        string date = DateTime.Now.ToString("yyyy-MM-dd");
        string time = DateTime.Now.ToString("HH:mm:ss");

        ContactReport = new Dictionary<string, object>
        {
            {"userID", userID},
            { "Name", HQ.Section_05_IF[0].text},
            { "Email", HQ.Section_05_IF[1].text},
            { "Topic", HQ.Section_05_IF[2].text},
            { "Message", HQ.Section_05_IF[3].text},
            {"date", date},
            {"time", time}
        };

        db.Collection("ContactReport").Document(userID).Collection(date).Document().SetAsync(ContactReport).ContinueWith(task =>
        {
            if (task.IsCompleted)
            {
                Debug.Log("added to db");
            }
            else
            {
                Debug.Log("not added to db");
            }
        });
    }
}
