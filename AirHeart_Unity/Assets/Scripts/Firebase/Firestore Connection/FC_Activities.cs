using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase.Firestore;
using Firebase.Auth;
using System;

public class FC_Activities : MonoBehaviour
{
    FirebaseFirestore db;
    FirebaseAuth auth;
    Dictionary<string, object> ActivityResponse;
    public ExercisesGUI EG;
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

    public void sendPanel_01()
    {
        string ActivityNum = "1";
        string date = DateTime.Now.ToString("yyyy-MM-dd");
        string time = DateTime.Now.ToString("HH:mm:ss");

        ActivityResponse = new Dictionary<string, object>
        {
            {"userID", userID},
            {"ActivityNumber", ActivityNum},
            {"A1", EG.Activity_01[0].text},
            {"A2", EG.Activity_01[1].text},
            {"date", date},
            {"time", time}
        };

        db.Collection("ActivityResponse").Document(userID).Collection(date).Document().SetAsync(ActivityResponse).ContinueWith(task =>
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

    public void sendPanel_02()
    {
        string ActivityNum = "2";
        string date = DateTime.Now.ToString("yyyy-MM-dd");
        string time = DateTime.Now.ToString("HH:mm:ss");

        ActivityResponse = new Dictionary<string, object>
        {
            {"userID", userID},
            {"ActivityNumber", ActivityNum},
            {"A1", EG.Activity_02[0].text},
            {"A2", EG.Activity_02[1].text},
            {"A3", EG.Activity_02[2].text},
            {"A4", EG.Activity_02[3].text},
            {"date", date},
            {"time", time}
        };

        db.Collection("ActivityResponse").Document(userID).Collection(date).Document().SetAsync(ActivityResponse).ContinueWith(task =>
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

    public void sendPanel_03()
    {
        string ActivityNum = "3";
        string date = DateTime.Now.ToString("yyyy-MM-dd");
        string time = DateTime.Now.ToString("HH:mm:ss");

        ActivityResponse = new Dictionary<string, object>
        {
            {"userID", userID},
            {"ActivityNumber", ActivityNum},
            {"A1", EG.Activity_03[0].text},
            {"A2", EG.Activity_03[1].text},
            {"A3", EG.Activity_03[2].text},
            {"A4", EG.Activity_03[3].text},
            {"date", date},
            {"time", time}
        };

        db.Collection("ActivityResponse").Document(userID).Collection(date).Document().SetAsync(ActivityResponse).ContinueWith(task =>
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

    public void sendPanel_04()
    {
        string ActivityNum = "4";
        string date = DateTime.Now.ToString("yyyy-MM-dd");
        string time = DateTime.Now.ToString("HH:mm:ss");

        ActivityResponse = new Dictionary<string, object>
        {
            {"userID", userID},
            {"ActivityNumber", ActivityNum},
            {"A1", EG.Activity_04[0].text},
            {"A2", EG.Activity_04[1].text},
            {"A3", EG.Activity_04[2].text},
            {"A4", EG.Activity_04[3].text},
            {"A5", EG.Activity_04[4].text},
            {"date", date},
            {"time", time}
        };

        db.Collection("ActivityResponse").Document(userID).Collection(date).Document().SetAsync(ActivityResponse).ContinueWith(task =>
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

    public void sendPanel_05()
    {
        string ActivityNum = "5";
        string date = DateTime.Now.ToString("yyyy-MM-dd");
        string time = DateTime.Now.ToString("HH:mm:ss");

        ActivityResponse = new Dictionary<string, object>
        {
            {"userID", userID},
            {"ActivityNumber", ActivityNum},
            {"A1", EG.Activity_05[0].text},
            {"A2", EG.Activity_05[1].text},
            {"A3", EG.Activity_05[2].text},
            {"A4", EG.Activity_05[3].text},
            {"date", date},
            {"time", time}
        };

        db.Collection("ActivityResponse").Document(userID).Collection(date).Document().SetAsync(ActivityResponse).ContinueWith(task =>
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

    public void sendPanel_06()
    {
        string ActivityNum = "6";
        string date = DateTime.Now.ToString("yyyy-MM-dd");
        string time = DateTime.Now.ToString("HH:mm:ss");

        ActivityResponse = new Dictionary<string, object>
        {
            {"userID", userID},
            {"ActivityNumber", ActivityNum},
            {"A1", EG.Activity_05[0].text},
            {"date", date},
            {"time", time}
        };

        db.Collection("ActivityResponse").Document(userID).Collection(date).Document().SetAsync(ActivityResponse).ContinueWith(task =>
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

    public void sendPanel_07()
    {
        string ActivityNum = "7";
        string date = DateTime.Now.ToString("yyyy-MM-dd");
        string time = DateTime.Now.ToString("HH:mm:ss");

        ActivityResponse = new Dictionary<string, object>
        {
            {"userID", userID},
            {"ActivityNumber", ActivityNum},
            {"A1", EG.Activity_07[0].text},
            {"A2", EG.Activity_07[1].text},
            {"A3", EG.Activity_07[2].text},
            {"A4", EG.Activity_07[3].text},
            {"A5", EG.Activity_07[4].text},
            {"date", date},
            {"time", time}
        };

        db.Collection("ActivityResponse").Document(userID).Collection(date).Document().SetAsync(ActivityResponse).ContinueWith(task =>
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

    public void sendPanel_08()
    {
        string ActivityNum = "8";
        string date = DateTime.Now.ToString("yyyy-MM-dd");
        string time = DateTime.Now.ToString("HH:mm:ss");

        ActivityResponse = new Dictionary<string, object>
        {
            {"userID", userID},
            {"ActivityNumber", ActivityNum},
            {"A1", EG.Activity_08[0].text},
            {"A2", EG.Activity_08[1].text},
            {"A3", EG.Activity_08[2].text},
            {"date", date},
            {"time", time}
        };

        db.Collection("ActivityResponse").Document(userID).Collection(date).Document().SetAsync(ActivityResponse).ContinueWith(task =>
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
