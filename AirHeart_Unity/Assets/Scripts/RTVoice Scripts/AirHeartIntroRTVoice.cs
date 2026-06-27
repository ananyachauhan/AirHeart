using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//References
using Mono.Data.SqliteClient;
using System;
using System.Data;
using System.IO;
using UnityEngine.Networking;
using UnityEngine.UI;

public class AirHeartIntroRTVoice : MonoBehaviour
{
    [HideInInspector]
    public AirHeartIntroRTVoice Instance = null;
    public bool DebugMode = false;
    private string _sqlString;
    private bool _createNewTable = false;
    private string conn, sqlQuery;
    private static string _sqlDBLocation = "";
    IDbConnection dbconn;
    IDbCommand dbcmd;
    private IDataReader reader;
    public InputField t_pID, t_namef;
    public Dropdown ConditionType, ModuleType;
    private string ConditionTypeValue, ModuleTypeValue;
    private bool _isDbReady = true;
    private string agent;
    private string filepath;
    string DatabaseName = "AirHeartRTVoice.s3db";

    void Start()
    {

    // #if UNITY_EDITOR

    //     Debug.Log("Unity Editor");

    //     filepath = Application.dataPath + "/plugins/" + DatabaseName;

    //     //open db connection
    //     conn = "URI=file:" + filepath;

    //     Debug.Log("Establishing connection to: " + conn);
    //     dbconn = new SqliteConnection(conn);
    //     dbconn.Open();

    //     reader_function();

    // #endif

// --------------------------------------------------------------------------------------------------------

    #if UNITY_STANDALONE

        Debug.Log("PC Build");

        filepath = Application.dataPath + "/StreamingAssets/" + DatabaseName;

        //open db connection
        conn = "URI=file:" + filepath;

        Debug.Log("Establishing connection to: " + conn);
        dbconn = new SqliteConnection(conn);
        dbconn.Open();

        reader_function();

    #endif

// --------------------------------------------------------------------------------------------------------

    #if UNITY_ANDROID

        Debug.Log("Android");

	    Instance = this;
	
		_sqlDBLocation = "URI=file:" + Application.persistentDataPath + "/" + DatabaseName;
		Debug.Log(_sqlDBLocation);

		Before_New_Android_Start();

		if (_isDbReady)
			New_Android_Start();

        reader_function();

    #endif
        
    }

    public void insert_button()
    {
        insert_function(t_pID.text, t_namef.text);
    }

    public void ConditionType_Value()
    {
        if (ConditionType.value == 1)
        {
            ConditionTypeValue = "Active";
            Debug.Log("Condition Type: Active");
        }

        if (ConditionType.value == 2)
        {
            ConditionTypeValue = "Passive";
            Debug.Log("Condition Type: Passive");
        }
    }

    public void ModuleType_Value()
    {
        if (ModuleType.value == 1)
        {
            ModuleTypeValue = "1";
            Debug.Log("Module Type: 1");
        }

        if (ModuleType.value == 2)
        {
            ModuleTypeValue = "2";
            Debug.Log("Module Type: 2");
        }

        if (ModuleType.value == 3)
        {
            ModuleTypeValue = "3";
            Debug.Log("Module Type: 3");
        }

        if (ModuleType.value == 4)
        {
            ModuleTypeValue = "4";
            Debug.Log("Module Type: 4");
        }

    }

    public void M_Agent()
    {
        agent = "Male";
        print("Agent Type: Male");
        print("Setting Agent in" + gameObject.name);
    }

    public void F_Agent()
    {
        agent = "Female";
        print("Agent Type: Female");
        print("Setting Agent in" + gameObject.name);
    }

    public void delete_button()
    {
        delete_function();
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
			dbcmd.CommandText = "SELECT name FROM sqlite_master WHERE name='Participants'";
			reader = dbcmd.ExecuteReader();
			if (!reader.Read())
			{
				Debug.Log("SQLiter - Could not find SQLite table Participants in " + DatabaseName);
				_createNewTable = true;
			}

			reader.Close();
			// create new table if it wasn't found
			if (_createNewTable)
			{
				Debug.Log("SQLiter - Creating new SQLite table Participants in " + DatabaseName);
				// insurance policy, drop table
				dbcmd.CommandText = "DROP TABLE IF EXISTS Participants";
				dbcmd.ExecuteNonQuery();
				// create new - SQLite recommendation is to drop table, not clear it
				_sqlString =
					"CREATE TABLE IF NOT EXISTS Participants (pID VARCHAR(100), NameF VARCHAR(100), Agent VARCHAR(100), Condition VARCHAR(100), Module VARCHAR(100));";
				dbcmd.CommandText = _sqlString;
				dbcmd.ExecuteNonQuery();
			}
			else
			{
				if (DebugMode)
					Debug.Log("SQLiter - SQLite table Participants was found in " + DatabaseName);
			}
			
			dbconn.Close();
		}
    }

    //Insert To Database
    public void insert_function(string pID, string namef)
    {
        using (dbconn = new SqliteConnection(conn))
        {
            dbconn.Open(); //Open connection to the database.
            dbcmd = dbconn.CreateCommand();

            sqlQuery = string.Format("insert into Participants (pID, namef, agent, Condition, Module) values (\"{0}\", \"{1}\", \"{2}\", \"{3}\", \"{4}\")", pID, namef, agent, ConditionTypeValue, ModuleTypeValue);// table name
            print("Executing query in" + gameObject.name);
            Debug.Log("Participants Logged...");

            dbcmd.CommandText = sqlQuery;
            dbcmd.ExecuteScalar();
            dbconn.Close();
        }
        
        Debug.Log("Insert Done...");

        reader_function();
        Debug.Log("Starting to Read...");
    }
    
    //Read All Data For To Database
    private void reader_function()
    {
        string pIDReaders, NameFreaders, AgentReaders, ConditionReaders, ModuleReaders;

        using (dbconn = new SqliteConnection(conn))
        {
            dbconn.Open(); //Open connection to the database.
            IDbCommand dbcmd = dbconn.CreateCommand();
            string sqlQuery = "SELECT pID, NameF, Agent, Condition, Module" + " from Participants ORDER BY ROWID DESC LIMIT 1;";// table name
            dbcmd.CommandText = sqlQuery;
            IDataReader reader = dbcmd.ExecuteReader();
            while (reader.Read())
            {
                pIDReaders = reader.GetString(0);
                NameFreaders = reader.GetString(1);
                AgentReaders = reader.GetString(2);
                ConditionReaders = reader.GetString(3);
                ModuleReaders = reader.GetString(4);
              
                Debug.Log(" pID: " + pIDReaders + "\n" + " First Name: " + NameFreaders + "\n" + " Agent Type: " + AgentReaders + "\n" + " Condition: " + ConditionReaders + "\n" + " Module: " + ModuleReaders);
            
            }
            reader.Close();
            reader = null;
            dbcmd.Dispose();
            dbcmd = null;
            dbconn.Close();
        }
    }

    private void delete_function()
    {
        using (dbconn = new SqliteConnection(conn))
        {
            
            dbconn.Open(); //Open connection to the database.
            IDbCommand dbcmd = dbconn.CreateCommand();
            string sqlQuery = "DELETE from Participants;";// table name
            dbcmd.CommandText = sqlQuery;
            IDataReader reader = dbcmd.ExecuteReader();
        
           
            dbcmd.Dispose();
            dbcmd = null;
            dbconn.Close();

            Debug.Log("Deleting Prior Info...");
            Debug.Log("Delete Done...");

        }

    }


}
