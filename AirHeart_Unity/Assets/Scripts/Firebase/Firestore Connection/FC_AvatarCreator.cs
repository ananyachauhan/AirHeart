using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase.Firestore;
using Firebase.Auth;
using System;

public class FC_AvatarCreator : MonoBehaviour
{
    FirebaseFirestore db;
    FirebaseAuth auth;
    Dictionary<string, object> AvatarCreator;
    public WriteURL WU;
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

        AvatarCreator = new Dictionary<string, object>
        {
            {"userID", userID},
            { "AgentName", WU.VH_NameIF.text},
            {"AgentVoiceGender", WU.VH_GenderIF},
            {"RPM_Url", WU.URLcontainer.text},
            {"date", date},
            {"time", time}
        };

        db.Collection("AvatarCreator").Document(userID).Collection(date).Document().SetAsync(AvatarCreator).ContinueWith(task =>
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
