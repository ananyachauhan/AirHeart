using UnityEngine;
using Mono.Data.SqliteClient;
using System;
using System.Data;
using System.IO;
using UnityEngine.UI;
using UnityEngine.Networking;
using TMPro;

public class DailyQInsert : MonoBehaviour
{
    [HideInInspector] public static DailyQInsert Instance = null;
    [HideInInspector] public bool DebugMode = false;
    private string _sqlString;
    private bool _createNewTable = false;
    private string conn, sqlQuery;
    private static string _sqlDBLocation = "";
    IDbConnection dbconn;
    IDbCommand dbcmd;
    private IDataReader reader;
    private bool _isDbReady = true;
    private string VH_GenderIF;
    [HideInInspector] public string QID, A1, A2, A3, A4, A5, A6, A7, A8;
    [HideInInspector] public string T1, T2;
    [HideInInspector] public string Total;
    [HideInInspector] public int TotalInt, LastTotalInt;
    string DatabaseName = "AirHeartRTVoice.s3db";
    [HideInInspector] public bool GotTotal = false;
    [HideInInspector] public bool DBReady = false;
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

        DBReady = true;
        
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

        DBReady = true;
        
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

        DBReady = true;      
         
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

        DBReady = true;
        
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
			dbcmd.CommandText = "SELECT name FROM sqlite_master WHERE name='DailyQuestionnaireResults'";
			reader = dbcmd.ExecuteReader();
			if (!reader.Read())
			{
				Debug.Log("SQLiter - Could not find SQLite table DailyQuestionnaireResults in " + DatabaseName);
				_createNewTable = true;
			}

			reader.Close();
			// create new table if it wasn't found
			if (_createNewTable)
			{
				Debug.Log("SQLiter - Creating new SQLite table DailyQuestionnaireResults in " + DatabaseName);
				// insurance policy, drop table
				dbcmd.CommandText = "DROP TABLE IF EXISTS DailyQuestionnaireResults";
				dbcmd.ExecuteNonQuery();
				// create new - SQLite recommendation is to drop table, not clear it
				_sqlString =
					"CREATE TABLE IF NOT EXISTS DailyQuestionnaireResults (DATE VARCHAR(1000), TIME VARCHAR(1000), Q1 VARCHAR(10), Q2 VARCHAR(10), Q3 VARCHAR(10), Q4 VARCHAR(10), Q5 VARCHAR(10), Q6 VARCHAR(10), Q7 VARCHAR(10), Q8 VARCHAR(10), FINALSCORE VARCHAR(100));";
				dbcmd.CommandText = _sqlString;
				dbcmd.ExecuteNonQuery();
			}
			else
			{
				if (DebugMode)
					Debug.Log("SQLiter - SQLite table DailyQuestionnaireResults was found in " + DatabaseName);
			}
			
