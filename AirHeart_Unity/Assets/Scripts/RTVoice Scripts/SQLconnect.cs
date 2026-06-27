using UnityEngine;
using Mono.Data.SqliteClient;
using System;
using System.Data;
using System.IO;
using UnityEngine.Networking;
using UnityEngine.UI;

public class SQLconnect : MonoBehaviour
{
    [HideInInspector]
    public static SQLconnect Instance = null;
    [HideInInspector]
    public bool DebugMode = false;
    private string _sqlString;
    private bool _createNewTable = false;
    private string conn, sqlQuery;
    private static string _sqlDBLocation = "";
    IDbConnection dbconn;
    IDbCommand dbcmd;
    public GameObject Male_Agent, Female_Agent;
    [HideInInspector] public string answer;
    [HideInInspector] public string question;
    public DialogueMain scriptLeo;
    public DialogueMain scriptVal;
    public LevelControl script2Leo;
    public LevelControl script2Val;
    public string CurrentLevel;
    public string NextLevel;
    public DialogueObject[] DialoguePassiveAgent;
    public DialogueObject[] DialogueActiveAgent;
    [Tooltip("DialogueObject used for Dialogue")]
    [HideInInspector] public DialogueObject passiveAgentDialogue;
    [HideInInspector] public DialogueObject activeAgentDialogue;
    private IDataReader reader;
    private bool _isDbReady = true;
    private string filepath;
    [HideInInspector] public string pIDReaders, NameFreaders, AgentReaders, ConditionReaders, ModuleReaders;
    [HideInInspector] public string l_IDReader, Level01Reader, Level02Reader, Level03Reader, Level04Reader;
    [HideInInspector] public string C_IDReader, Level01ReaderC, Level02ReaderC, Level03ReaderC, Level04ReaderC;
    [HideInInspector] public string module;
    private string enterNull = "NULL";
    string DatabaseName = "AirHeartRTVoice.s3db";

    void OnEnable()
    {
        #if UNITY_STANDALONE

        Debug.Log("PC Build");

        filepath = Application.dataPath + "/StreamingAssets/" + DatabaseName;

        //open db connection
        conn = "URI=file:" + filepath;

        Debug.Log("Establishing connection to: " + conn);
        dbconn = new SqliteConnection(conn);
        dbconn.Open();

        name_reader();

        check_Condition();

        check_Module();

        #endif
    }

    // Start is called before the first frame update
    void Start()
    {
        // #if UNITY_EDITOR

        // Debug.Log("Unity Editor");

        // filepath = Application.dataPath + "/plugins/" + DatabaseName;

        // //open db connection
        // conn = "URI=file:" + filepath;

        // Debug.Log("Establishing connection to: " + conn);
        // dbconn = new SqliteConnection(conn);
        // dbconn.Open();

        // name_reader();

        // check_Condition();

        // check_Module();

        // #endif

// --------------------------------------------------------------------------------------------------------

// --------------------------------------------------------------------------------------------------------

        #if UNITY_ANDROID

        Debug.Log("Android");

        Instance = this;
		
		_sqlDBLocation = "URI=file:" + Application.persistentDataPath + "/" + DatabaseName;
		Debug.Log(_sqlDBLocation);

		Before_New_Android_Start();

		if (_isDbReady)
			New_Android_Start();

        name_reader();

        // check_Condition();

        // check_Module();

        #endif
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

    public void check_Condition() // Checks condition: passive vs. active
    {
        using (dbconn = new SqliteConnection(conn))
        {
            dbconn.Open(); //Open connection to the database.
            IDbCommand dbcmd = dbconn.CreateCommand();
            string sqlQuery = "SELECT C_ID, Level_01C, Level_02C, Level_03C, Level_04C" + " from LevelCondition WHERE C_ID = \"" + ConditionReaders + "\";"; // grabs row that matches the selected condition
            dbcmd.CommandText = sqlQuery;
            IDataReader reader = dbcmd.ExecuteReader();
            while (reader.Read())
            {
                C_IDReader = reader.GetString(0);
                Level01ReaderC = reader.GetString(1);
                Level02ReaderC = reader.GetString(2);
                Level03ReaderC = reader.GetString(3);
                Level04ReaderC = reader.GetString(4);
              
                Debug.Log(" C_ID: " + C_IDReader + "\n" + " Level_01C: " + Level01ReaderC + "\n" + " Level02ReaderC: " + Level02ReaderC + "\n" + " Level03ReaderC: " + Level03ReaderC + "\n" + " Level04ReaderC: " + Level04ReaderC);
            
            }
        }
        
    }

    public void check_Module() // Checks Module: 
    {
        using (dbconn = new SqliteConnection(conn))
        {
            dbconn.Open(); //Open connection to the database.
            IDbCommand dbcmd = dbconn.CreateCommand();
            string sqlQuery = "SELECT l_ID, Level_01, Level_02, Level_03, Level_04" + " from LatinSquare WHERE l_ID= \"" + ModuleReaders + "\";"; // grabs row that matches the selected module
            dbcmd.CommandText = sqlQuery;
            IDataReader reader = dbcmd.ExecuteReader();
            while (reader.Read())
            {
                l_IDReader = reader.GetString(0);
                Level01Reader = reader.GetString(1);
                Level02Reader = reader.GetString(2);
                Level03Reader = reader.GetString(3);
                Level04Reader = reader.GetString(4);
              
                Debug.Log(" l_ID: " + l_IDReader + "\n" + " Level01Reader: " + Level01Reader + "\n" + " Level02Reader: " + Level02Reader + "\n" + " Level03Reader: " + Level03Reader + "\n" + " Level04Reader: " + Level04Reader);
            
            }
        } 
    }

    public void name_reader() // grabs information on the current user
    {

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

        // use NameFreaders to define "userName"

        if (AgentReaders == "Male")
        {
            Male_Agent.gameObject.SetActive(true);
            Female_Agent.gameObject.SetActive(false);
        }

        if (AgentReaders == "Female")
        {
            Male_Agent.gameObject.SetActive(false);
            Female_Agent.gameObject.SetActive(true);
        }

            reader.Close();
            reader = null;
            dbcmd.Dispose();
            dbcmd = null;
            dbconn.Close();
        }
    }

