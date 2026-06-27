using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase.Firestore;
using Firebase.Auth;
using System;

public class FC_Condition : MonoBehaviour
{
    FirebaseFirestore db;
    FirebaseAuth auth;
    Dictionary<string, object> ParticipantInfo;
    public SetCondition SC;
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

        ParticipantInfo = new Dictionary<string, object>
        {
            {"userID", userID},
            {"Condition", SC.ConditionTypeValue},
            {"pID", SC.pIDEntry.text},
            {"date", date},
            {"time", time}
        };

        db.Collection("ParticipantInfo").Document(userID).Collection(date).Document().SetAsync(ParticipantInfo).ContinueWith(task =>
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
