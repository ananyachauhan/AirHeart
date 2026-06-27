using UnityEngine;
using Mono.Data.SqliteClient;
using System;
using System.Data;
using System.IO;
using UnityEngine.UI;
using UnityEngine.Networking;
using TMPro;
using UnityEngine.SceneManagement;
using ReadyPlayerMe.QuickStart;

public class DialogueInsert : MonoBehaviour
{
    [HideInInspector] public static DialogueInsert Instance = null;
    [HideInInspector] public bool DebugMode = false;
    public ThirdPersonPlayerAirHeart mainScript;
    public TMP_InputField textInsert;
    public GameObject TI;
    private string _sqlString;
    private bool _createNewTable = false;
    private string conn, sqlQuery;
    private static string _sqlDBLocation = "";
    IDbConnection dbconn;
    IDbCommand dbcmd;
    private IDataReader reader;
    private bool _isDbReady = true;
    string DatabaseName = "AirHeartRTVoice.s3db";

    void Start()
    {
		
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
			dbcmd.CommandText = "SELECT name FROM sqlite_master WHERE name='JournalResponses'";
			reader = dbcmd.ExecuteReader();
			if (!reader.Read())
			{
				Debug.Log("SQLiter - Could not find SQLite table JournalResponses in " + DatabaseName);
				_createNewTable = true;
			}

			reader.Close();
			// create new table if it wasn't found
			if (_createNewTable)
			{
				Debug.Log("SQLiter - Creating new SQLite table JournalResponses in " + DatabaseName);
				// insurance policy, drop table
				dbcmd.CommandText = "DROP TABLE IF EXISTS JournalResponses";
				dbcmd.ExecuteNonQuery();
				// create new - SQLite recommendation is to drop table, not clear it
				_sqlString =
					"CREATE TABLE IF NOT EXISTS JournalResponses (Date VARCHAR(1000), Time VARCHAR(1000), Response VARCHAR(10000));";
				dbcmd.CommandText = _sqlString;
				dbcmd.ExecuteNonQuery();
			}
			else
			{
				if (DebugMode)
					Debug.Log("SQLiter - SQLite table JournalResponses was found in " + DatabaseName);
			}
			
			dbconn.Close();
		}
    }

    //Insert To Database
    public void insert_function(string AgentQ, string UserA, string ModuleT)
    {
        if ( Application.platform == RuntimePlatform.Android )
        {
            using (dbconn = new SqliteConnection(_sqlDBLocation))
            {
                dbconn.Open(); //Open connection to the database.
                dbcmd = dbconn.CreateCommand();

                string date = DateTime.Now.ToString("yyyy-MM-dd");
                string time = DateTime.Now.ToString("HH:mm:ss");

                sqlQuery = string.Format("insert into ConversationData (Agent, Patient, date, time, Module) values (\"{0}\", \"{1}\", \"{2}\", \"{3}\", \"{4}\")", AgentQ, UserA, date, time, ModuleT); // table name
                print("Executing query in" + gameObject.name);
                Debug.Log("ConversationData Logged...");
    
                dbcmd.CommandText = sqlQuery;
                dbcmd.ExecuteScalar();
                dbconn.Close();
            }

        }
        else
        {
            using (dbconn = new SqliteConnection(conn))
            {
                dbconn.Open(); //Open connection to the database.
                dbcmd = dbconn.CreateCommand();

                string date = DateTime.Now.ToString("yyyy-MM-dd");
                string time = DateTime.Now.ToString("HH:mm:ss");                
    
                sqlQuery = string.Format("insert into ConversationData (Agent, Patient, date, time, Module) values (\"{0}\", \"{1}\", \"{2}\", \"{3}\", \"{4}\")", AgentQ, UserA, date, time, ModuleT); // table name
                print("Executing query in" + gameObject.name);
                Debug.Log("ConversationData Logged...");
    
                dbcmd.CommandText = sqlQuery;
                dbcmd.ExecuteScalar();
                dbconn.Close();
            }            
        }

        Debug.Log("Insert Done...");
    }

    public void insert_text(string ModuleT)
    {
      insert_function(mainScript.ResultsFieldPassive.text, textInsert.text, ModuleT);
      TI.SetActive(false);
      mainScript.TextSent = true;
    }
}
