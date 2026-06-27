using UnityEngine;
using Mono.Data.SqliteClient;
using System;
using System.Data;
using System.IO;
using UnityEngine.UI;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public class CheckURL : MonoBehaviour
{
    [HideInInspector] public static CheckURL Instance = null;
    [HideInInspector] public bool DebugMode = false;
    private string _sqlString;
    private bool _createNewTable = false;
    private string conn, sqlQuery;
    private static string _sqlDBLocation = "";
    IDbConnection dbconn;
    IDbCommand dbcmd;
    private IDataReader reader;
    private bool _isDbReady = true;
    [HideInInspector] public string URLreader, VH_Namereader, VH_Genderreader, User_Namereader, Datereader, ConditionReader;
    string DatabaseName = "AirHeartRTVoice.s3db";
    public bool ready = false;
    private string todaysDate;
    private float wait = 1.0f;
    private bool timerIsRunning = false;
    private bool waitDone = false;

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
        
        Check_Date();
        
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

        Check_Date();
        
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

        Check_Date();       
         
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

        Check_Date();
        
      } 
    }

    void Update()
    {
        if (timerIsRunning) // URLreader is defined -- timer begins
        {
            if (wait > 0)
            {
                wait -= Time.deltaTime;
                Debug.Log("wait = " + wait);
            }
            else
            {
                wait = 0;
                timerIsRunning = false;
                waitDone = true;
            }
        }

        if (waitDone) // Timer is done -- start next level
        {
            waitDone = false;

            if (ConditionReader == string.Empty || ConditionReader == null)
            {
                SceneManager.LoadScene("SetCondition");
            }
            else if (URLreader == string.Empty)
            {
                SceneManager.LoadScene("AvatarCreator");
            }
            else if (Datereader == todaysDate)
            {
                SceneManager.LoadScene("HomeScene");
            }
            else
            {
                SceneManager.LoadScene("DailyQuestionnaire");
            }
        }
    }

    private void Check_Date()
    {
        todaysDate = DateTime.Now.ToString("yyyy-MM-dd");
        Debug.Log( "todaysDate: " + todaysDate);

        reader_Condition();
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
			dbcmd.CommandText = "SELECT name FROM sqlite_master WHERE name='ReadyPlayerMe'";
			reader = dbcmd.ExecuteReader();
			if (!reader.Read())
			{
				Debug.Log("SQLiter - Could not find SQLite table ReadyPlayerMe in " + DatabaseName);
				_createNewTable = true;
			}

			reader.Close();
			// create new table if it wasn't found
			if (_createNewTable)
			{
				Debug.Log("SQLiter - Creating new SQLite table ReadyPlayerMe in " + DatabaseName);
				// insurance policy, drop table
				dbcmd.CommandText = "DROP TABLE IF EXISTS ReadyPlayerMe";
				dbcmd.ExecuteNonQuery();
				// create new - SQLite recommendation is to drop table, not clear it
				_sqlString =
					"CREATE TABLE IF NOT EXISTS ReadyPlayerMe (URL VARCHAR(1000), VH_Name VARCHAR(1000), VH_Gender VARCHAR(1000));";
				dbcmd.CommandText = _sqlString;
				dbcmd.ExecuteNonQuery();
			}
			else
			{
				if (DebugMode)
					Debug.Log("SQLiter - SQLite table ReadyPlayerMe was found in " + DatabaseName);
			}
			
			dbconn.Close();
		}

    }

    public void reader_Condition()
    {

        if ( Application.platform == RuntimePlatform.Android )
        {
            using (dbconn = new SqliteConnection(_sqlDBLocation))
            {
                dbconn.Open(); //Open connection to the database.
                IDbCommand dbcmd = dbconn.CreateCommand();
                string sqlQuery = "SELECT Type" + " from ConditionType ORDER BY ROWID DESC LIMIT 1;";// table name
                dbcmd.CommandText = sqlQuery;
                IDataReader reader = dbcmd.ExecuteReader();
                while (reader.Read())
                {
                    ConditionReader = reader.GetString(0);
                  
                    Debug.Log(" Condition: " + ConditionReader);
                }
                reader.Close();
                reader = null;
                dbcmd.Dispose();
                dbcmd = null;
                dbconn.Close();

                reader_function();
            }
        }
        else
        {
            using (dbconn = new SqliteConnection(conn))
            {
                dbconn.Open(); //Open connection to the database.
                IDbCommand dbcmd = dbconn.CreateCommand();
                string sqlQuery = "SELECT Type" + " from ConditionType ORDER BY ROWID DESC LIMIT 1;";// table name
                dbcmd.CommandText = sqlQuery;
                IDataReader reader = dbcmd.ExecuteReader();
                while (reader.Read())
                {
                    ConditionReader = reader.GetString(0);
                  
                    Debug.Log(" Condition: " + ConditionReader);
                }
                reader.Close();
                reader = null;
                dbcmd.Dispose();
                dbcmd = null;
                dbconn.Close();

                reader_function();
            }        
        }

    }

    //Read All Data For To Database
    public void reader_function()
    {

        if ( Application.platform == RuntimePlatform.Android )
        {
            using (dbconn = new SqliteConnection(_sqlDBLocation))
            {
                dbconn.Open(); //Open connection to the database.
                IDbCommand dbcmd = dbconn.CreateCommand();
                string sqlQuery = "SELECT URL, VH_Name, VH_Gender" + " from ReadyPlayerMe;";// table name
                dbcmd.CommandText = sqlQuery;
                IDataReader reader = dbcmd.ExecuteReader();
                while (reader.Read())
                {
                    URLreader = reader.GetString(0);
		    		VH_Namereader = reader.GetString(1);
		    		VH_Genderreader = reader.GetString(2);
                  
                    Debug.Log(" URL: " + URLreader + " VH_Name: " + VH_Namereader + " VH_Gender: " + VH_Genderreader);
                }
                reader.Close();
                reader = null;
                dbcmd.Dispose();
                dbcmd = null;
                dbconn.Close();

                read_Questionnaire();
		    	
            }
        }
        else
        {
            using (dbconn = new SqliteConnection(conn))
            {
                dbconn.Open(); //Open connection to the database.
                IDbCommand dbcmd = dbconn.CreateCommand();
                string sqlQuery = "SELECT URL, VH_Name, VH_Gender" + " from ReadyPlayerMe;";// table name
                dbcmd.CommandText = sqlQuery;
                IDataReader reader = dbcmd.ExecuteReader();
                while (reader.Read())
                {
                    URLreader = reader.GetString(0);
		    		VH_Namereader = reader.GetString(1);
		    		VH_Genderreader = reader.GetString(2);

                    Debug.Log(" URL: " + URLreader + " VH_Name: " + VH_Namereader + " VH_Gender: " + VH_Genderreader);
                }
                reader.Close();
                reader = null;
                dbcmd.Dispose();
                dbcmd = null;
                dbconn.Close();
		    	
                read_Questionnaire();
            }        
        }

    }

    //Read All Data For To Database
    public void read_Questionnaire()
    {   
        if ( Application.platform == RuntimePlatform.Android )
        {
            using (dbconn = new SqliteConnection(_sqlDBLocation))
            {
                dbconn.Open(); //Open connection to the database.
                IDbCommand dbcmd = dbconn.CreateCommand();
                string sqlQuery = "SELECT Date" + " from DailyQuestionnaireResults ORDER BY ROWID DESC LIMIT 1;";// table name
                dbcmd.CommandText = sqlQuery;
                IDataReader reader = dbcmd.ExecuteReader();
                while (reader.Read())
                {
                    Datereader = reader.GetString(0);
                    Debug.Log(" Date: " + Datereader);
                }
                
                reader.Close();
                reader = null;
                dbcmd.Dispose();
                dbcmd = null;
                dbconn.Close();

                timerIsRunning = true;
		    	
            }
        }
        else
        {
            using (dbconn = new SqliteConnection(conn))
            {
                dbconn.Open(); //Open connection to the database.
                IDbCommand dbcmd = dbconn.CreateCommand();
                string sqlQuery = "SELECT Date" + " from DailyQuestionnaireResults ORDER BY ROWID DESC LIMIT 1;";// table name
                dbcmd.CommandText = sqlQuery;
                IDataReader reader = dbcmd.ExecuteReader();
                while (reader.Read())
                {
                    Datereader = reader.GetString(0);
                    Debug.Log(" Date: " + Datereader);
                }
                
                reader.Close();
                reader = null;
                dbcmd.Dispose();
                dbcmd = null;
                dbconn.Close();

                timerIsRunning = true;
		    	
            }        
        }

    }

}
