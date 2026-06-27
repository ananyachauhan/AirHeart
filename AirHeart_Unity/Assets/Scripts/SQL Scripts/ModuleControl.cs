using UnityEngine;
using Mono.Data.SqliteClient;
using System;
using System.Data;
using System.IO;
using UnityEngine.UI;
using UnityEngine.Networking;
using TMPro;
using UnityEngine.SceneManagement;

public class ModuleControl : MonoBehaviour
{
    [HideInInspector] public static ModuleControl Instance = null;
    [HideInInspector] public bool DebugMode = false;
    private string _sqlString;
    private bool _createNewTable = false;
    private string conn, sqlQuery;
    private static string _sqlDBLocation = "";
    IDbConnection dbconn;
    IDbCommand dbcmd;
    private IDataReader reader;
    private bool _isDbReady = true;
    string DatabaseName = "AirHeartRTVoice.s3db";
    [HideInInspector] public string Level_01reader, Level_02reader, Level_03reader, Level_04reader, Level_05reader, Level_06reader, Level_07reader, Level_08reader;
    public Complex_GUI_Control GCtrl;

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

        reader_function();
        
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
        
        reader_function();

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

        reader_function();    
         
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
        
        reader_function();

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
			dbcmd.CommandText = "SELECT name FROM sqlite_master WHERE name='ModuleControl'";
			reader = dbcmd.ExecuteReader();
			if (!reader.Read())
			{
				Debug.Log("SQLiter - Could not find SQLite table ModuleControl in " + DatabaseName);
				_createNewTable = true;
			}

			reader.Close();
			// create new table if it wasn't found
			if (_createNewTable)
			{
				Debug.Log("SQLiter - Creating new SQLite table ModuleControl in " + DatabaseName);
				// insurance policy, drop table
				dbcmd.CommandText = "DROP TABLE IF EXISTS ModuleControl";
				dbcmd.ExecuteNonQuery();
				// create new - SQLite recommendation is to drop table, not clear it
				_sqlString =
					"CREATE TABLE IF NOT EXISTS ModuleControl (Level_01 VARCHAR(5), Level_02 VARCHAR(5), Level_03 VARCHAR(5), Level_04 VARCHAR(5), Level_05 VARCHAR(5), Level_06 VARCHAR(5), Level_07 VARCHAR(5), Level_08 VARCHAR(5));";
				dbcmd.CommandText = _sqlString;
				dbcmd.ExecuteNonQuery();
			}
			else
			{
				if (DebugMode)
					Debug.Log("SQLiter - SQLite table ModuleControl was found in " + DatabaseName);
			}
			
