using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UnityEditor;
using SpeechRecognitionSystem;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.Events;

public class SpeechRecognizer : MonoBehaviour 
{
    [HideInInspector] public string result;
    [HideInInspector] public string part;
    [HideInInspector] public List<string> FinalResult = new List<string>();
    [HideInInspector] public string ResultStr = " ";
    [HideInInspector] public string UserResult;
    [HideInInspector] public bool readyR = false;
    [HideInInspector] public float wait;
    [HideInInspector] public bool timerIsRunning = false;
    [HideInInspector] public bool stopListening = false;
    [HideInInspector] public bool CanClearData = false;
    private bool waitDone = false;
    // public string LanguageModelDirPath = "SpeechRecognitionSystem/model/english_large";
    public string LanguageModelDirPath = "SpeechRecognitionSystem/model/english_small";
    private bool isWaiting = false;
    private bool doneWaiting = false;

    public void OnDataProviderReady( IAudioProvider audioProvider ) {
        if ( Application.platform == RuntimePlatform.Android ) {
            if ( !Permission.HasUserAuthorizedPermission( Permission.ExternalStorageWrite ) ) {
                Permission.RequestUserPermission( Permission.ExternalStorageWrite );
            }
        }
        _audioProvider = audioProvider;
    }

    [System.Serializable]
    public class MessageEvent : UnityEvent<string> { }

    public MessageEvent LogMessageReceived = new MessageEvent( );
    public MessageEvent PartialResultReceived = new MessageEvent( );
    public MessageEvent ResultReceived = new MessageEvent( );

    private void onLanguageModelCopyComplete( string modelDirPath ) {
        if ( !String.IsNullOrEmpty( modelDirPath ) ) {
            _languageModelWasCopied = Directory.Exists( modelDirPath );
            _absoluteLanguageModelDirPath = modelDirPath;
            
        }
        else {
            LogMessageReceived?.Invoke( "Error on copying streaming assets" );
        }
    }

    #region initialization management
    private void tryDeinitSpeechRecognizer( ) {
        var languageModelNeed2Update = !_absoluteLanguageModelDirPath.Contains( LanguageModelDirPath );
        var frequencyNeed2Update = _audioProvider != null &&
            _sr != null &&
            _sr.Frequency != _audioProvider.Frequency;

        if ( languageModelNeed2Update ) {
            _languageModelWasCopied = false;
            _copyRequested = false;
        }
        if ( languageModelNeed2Update || frequencyNeed2Update ) {
            _init = false;
            _running = false;

            if ( _sr != null ) {
                _sr.Dispose( );
                _sr = null;
            }
        }
    }

    private void tryToInitLanguageModel( ) {
        if ( !_languageModelWasCopied ) {
            if ( Application.platform == RuntimePlatform.Android ) {
                if ( !_copyRequested && Permission.HasUserAuthorizedPermission( Permission.ExternalStorageWrite ) ) {
                    copyAssets2ExternalStorage( LanguageModelDirPath );
                    _copyRequested = true;
                }
            }
            else {
                onLanguageModelCopyComplete( Application.streamingAssetsPath + "/" + LanguageModelDirPath );
            }
        }
    }

    private void tryToInitSpeechRecognizer( ) {
        if ( !_init && 
            _languageModelWasCopied &&
            _audioProvider != null ) {

            if ( _sr == null ) {
                _sr = new SpeechRecognitionSystem.SpeechRecognizer( );
            }
            _sr.Frequency = _audioProvider.Frequency;

            _init = _sr.Init( _absoluteLanguageModelDirPath );

            if ( _init ) {
                LogMessageReceived?.Invoke( "The SRS plugin is ready to work..." );

                _running = true;
                Task.Run( processing ).ConfigureAwait( false );
            }
            else {
                LogMessageReceived?.Invoke( "Error on init SRS plugin. Check 'Language model dir path'\n" + _absoluteLanguageModelDirPath );
            }
        }
    }
    #endregion

    private void onReceiveLogMess( string message ) {
        LogMessageReceived?.Invoke( message );
    }

