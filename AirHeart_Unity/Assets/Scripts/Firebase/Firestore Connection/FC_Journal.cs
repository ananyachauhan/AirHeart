using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase.Firestore;
using Firebase.Auth;
using System;

public class FC_Journal : MonoBehaviour
{
    FirebaseFirestore db;
    FirebaseAuth auth;
    Dictionary<string, object> JournalEntry;
    public journal J;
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

    public void sendJournal()
    {
        string date = DateTime.Now.ToString("yyyy-MM-dd");
        string time = DateTime.Now.ToString("HH:mm:ss");

        JournalEntry = new Dictionary<string, object>
        {
            {"userID", userID},
            { "JournalEntry", J.JournalEntry.text},
            {"date", date},
            {"time", time}
        };

        db.Collection("JournalEntry").Document(userID).Collection(date).Document().SetAsync(JournalEntry).ContinueWith(task =>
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