			dbconn.Close();
		}
    }

    //Insert To Database
    public void insert_function(string Value, string Level)
    {
        if ( Application.platform == RuntimePlatform.Android )
        {
            using (dbconn = new SqliteConnection(_sqlDBLocation))
            {
                dbconn.Open(); //Open connection to the database.
                dbcmd = dbconn.CreateCommand();

                sqlQuery = string.Format("insert into ModuleControl (" + Level + ") values (\"{0}\")", Value);// table name
                print("Executing query in" + gameObject.name);
                Debug.Log("ModuleControl Logged...");
    
                dbcmd.CommandText = sqlQuery;
                dbcmd.ExecuteScalar();
                dbconn.Close();
            }
          
          SceneManager.LoadScene("Journal-1");

        }
        else
        {
            using (dbconn = new SqliteConnection(conn))
            {
                dbconn.Open(); //Open connection to the database.
                dbcmd = dbconn.CreateCommand();

                sqlQuery = string.Format("insert into ModuleControl (" + Level + ") values (\"{0}\")", Value);// table name
                print("Executing query in" + gameObject.name);
                Debug.Log("ModuleControl Logged...");

                dbcmd.CommandText = sqlQuery;
                dbcmd.ExecuteScalar();
                dbconn.Close();
            }            
        }
        
        Debug.Log("Insert Done...");
    }

    //Insert To Database
    public void update_function(string Value, string Level)
    {
        if ( Application.platform == RuntimePlatform.Android )
        {
            using (dbconn = new SqliteConnection(_sqlDBLocation))
            {
                dbconn.Open(); //Open connection to the database.
                dbcmd = dbconn.CreateCommand();

                sqlQuery = string.Format("UPDATE ModuleControl SET " + Level + " = \"{0}\"", Value); // update table column
                print("Executing query in" + gameObject.name);
                Debug.Log("ModuleControl Logged...");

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

                sqlQuery = string.Format("UPDATE ModuleControl SET " + Level + " = \"{0}\"", Value); // update table column
                print("Executing query in" + gameObject.name);
                Debug.Log("ModuleControl Logged...");

                dbcmd.CommandText = sqlQuery;
                dbcmd.ExecuteScalar();
                dbconn.Close();
            }            
        }
        
        Debug.Log("Update Done...");
    }   

    public void completedScene(string levelName)
    {
        update_function("2", levelName);
    }

    public void unlockScene(string levelName)
    {
        update_function("1", levelName);
    }

    // Read Completed Modules
    public void reader_function()
    {
        if ( Application.platform == RuntimePlatform.Android )
        {
            using (dbconn = new SqliteConnection(_sqlDBLocation))
            {
                dbconn.Open(); //Open connection to the database.
                IDbCommand dbcmd = dbconn.CreateCommand();
                string sqlQuery = "SELECT Level_01, Level_02, Level_03, Level_04, Level_05, Level_06, Level_07, Level_08" + " from ModuleControl;"; // table name
                dbcmd.CommandText = sqlQuery;
                IDataReader reader = dbcmd.ExecuteReader();
                while (reader.Read())
                {
                    Level_01reader = reader.GetString(0);
                    Level_02reader = reader.GetString(1);
                    Level_03reader = reader.GetString(2);
                    Level_04reader = reader.GetString(3);
                    Level_05reader = reader.GetString(4);
                    Level_06reader = reader.GetString(5);
                    Level_07reader = reader.GetString(6);
                    Level_08reader = reader.GetString(7); 

                    Debug.Log("Level_01: " + Level_01reader + "Level_02: " + Level_02reader + "Level_03: " + Level_03reader + "Level_04: " + Level_04reader + "Level_05: " + Level_05reader + "Level_06: " + Level_06reader + "Level_07: " + Level_07reader + "Level_08: " + Level_08reader);
                }

                reader.Close();
                reader = null;
                dbcmd.Dispose();
                dbcmd = null;
                dbconn.Close();

                ModuleCheck();
    
            }
        }
        else
        {
            using (dbconn = new SqliteConnection(conn))
            {
                Debug.Log("starting to read...");

                dbconn.Open(); //Open connection to the database.
                IDbCommand dbcmd = dbconn.CreateCommand();
                string sqlQuery = "SELECT Level_01, Level_02, Level_03, Level_04, Level_05, Level_06, Level_07, Level_08" + " from ModuleControl;"; // table name
                dbcmd.CommandText = sqlQuery;
                IDataReader reader = dbcmd.ExecuteReader();
                while (reader.Read())
                {
                    Level_01reader = reader.GetString(0);
                    Level_02reader = reader.GetString(1);
                    Level_03reader = reader.GetString(2);
                    Level_04reader = reader.GetString(3);
                    Level_05reader = reader.GetString(4);
                    Level_06reader = reader.GetString(5);
                    Level_07reader = reader.GetString(6);
                    Level_08reader = reader.GetString(7); 
                }

                Debug.Log("Level_01: " + Level_01reader + "Level_02: " + Level_02reader + "Level_03: " + Level_03reader + "Level_04: " + Level_04reader + "Level_05: " + Level_05reader + "Level_06: " + Level_06reader + "Level_07: " + Level_07reader + "Level_08: " + Level_08reader);

                reader.Close();
                reader = null;
                dbcmd.Dispose();
                dbcmd = null;
                dbconn.Close();

                ModuleCheck();
            }        
        }
    }

    public void ModuleCheck()
    {
        // --------- IF LEVEL IS LOCKED -------------

        if (Level_01reader == "0") // Level 01 is always unlocked
        {
            GCtrl.Panel_01_Banner_Text[0].text = "Chichen Itza";
            GCtrl.Panel_01_Balloon[0].SetActive(true);
            GCtrl.Panel_01_Unlocked[0].SetActive(false);
        }

        if (Level_02reader == "0")
        {
            GCtrl.Panel_01_Banner_Text[1].text = "???";
            GCtrl.Panel_01_Balloon[1].SetActive(false);
            GCtrl.Panel_01_Unlocked[1].SetActive(false);
        }

        if (Level_03reader == "0")
        {
            GCtrl.Panel_01_Banner_Text[2].text = "???";
            GCtrl.Panel_01_Balloon[2].SetActive(false);
            GCtrl.Panel_01_Unlocked[2].SetActive(false);
        }

        if (Level_08reader == "0")
        {
            GCtrl.Panel_01_Banner_Text[3].text = "???";
            GCtrl.Panel_01_Balloon[3].SetActive(false);
            GCtrl.Panel_01_Unlocked[3].SetActive(false);
        }

        if (Level_04reader == "0")
        {
            GCtrl.Panel_02_Banner_Text[0].text = "???";
            GCtrl.Panel_02_Balloon[0].SetActive(false);
            GCtrl.Panel_02_Unlocked[0].SetActive(false);
        }

        if (Level_05reader == "0")
        {
            GCtrl.Panel_02_Banner_Text[1].text = "???";
            GCtrl.Panel_02_Balloon[1].SetActive(false);
            GCtrl.Panel_02_Unlocked[1].SetActive(false);
        }

        if (Level_06reader == "0")
        {
            GCtrl.Panel_03_Banner_Text[0].text = "???";
            GCtrl.Panel_03_Balloon[0].SetActive(false);
            GCtrl.Panel_03_Unlocked[0].SetActive(false);
        }

        if (Level_07reader == "0")
        {
            GCtrl.Panel_03_Banner_Text[1].text = "???";
            GCtrl.Panel_03_Balloon[1].SetActive(false);
            GCtrl.Panel_03_Unlocked[1].SetActive(false);
        }

        // --------- IF LEVEL IS READY ----------------

        if (Level_02reader == "1")
        {
            GCtrl.Panel_01_Banner_Text[1].text = "Machu Piccu";
            GCtrl.Panel_01_Balloon[1].SetActive(true);
            GCtrl.Panel_01_Unlocked[1].SetActive(false);
        }

        if (Level_03reader == "1")
        {
            GCtrl.Panel_01_Banner_Text[2].text = "Christ the Redeemer";
            GCtrl.Panel_01_Balloon[2].SetActive(true);
            GCtrl.Panel_01_Unlocked[2].SetActive(false);
        }

        if (Level_08reader == "1")
        {
            GCtrl.Panel_01_Banner_Text[3].text = "Home";
            GCtrl.Panel_01_Balloon[3].SetActive(true);
            GCtrl.Panel_01_Unlocked[3].SetActive(false);
        }

        if (Level_04reader == "1")
        {
            GCtrl.Panel_02_Banner_Text[0].text = "Roman Colosseum";
            GCtrl.Panel_02_Balloon[0].SetActive(true);
            GCtrl.Panel_02_Unlocked[0].SetActive(false);
        }

        if (Level_05reader == "1")
        {
            GCtrl.Panel_02_Banner_Text[1].text = "Petra";
            GCtrl.Panel_02_Balloon[1].SetActive(true);
            GCtrl.Panel_02_Unlocked[1].SetActive(false);
        }

        if (Level_06reader == "1")
        {
            GCtrl.Panel_03_Banner_Text[0].text = "Taj Mahal";
            GCtrl.Panel_03_Balloon[0].SetActive(true);
            GCtrl.Panel_03_Unlocked[0].SetActive(false);
        }

        if (Level_07reader == "1")
        {
            GCtrl.Panel_03_Banner_Text[1].text = "Great Wall of China";
            GCtrl.Panel_03_Balloon[1].SetActive(true);
            GCtrl.Panel_03_Unlocked[1].SetActive(false);
        }

        // --------- IF LEVEL IS UNLOCKED -------------

        if (Level_01reader == "2")
        {
            GCtrl.Panel_01_Banner_Text[0].text = "Chichen Itza";
            GCtrl.Panel_01_Balloon[0].SetActive(false);
            GCtrl.Panel_01_Unlocked[0].SetActive(true);
        }

        if (Level_02reader == "2")
        {
            GCtrl.Panel_01_Banner_Text[1].text = "Machu Piccu";
            GCtrl.Panel_01_Balloon[1].SetActive(false);
            GCtrl.Panel_01_Unlocked[1].SetActive(true);
        }

        if (Level_03reader == "2")
        {
            GCtrl.Panel_01_Banner_Text[2].text = "Christ the Redeemer";
            GCtrl.Panel_01_Balloon[2].SetActive(false);
            GCtrl.Panel_01_Unlocked[2].SetActive(true);
        }

        if (Level_08reader == "2")
        {
            GCtrl.Panel_01_Banner_Text[3].text = "Home";
            GCtrl.Panel_01_Balloon[3].SetActive(false);
            GCtrl.Panel_01_Unlocked[3].SetActive(true);
        }

        if (Level_04reader == "2")
        {
            GCtrl.Panel_02_Banner_Text[0].text = "Roman Colosseum";
            GCtrl.Panel_02_Balloon[0].SetActive(false);
            GCtrl.Panel_02_Unlocked[0].SetActive(true);
        }

        if (Level_05reader == "2")
        {
            GCtrl.Panel_02_Banner_Text[1].text = "Petra";
            GCtrl.Panel_02_Balloon[1].SetActive(false);
            GCtrl.Panel_02_Unlocked[1].SetActive(true);
        }

        if (Level_06reader == "2")
        {
            GCtrl.Panel_03_Banner_Text[0].text = "Taj Mahal";
            GCtrl.Panel_03_Balloon[0].SetActive(false);
            GCtrl.Panel_03_Unlocked[0].SetActive(true);
        }

        if (Level_07reader == "2")
        {
            GCtrl.Panel_03_Banner_Text[1].text = "Great Wall of China";
            GCtrl.Panel_03_Balloon[1].SetActive(false);
            GCtrl.Panel_03_Unlocked[1].SetActive(true);
        }

    }

}