    private void Update( ) 
    {
        tryDeinitSpeechRecognizer( );

        tryToInitLanguageModel( );

        tryToInitSpeechRecognizer( );

        if ( _init && _audioProvider != null ) 
        {
            var audioData = _audioProvider.GetData( );
            if ( audioData != null )
                _threadedBufferQueue.Enqueue( audioData );

            if ( _recognitionPartialResultsQueue.TryDequeue( out part ) ) 
            {
                if ( part != string.Empty )
                    PartialResultReceived?.Invoke( part );
                    
                    if ( string.IsNullOrWhiteSpace(part) == false ) // Indicates whether a specified string is null, empty, or consists only of white-space characters.
                    {
                        TimerPause(); // pause timer while user is speaking
                    }

            }

            if ( _recognitionFinalResultsQueue.TryDequeue( out result )) 
            {
                if ( result != string.Empty )
                    ResultReceived?.Invoke( result );
                    
                    FinalResult.Add(result); // Everytime the user speaks, add to this list
                    TimerReset(); // reset timer 
            }

        }

        if (isWaiting)
        {
            isWaiting = false;
            timerIsRunning = true;
            Debug.Log("if (isWaiting): " + wait);
        }

        if (timerIsRunning)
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

        if (waitDone)
        {
            waitDone = false;
            
            for (int i = 0; i < FinalResult.Count; i++) // for the length of the string, add to ResultStr
            {
                ResultStr = ResultStr + " " + FinalResult[i];
                Debug.Log("ResultStr: " + ResultStr);
            }

            StartCoroutine(SendResult());
        }
    }

    public void TimerPause()
    {
        timerIsRunning = false;
        Debug.Log("timer paused");
    }

    public void TimerReset()
    {
        if (!timerIsRunning)
        {
            timerIsRunning = true;
            wait = 1.0f;

            Debug.Log("Timer Restarted. wait = " + wait);
        }
    }

    public IEnumerator SendResult()
    {
        Debug.Log("Result is Sent");

        UserResult = ResultStr;
        Debug.Log("UserResult: " + UserResult);

        readyR = true;

        yield return UserResult;
    }

    public IEnumerator ClearData()
    {
        ResultStr = string.Empty; // Clear the ResultStr
        FinalResult.Clear(); /// Clear the List
        part = string.Empty; // Clear the upcoming part
        result = string.Empty; // Clear upcoming result

        yield return null;
    }
    

    private async Task processing( ) {
        while ( _running ) {
            float[ ] audioData;
            var isOk = _threadedBufferQueue.TryDequeue( out audioData );
            if ( isOk ) {
                int resultReady = _sr.AppendAudioData( audioData );
                if ( resultReady == 0 ) {
                    _recognitionPartialResultsQueue.Enqueue( _sr.GetPartialResult( )?.partial );
                }
                else {
                    _recognitionFinalResultsQueue.Enqueue( _sr.GetResult( )?.text );
                }
            }
            else {
                await Task.Delay( 100 );
            }
        }
    }

    private void OnDestroy( ) {
        tryDeinitSpeechRecognizer( );
    }

    private void copyAssets2ExternalStorage( string modelDirPath ) {
        if ( Application.platform == RuntimePlatform.Android ) {
            var javaUnityPlayer = new AndroidJavaClass( "com.unity3d.player.UnityPlayer" );
            var currentActivity = javaUnityPlayer.GetStatic<AndroidJavaObject>( "currentActivity" );
            var recognizerActivity = new AndroidJavaObject( "com.sss.unity_asset_manager.MainActivity", currentActivity );
            recognizerActivity.CallStatic( "setReceiverObjectName", this.gameObject.name );
            recognizerActivity.CallStatic( "setLogReceiverMethodName", "onReceiveLogMess" );
            recognizerActivity.CallStatic( "setOnCopyingCompleteMethod", "onLanguageModelCopyComplete" );
            if ( Permission.HasUserAuthorizedPermission( Permission.ExternalStorageWrite ) ) {
                LogMessageReceived?.Invoke( "Please wait until the files of language model are copied..." );
                recognizerActivity.Call( "tryCopyStreamingAssets2ExternalStorage", modelDirPath );
            }
        }
    }

    private SpeechRecognitionSystem.SpeechRecognizer _sr = null;
    private IAudioProvider _audioProvider = null;
    private bool _init = false;
    private bool _copyRequested = false;

    private readonly ConcurrentQueue<float[ ]> _threadedBufferQueue = new ConcurrentQueue<float[ ]>( );
    private readonly ConcurrentQueue<string> _recognitionPartialResultsQueue = new ConcurrentQueue<string>( );
    private readonly ConcurrentQueue<string> _recognitionFinalResultsQueue = new ConcurrentQueue<string>( );

    private bool _languageModelWasCopied = false;
    private string _absoluteLanguageModelDirPath = string.Empty;

    private bool _running = false;

}
