using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase.Firestore;
using Firebase.Auth;
using System;
using ReadyPlayerMe.QuickStart;

public class FC_Modules : MonoBehaviour
{
    FirebaseFirestore db;
    FirebaseAuth auth;
    Dictionary<string, object> ModuleEntry;
    public ThirdPersonPlayerAirHeart TPA;
    public DialogueInsert DI;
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

    public void sendDialogue()
    {
        string date = DateTime.Now.ToString("yyyy-MM-dd");
        string time = DateTime.Now.ToString("HH:mm:ss");

        ModuleEntry = new Dictionary<string, object>
        {
            {"userID", userID},
            {"Agent", TPA.ResultsFieldActiveAgent.text},
            {"Participant", TPA.ResultsFieldActiveUser.text},
            {"date", date},
            {"time", time},
            {"Module", TPA.LevelName}
        };

        db.Collection("ModuleEntry").Document(userID).Collection(date).Document().SetAsync(ModuleEntry).ContinueWith(task =>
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

    public void sendTextInput()
    {
        string date = DateTime.Now.ToString("yyyy-MM-dd");
        string time = DateTime.Now.ToString("HH:mm:ss");

        ModuleEntry = new Dictionary<string, object>
        {
            {"userID", userID},
            {"Agent", TPA.ResultsFieldPassive.text},
            {"Participant", DI.textInsert.text},
            {"date", date},
            {"time", time},
            {"Module", TPA.LevelName}
        };

        db.Collection("ModuleEntry").Document(userID).Collection(date).Document().SetAsync(ModuleEntry).ContinueWith(task =>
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