			dbconn.Close();
		}
    }

    //Insert To Database
    public void insert_Date()
    {
        if ( Application.platform == RuntimePlatform.Android )
        {
            using (dbconn = new SqliteConnection(_sqlDBLocation))
            {
                dbconn.Open(); //Open connection to the database.
                dbcmd = dbconn.CreateCommand();

                string date = DateTime.Now.ToString("yyyy-MM-dd");
                string time = DateTime.Now.ToString("HH:mm:ss");
    
                sqlQuery = string.Format("insert into DailyQuestionnaireResults (Date, Time) values (\"{0}\", \"{1}\")", date, time);// table name
                print("Executing query in" + gameObject.name);
                Debug.Log("ReadyPlayerMe Logged...");
    
                dbcmd.CommandText = sqlQuery;
                dbcmd.ExecuteScalar();
                dbconn.Close();

                read_QID();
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
    
                sqlQuery = string.Format("insert into DailyQuestionnaireResults (Date, Time) values (\"{0}\", \"{1}\")", date, time);// table name
                print("Executing query in" + gameObject.name);
                Debug.Log("ReadyPlayerMe Logged...");

                dbcmd.CommandText = sqlQuery;
                dbcmd.ExecuteScalar();
                dbconn.Close();

                read_QID();
            }
        }
        
        Debug.Log("Insert Done...");
    }

    public void read_QID()
    {
        if ( Application.platform == RuntimePlatform.Android )
        {
            using (dbconn = new SqliteConnection(_sqlDBLocation))
            {
                dbconn.Open(); //Open connection to the database.
                IDbCommand dbcmd = dbconn.CreateCommand();
                string sqlQuery = "SELECT QID" + " from DailyQuestionnaireResults ORDER BY ROWID DESC LIMIT 1;";// table name
                dbcmd.CommandText = sqlQuery;
                IDataReader reader = dbcmd.ExecuteReader();
                while (reader.Read())
                {
                    QID = reader.GetString(0);
                }

                Debug.Log("QID: " + QID);
                
                reader.Close();
                reader = null;
                dbcmd.Dispose();
                dbcmd = null;
                dbconn.Close();
            }  
        }
        else
        {
            using (dbconn = new SqliteConnection(conn))
            {
                dbconn.Open(); //Open connection to the database.
                IDbCommand dbcmd = dbconn.CreateCommand();
                string sqlQuery = "SELECT QID" + " from DailyQuestionnaireResults ORDER BY ROWID DESC LIMIT 1;";// table name
                dbcmd.CommandText = sqlQuery;
                IDataReader reader = dbcmd.ExecuteReader();
                while (reader.Read())
                {
                    QID = reader.GetString(0);
                }

                Debug.Log("QID: " + QID);
                
                reader.Close();
                reader = null;
                dbcmd.Dispose();
                dbcmd = null;
                dbconn.Close();
            }      
        }        
    }

    //Update Database
    public void update_Answer(string value, string Qname)
    {
        if ( Application.platform == RuntimePlatform.Android )
        {
            using (dbconn = new SqliteConnection(_sqlDBLocation))
            {
                dbconn.Open(); //Open connection to the database.
                dbcmd = dbconn.CreateCommand();

                string grabQID = QID;
    
                sqlQuery = string.Format("UPDATE DailyQuestionnaireResults SET " + Qname + " = \"{0}\" WHERE QID = \"{1}\"", value, grabQID); // update table column
                // sqlQuery = string.Format("UPDATE ModuleControl SET " + Level + " = \"{0}\"", Value); // update table column
                print("Executing query in" + gameObject.name);
                Debug.Log("ReadyPlayerMe Logged...");
    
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

                string grabQID = QID;
    
                sqlQuery = string.Format("UPDATE DailyQuestionnaireResults SET " + Qname + " = \"{0}\" WHERE QID = \"{1}\"", value, grabQID); // update table column
                print("Executing query in" + gameObject.name);
                Debug.Log("ReadyPlayerMe Logged...");

                dbcmd.CommandText = sqlQuery;
                dbcmd.ExecuteScalar();
                dbconn.Close();
            }
        }
        
        Debug.Log("Insert Done...");
    }

    //Update Database
    public void update_Total(string value) // update the total value of that questionnaire
    {
        if ( Application.platform == RuntimePlatform.Android )
        {
            using (dbconn = new SqliteConnection(_sqlDBLocation))
            {
                dbconn.Open(); //Open connection to the database.
                dbcmd = dbconn.CreateCommand();

                string grabQID = QID;
    
                sqlQuery = string.Format("UPDATE DailyQuestionnaireResults SET FinalScore = \"{0}\" WHERE QID = \"{1}\"", value, grabQID); // update table column
                print("Executing query in" + gameObject.name);
                Debug.Log("ReadyPlayerMe Logged...");
    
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

                string grabQID = QID;

                sqlQuery = string.Format("UPDATE DailyQuestionnaireResults SET FinalScore = \"{0}\" WHERE QID = \"{1}\"", value, grabQID); // update table column
                print("Executing query in" + gameObject.name);
                Debug.Log("ReadyPlayerMe Logged...");

                dbcmd.CommandText = sqlQuery;
                dbcmd.ExecuteScalar();
                dbconn.Close();
            }
        }
        
        Debug.Log("Insert Done...");
    }

    public void combine_Total() // combine the questionnaire scores --> Total Value
    {   
        if ( Application.platform == RuntimePlatform.Android )
        {
            using (dbconn = new SqliteConnection(_sqlDBLocation))
            {
                dbconn.Open(); //Open connection to the database.
                IDbCommand dbcmd = dbconn.CreateCommand();
                string sqlQuery = "SELECT Q1, Q2, Q3, Q4, Q5, Q6, Q7, Q8" + " from DailyQuestionnaireResults ORDER BY ROWID DESC LIMIT 1;";// table name
                dbcmd.CommandText = sqlQuery;
                IDataReader reader = dbcmd.ExecuteReader();
                while (reader.Read())
                {
                    A1 = reader.GetString(0);
                    A2 = reader.GetString(1);
                    A3 = reader.GetString(2);
                    A4 = reader.GetString(3);
                    A5 = reader.GetString(4);
                    A6 = reader.GetString(5);
                    A7 = reader.GetString(6);
                    A8 = reader.GetString(7);
                }
                
                reader.Close();
                reader = null;
                dbcmd.Dispose();
                dbcmd = null;
                dbconn.Close();
		    	
                int A1int = int.Parse(A1);
                int A2int = int.Parse(A2);
                int A3int = int.Parse(A3);
                int A4int = int.Parse(A4);
                int A5int = int.Parse(A5);
                int A6int = int.Parse(A6);
                int A7int = int.Parse(A7);
                int A8int = int.Parse(A8);

                TotalInt = A1int + A2int + A3int + A4int + A5int + A6int + A7int + A8int;
                Debug.Log(TotalInt);
                Total = TotalInt.ToString();
            }
        }
        else
        {
            using (dbconn = new SqliteConnection(conn))
            {
                dbconn.Open(); //Open connection to the database.
                IDbCommand dbcmd = dbconn.CreateCommand();
                string sqlQuery = "SELECT Q1, Q2, Q3, Q4, Q5, Q6, Q7, Q8" + " from DailyQuestionnaireResults ORDER BY ROWID DESC LIMIT 1;";// table name
                dbcmd.CommandText = sqlQuery;
                IDataReader reader = dbcmd.ExecuteReader();
                while (reader.Read())
                {
                    A1 = reader.GetString(0);
                    A2 = reader.GetString(1);
                    A3 = reader.GetString(2);
                    A4 = reader.GetString(3);
                    A5 = reader.GetString(4);
                    A6 = reader.GetString(5);
                    A7 = reader.GetString(6);
                    A8 = reader.GetString(7);
                }
                
                reader.Close();
                reader = null;
                dbcmd.Dispose();
                dbcmd = null;
                dbconn.Close();
		    	
                int A1int = int.Parse(A1);
                int A2int = int.Parse(A2);
                int A3int = int.Parse(A3);
                int A4int = int.Parse(A4);
                int A5int = int.Parse(A5);
                int A6int = int.Parse(A6);
                int A7int = int.Parse(A7);
                int A8int = int.Parse(A8);

                TotalInt = A1int + A2int + A3int + A4int + A5int + A6int + A7int + A8int;
                Debug.Log(TotalInt);
                Total = TotalInt.ToString();
            }       
        }
    }

    //Read All Data For To Database
    public void read_PrevTotal()
    {   
        if ( Application.platform == RuntimePlatform.Android )
        {
            using (dbconn = new SqliteConnection(_sqlDBLocation))
            {
                dbconn.Open(); //Open connection to the database.
                IDbCommand dbcmd = dbconn.CreateCommand();
                string sqlQuery = "SELECT FinalScore" + " from DailyQuestionnaireResults ORDER BY ROWID DESC LIMIT 2;";// table name
                dbcmd.CommandText = sqlQuery;
                IDataReader reader = dbcmd.ExecuteReader();
                while (reader.Read())
                {
                    T2 = reader.GetString(0);
                }
                
                reader.Close();
                reader = null;
                dbcmd.Dispose();
                dbcmd = null;
                dbconn.Close();
                
                LastTotalInt = int.Parse(T2);
                Debug.Log("Last Total: " + LastTotalInt);

                GotTotal = true;
            }  
        }
        else
        {
            using (dbconn = new SqliteConnection(conn))
            {
                dbconn.Open(); //Open connection to the database.
                IDbCommand dbcmd = dbconn.CreateCommand();
                string sqlQuery = "SELECT FinalScore" + " from DailyQuestionnaireResults ORDER BY ROWID DESC LIMIT 2;";// table name
                dbcmd.CommandText = sqlQuery;
                IDataReader reader = dbcmd.ExecuteReader();
                while (reader.Read())
                {
                    T2 = reader.GetString(0);
                }
                
                reader.Close();
                reader = null;
                dbcmd.Dispose();
                dbcmd = null;
                dbconn.Close();
                
                LastTotalInt = int.Parse(T2);
                Debug.Log("Last Total: " + LastTotalInt);

                GotTotal = true;
            }      
        }
    }

    //Read All Data For To Database
    public void read_CurrentTotal()
    {   
        if ( Application.platform == RuntimePlatform.Android )
        {
            using (dbconn = new SqliteConnection(_sqlDBLocation))
            {
                dbconn.Open(); //Open connection to the database.
                IDbCommand dbcmd = dbconn.CreateCommand();
                string sqlQuery = "SELECT FinalScore" + " from DailyQuestionnaireResults ORDER BY ROWID DESC LIMIT 1;";// table name
                dbcmd.CommandText = sqlQuery;
                IDataReader reader = dbcmd.ExecuteReader();
                while (reader.Read())
                {
                    T1 = reader.GetString(0);
                }
                
                reader.Close();
                reader = null;
                dbcmd.Dispose();
                dbcmd = null;
                dbconn.Close();

                TotalInt = int.Parse(T1);
                Debug.Log("Current Total: " + TotalInt);

                read_PrevTotal();
            }
        }
        else
        {
            using (dbconn = new SqliteConnection(conn))
            {
                dbconn.Open(); //Open connection to the database.
                IDbCommand dbcmd = dbconn.CreateCommand();
                string sqlQuery = "SELECT FinalScore" + " from DailyQuestionnaireResults ORDER BY ROWID DESC LIMIT 1;";// table name
                dbcmd.CommandText = sqlQuery;
                IDataReader reader = dbcmd.ExecuteReader();
                while (reader.Read())
                {
                    T1 = reader.GetString(0);
                }
                
                reader.Close();
                reader = null;
                dbcmd.Dispose();
                dbcmd = null;
                dbconn.Close();

                TotalInt = int.Parse(T1);
                Debug.Log("Current Total: " + TotalInt);

                read_PrevTotal();
            }      
        }
    }   
}