    public void question_text_insert()
    {
        if (Male_Agent.gameObject.activeInHierarchy == true)
        {
            insert_question_Leo();
            Debug.Log("Leo Q initiated");

            module = script2Leo.moduleType;
        }

        if (Female_Agent.gameObject.activeInHierarchy == true)
        {
            insert_question_Val();
            Debug.Log("Val Q initiated");

            module = script2Val.moduleType;
        }

        using (dbconn = new SqliteConnection(conn))
        {
            dbconn.Open(); //Open connection to the database.
            dbcmd = dbconn.CreateCommand();
            
            sqlQuery = string.Format("insert into ConversationData (pID, Agent, Patient, date, time, module) values (\"{0}\", \"{1}\", \"{2}\", date('now'), time('now'), \"{3}\")", pIDReaders, question, enterNull, module); // insert user answer
            
            print("Executing query in" + gameObject.name);
            Debug.Log("Agent Questions Logged...");

            dbcmd.CommandText = sqlQuery;
            dbcmd.ExecuteScalar();
            dbconn.Close();
        }

    }

    public void answer_text_insert()
    {
        if (Male_Agent.gameObject.activeInHierarchy == true)
        {
            insert_answer_Leo();
            Debug.Log("Leo A initiated");
        }

        if (Female_Agent.gameObject.activeInHierarchy == true)
        {
            insert_answer_Val();
            Debug.Log("Val A initiated");
        }

        using (dbconn = new SqliteConnection(conn))
        
        {
            dbconn.Open(); //Open connection to the database.
            dbcmd = dbconn.CreateCommand();

            // sqlQuery = string.Format("UPDATE ConversationData Set Patient = \"" + answer + "\" WHERE qID = (SELECT max(qID) FROM ConversationData);"); // insert agent question
            sqlQuery = string.Format("insert into ConversationData (pID, Agent, Patient, date, time, module) values (\"{0}\", \"{1}\", \"{2}\", date('now'), time('now'), \"{3}\")", pIDReaders, enterNull, answer, module); // insert user answer
            
            print("Executing query in" + gameObject.name);
            Debug.Log("Agent Questions Logged...");

            dbcmd.CommandText = sqlQuery;
            dbcmd.ExecuteScalar();
            dbconn.Close();
        }

    }

    public void insert_question_Leo()
    {
        question = scriptLeo.ResultsFieldActiveAgent.text;
    }

    public void insert_answer_Leo()
    {
        answer = scriptLeo.ResultsFieldActiveUser.text;
    }

    public void insert_question_Val()
    {
        question = scriptVal.ResultsFieldActiveAgent.text;
        Debug.Log("Question: " + question);
    }

    public void insert_answer_Val()
    {
        answer = scriptVal.ResultsFieldActiveUser.text;
        Debug.Log("Answer: " + answer);
    }

}
