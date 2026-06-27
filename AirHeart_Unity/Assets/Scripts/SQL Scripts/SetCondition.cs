using UnityEngine;
using Mono.Data.SqliteClient;
using System;
using System.Data;
using System.IO;
using UnityEngine.UI;
using UnityEngine.Networking;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class SetCondition : MonoBehaviour
{
    [HideInInspector] public static SetCondition Instance = null;
    [HideInInspector] public bool DebugMode = false;
    private string _sqlString;
    private bool _createNewTable = false;
    private string conn, sqlQuery;
    private static string _sqlDBLocation = "";
    IDbConnection dbconn;
    IDbCommand dbcmd;
    private IDataReader reader;
    private bool _isDbReady = true;
    public TMP_Dropdown ConditionEntry;
    public TMP_InputField pIDEntry;
    [HideInInspector] public string ConditionTypeValue;
    public GameObject PopUpError;
    string DatabaseName = "AirHeartRTVoice.s3db";

    void Start()
    {
        PopUpError.SetActive(false);
		
      if ( Application.platform == RuntimePlatform.Android )
      {
        Debug.Log("Android");

        Instance = this;
		
		    _sqlDBLocation = "URI=file:" + Application.persistentDataPath + "/" + DatabaseName;
		    Debug.Log(_sqlDBLocation);

		    Before_New_Android_Start();

		    if (_isDbReady)
		    	New_Android_Start();
        
      }

      else if ( Application.platform == RuntimePlatform.WindowsPlayer)
      {
        Debug.Log("Windows");
        
        string filepath = Application.dataPath + "/StreamingAssets/" + DatabaseName;

        //open db connection
        conn = "URI=file:" + filepath;

        Debug.Log("Establishing connection to: " + conn);
        dbconn = new SqliteConnection(conn);
        dbconn.Open();
        
      }

      else if (Application.platform == RuntimePlatform.IPhonePlayer)
      {
        Debug.Log("iOS");
        
        string filepath = Application.dataPath + "/Raw/" + DatabaseName;

        //open db connection
        conn = "URI=file:" + filepath;

        Debug.Log("Establishing connection to: " + conn);
        dbconn = new SqliteConnection(conn);
        dbconn.Open();    
         
      }

      else
      {
        Debug.Log("Unity");
        
        string filepath = Application.dataPath + "/plugins/" + DatabaseName;

        //open db connection
        conn = "URI=file:" + filepath;

        Debug.Log("Establishing connection to: " + conn);
        dbconn = new SqliteConnection(conn);
        dbconn.Open();
        
      } 

    }

    public void updateCondition()
    {
        if (ConditionEntry.value == 0)
        {
            ConditionTypeValue = "0";
        }

        if (ConditionEntry.value == 1)
        {
            ConditionTypeValue = "1";
        }

        if (ConditionEntry.value == 2)
        {
            ConditionTypeValue = "2";
        }

        if (ConditionEntry.value == 3)
        {
            ConditionTypeValue = "3";
        }

        if (ConditionEntry.value == 4)
        {
            ConditionTypeValue = "4";
        }

        Debug.Log("Condition Type: " + ConditionTypeValue);                    
    }

    public void BackButton()
    {
        PopUpError.SetActive(false);
    }


    private void Before_New_Android_Start()
    {
	    string pathDB = Path.Combine(Application.persistentDataPath, DatabaseName);
	    Debug.Log("Local DB: " + pathDB);

	    // Original path
	    string sourcePath = Path.Combine(Application.streamingAssetsPath, DatabaseName);
        
	    // If DB does not exist in persistent data folder or source DB is newer, then copy it
	    if (File.Exists(pathDB) && File.GetLastWriteTimeUtc(sourcePath) <= File.GetLastWriteTimeUtc(pathDB)) return;
        
	    if (sourcePath.Contains("://"))
	    {
		    // Android	
		    using UnityWebRequest www = UnityWebRequest.Get(sourcePath);
		    www.SendWebRequest();
                
		    // Wait for download to complete - not pretty at all but easy hack for now 
		    // and it would not take long since the data is on the local device.
		    while (!www.isDone)
		    {
		    }

		    if (www.result == UnityWebRequest.Result.ConnectionError ||
		        www.result == UnityWebRequest.Result.ProtocolError ||
		        www.result == UnityWebRequest.Result.DataProcessingError)
		    {
			    _isDbReady = false;
		    }
		    else
		    {
			    File.WriteAllBytes(pathDB, www.downloadHandler.data);
		    }
	    }
    }

    private void New_Android_Start()
    {
		Debug.Log("Opening SQLite Connection at location: " + _sqlDBLocation);
		using (dbconn = new SqliteConnection(_sqlDBLocation))
		{
			dbconn.Open();
			dbcmd = dbconn.CreateCommand();

			// here we check if the table you want to use exists or not.  If it doesn't exist we create it.
			dbcmd.CommandText = "SELECT name FROM sqlite_master WHERE name='ConditionType'";
			reader = dbcmd.ExecuteReader();
			if (!reader.Read())
			{
				Debug.Log("SQLiter - Could not find SQLite table ConditionType in " + DatabaseName);
				_createNewTable = true;
			}

			reader.Close();
			// create new table if it wasn't found
			if (_createNewTable)
			{
				Debug.Log("SQLiter - Creating new SQLite table ConditionType in " + DatabaseName);
				// insurance policy, drop table
				dbcmd.CommandText = "DROP TABLE IF EXISTS ConditionType";
				dbcmd.ExecuteNonQuery();
				// create new - SQLite recommendation is to drop table, not clear it
				_sqlString =
					"CREATE TABLE IF NOT EXISTS ConditionType (Type VARCHAR(5), pID VARCHAR(5));";
				dbcmd.CommandText = _sqlString;
				dbcmd.ExecuteNonQuery();
			}
			else
			{
				if (DebugMode)
					Debug.Log("SQLiter - SQLite table ConditionType was found in " + DatabaseName);
			}
			
			dbconn.Close();
		}
    }

    //Insert To Database
    public void insert_function()
    {
        if ( Application.platform == RuntimePlatform.Android )
        {
            using (dbconn = new SqliteConnection(_sqlDBLocation))
            {
                dbconn.Open(); //Open connection to the database.
                dbcmd = dbconn.CreateCommand();
    
                sqlQuery = string.Format("insert into ConditionType (Type, pID) values (\"{0}\", \"{1}\")", ConditionTypeValue, pIDEntry.text);// table name
                print("Executing query in" + gameObject.name);
                Debug.Log("ReadyPlayerMe Logged...");
    
                dbcmd.CommandText = sqlQuery;
                dbcmd.ExecuteScalar();
                dbconn.Close();
            }

            if (ConditionTypeValue == "0" || ConditionTypeValue == null)
            {
                PopUpError.SetActive(true);
            }
            else
            {
                SceneManager.LoadScene("AvatarCreator");
            }
        }

        else
        {
            using (dbconn = new SqliteConnection(conn))
            {
                dbconn.Open(); //Open connection to the database.
                dbcmd = dbconn.CreateCommand();
    
                sqlQuery = string.Format("insert into ConditionType (Type, pID) values (\"{0}\", \"{1}\")", ConditionTypeValue, pIDEntry.text);// table name
                print("Executing query in" + gameObject.name);
                Debug.Log("ReadyPlayerMe Logged...");
    
                dbcmd.CommandText = sqlQuery;
                dbcmd.ExecuteScalar();
                dbconn.Close();
            }

            if (ConditionTypeValue == "0" || ConditionTypeValue == null)
            {
                PopUpError.SetActive(true);
            }
            else
            {
                SceneManager.LoadScene("AvatarCreator");
            }

        }
        
        Debug.Log("Insert Done...");
    }
}
