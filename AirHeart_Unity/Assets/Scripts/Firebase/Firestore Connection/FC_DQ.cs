using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase.Firestore;
using Firebase.Auth;
using System;

public class FC_DQ : MonoBehaviour
{
    FirebaseFirestore db;
    FirebaseAuth auth;
    Dictionary<string, object> DQEntry;
    public DailyQInsert DQ;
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

    public void sendData()
    {
        string date = DateTime.Now.ToString("yyyy-MM-dd");
        string time = DateTime.Now.ToString("HH:mm:ss");

        DQEntry = new Dictionary<string, object>
        {
            {"userID", userID},
            { "Total", DQ.Total},
            { "Q1", DQ.A1},
            { "Q2", DQ.A2},
            { "Q3", DQ.A3},
            { "Q4", DQ.A4},
            { "Q5", DQ.A5},
            { "Q6", DQ.A6},
            { "Q7", DQ.A7},
            { "Q8", DQ.A8},
            {"date", date},
            {"time", time}
        };

        db.Collection("DailyQuestEntry").Document(userID).Collection(date).Document().SetAsync(DQEntry).ContinueWith(task =>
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
