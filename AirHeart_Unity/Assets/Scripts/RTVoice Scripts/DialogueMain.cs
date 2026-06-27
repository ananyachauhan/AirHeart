using UnityEngine;
using Crosstales.RTVoice;
using Crosstales.RTVoice.Model;
using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;
using System.Linq;

/// <summary>
/// Simple example to demonstrate the basic usage of RT-Voice.
/// </summary>
public class DialogueMain : MonoBehaviour
{
   // public TextAsset DialogueText;
   public string Culture = "en";
   public string AgentGender; // grab from sql db
   private Crosstales.RTVoice.Model.Enum.Gender Gender;
   public bool SpeakWhenReady;
   private string uid; //Unique id of the speech
   public LevelControl DialogueController;
   
   [Tooltip("Text field to display the results of streaming.")]
   public TextMeshProUGUI ResultsFieldPassive;
   public TextMeshProUGUI ResultsFieldActiveAgent;
   public TextMeshProUGUI ResultsFieldActiveUser;
   public SQLconnect dbConnect;
   [HideInInspector] public string textToTypeA = "";
   public bool Running;
   public string AgentName;
   private bool playingA;
   private bool playingB;
   public bool play = false; // plays agent dialogue
   public bool check = false; // checks user input
   public int[] DialogueNumberA;
   public int[] DialogueNumberB;
   public int[] DialogueNumberC;
   public int[] DialogueNumberD;
   public DialogueObject[] DialoguePassiveAgent;
   [HideInInspector] public DialogueObject passiveAgentDialogue;
   [HideInInspector] public bool callActive = false;
   [HideInInspector] public bool callPassive = false;
   public AudioSource RPMaudio;
   public AudioRecorder MicrophoneControl;
   public SpeechRecognizer DialogueRecognizer;

   public void NextButton()
   {
      SceneManager.LoadScene(dbConnect.NextLevel);
      Debug.Log("loading next scene: " + dbConnect.NextLevel);
   }

   private void Update()
   {

      if (play) // This variable is continually being populated over multiple frames -- don't check for null
         {
            MicrophoneControl.OnStop(); // Turn off Mic

            DialogueController.MicrophoneOn.enabled = false; // Turns off red mic --> Agent Talking
            Debug.Log("Microphone is turned off");

            Debug.Log(" play=true in Update");
            play = false;

            // Turn User Text Off
            ResultsFieldActiveUser.enabled = false;
   
            // Turn Agent Text On
            ResultsFieldActiveAgent.enabled = true;
         }

      if (check)
      {
         // check that clip is not playing
         Debug.Log("Agent Speech has finished -- check=true in update");
         check = false;

         // Start listening...
         DialogueController.MicrophoneOn.enabled = true; // Turns on red mic --> Agent Listening
         Debug.Log("Microphone is turned on");

         // Turn User Text On
         ResultsFieldActiveUser.enabled = true;

         // Turn Agent Text Off
         ResultsFieldActiveAgent.enabled = false;

         ResultsFieldActiveUser.text = "";

         // Turn on User Input
         MicrophoneControl.OnStart();
      }

      if (DialogueRecognizer.readyR)
      {
         DialogueRecognizer.readyR = false;
         StartCoroutine(ShowUserResult());
      }
      
   }

   private IEnumerator ShowUserResult()
   {
      MicrophoneControl.OnStop(); // Turn Off User Input

      DialogueController.MicrophoneOn.enabled = false; // Turns off red mic --> Agent Talking
      Debug.Log("Microphone is turned off");

      // Prints this single string in the text box
      ResultsFieldActiveUser.text = DialogueRecognizer.UserResult;
      Debug.Log("ResultsFieldActiveUser.text : " + ResultsFieldActiveUser.text);
      
      DialogueController.headnodAnim.Invoke(); 
      Debug.Log("Head Nod Invoked");

      DialogueController.emoterEventPositive.Invoke();
      Debug.Log("Positive Expression Invoked");

      DialogueController.a.Invoke(); // Inserts User Statement into ConversationData
      Debug.Log("readyR=true; Answer is Invoked");

      yield return new WaitForSeconds(3);

      playingA = true;

      StartCoroutine(DialogueRecognizer.ClearData());

      yield return null;
   }

   public IEnumerator PassiveDialogueSequence(TMP_Text textLabel, string[] dialogueArray) // Iterates through multiple lines of dialogue in the passive condition
   {
      if (!Running)
      {
         Running = true;
         playingA = false;

         int index = 0;

         // dialogueArray[0] = "Hello, " + dbConnect.NameFreaders + " my name is " + AgentName + " your personal virtual agent.";
         dialogueArray[0] = "Hello! My name is" + AgentName + " your personal virtual agent.";

         while (Running && index < dialogueArray.Length)
         {
            yield return null;

            if (index < dialogueArray.Length)
            {
               textToTypeA = dialogueArray[index];

               Speak(textToTypeA);

               // Prints this single string in the text box
               textLabel.text = textToTypeA;
               Debug.Log("textToType: " + textToTypeA);
            }

            do
            {
               yield return null;
            } while (!playingA && Running);

            do
            {
               yield return null;
            } while (playingA && Running);

            textToTypeA = string.Empty;

            yield return null;

            index++;

            // if (index >= dialogueArray.Length)
            // {
            //    turnOffAgent = true;
            // }
         }

         Running = false;
      }
   }

   public IEnumerator ActiveDialogueSequence(string[] dialogueArrayA) // Iterates through multiple lines of dialogue while conversing with the user
   {  
      if (!Running)
      {
         Running = true;
         playingA = false; // Agent
         playingB = false; // User

         int index = 0;

         dialogueArrayA[0] = "Hello, " + dbConnect.NameFreaders + " my name is " + AgentName + " your personal virtual agent. Please speak when the on screen microphone is red.";

         while (Running && index < dialogueArrayA?.Length)
         {
            yield return null;

            if (index < dialogueArrayA?.Length) // Agent starts the conversation
            {  
               play = true;

               if (dialogueArrayA[index] == dialogueArrayA[0])
               {  
                  DialogueController.emoterEventPositive.Invoke();
                  Debug.Log("Positive Emoter Invoked");

                  DialogueController.waveAnim.Invoke(); 
                  Debug.Log("Wave Invoked");
               }

               else
               {
                  DialogueController.gestureAnim.Invoke(); 
                  Debug.Log("Gestures Invoked");
               }

               textToTypeA = dialogueArrayA[index];

               Speak(textToTypeA);

               ResultsFieldActiveAgent.text = textToTypeA;
               Debug.Log("ResultsFieldActiveAgent.text : " + ResultsFieldActiveAgent.text);
            }

            do
            {
               yield return null;
            } while (!playingA && Running);

            do
            {
               yield return null;
            } while (playingA && Running);

            textToTypeA = string.Empty;

            yield return null;

            if (Running) // User Speaking
            {
               if (DialogueController.moduleType == "A")
               {
                  if (DialogueNumberA.Contains(index))
                  {
                     DialogueController.q.Invoke(); // Inserts Agent Statement into DummyQ
                     check = true;
                     playingA = false;
                     Debug.Log("playingA=false and check=true, wait for user input");
                  }

                  else
                  {
                     check = false;
                     playingA = true;
                     Debug.Log("playingA=true and check=false, continue to next dialogue statement");
                  }
               }

               if (DialogueController.moduleType == "B")
               {
                  if (DialogueNumberB.Contains(index))
                  {
                     DialogueController.q.Invoke(); // Inserts Agent Statement into DummyQ
                     check = true;
                     playingA = false;
                     Debug.Log("playingA=false and check=true, wait for user input");
                  }
   
                  else
                  {
                     check = false;
                     playingA = true;
                     Debug.Log("playingA=true and check=false, continue to next dialogue statement");
                  }
               }

               if (DialogueController.moduleType == "C")
               {
                  if (DialogueNumberC.Contains(index))
                  {
                     DialogueController.q.Invoke(); // Inserts Agent Statement into DummyQ
                     check = true;
                     playingA = false;
                     Debug.Log("playingA=false and check=true, wait for user input");
                  }
   
                  else
                  {
                     check = false;
                     playingA = true;
                     Debug.Log("playingA=true and check=false, continue to next dialogue statement");
                  }
               }

               if (DialogueController.moduleType == "D")
               {
                  if (DialogueNumberD.Contains(index))
                  {
                     DialogueController.q.Invoke(); // Inserts Agent Statement into DummyQ
                     check = true;
                     playingA = false;
                     Debug.Log("playingA=false and check=true, wait for user input");
                  }
   
                  else
                  {
                     check = false;
                     playingA = true;
                     Debug.Log("playingA=true and check=false, continue to next dialogue statement");
                  }
               }
               
               do
               {
                  yield return null;
               } while (!playingA && Running);

            }

            index++;

            // if (index >= dialogueArrayA.Length)
            // {
            //    turnOffAgent = true;
            // }

         }

         Running = false;
      }

      // At this point, start the next level.
   }

   private void OnEnable() // Signals Enabling of Speech
   {
      // Subscribe event listeners
      Speaker.Instance.OnVoicesReady += voicesReady;
      Speaker.Instance.OnSpeakStart += speakStart;
      Speaker.Instance.OnSpeakComplete += speakComplete;
   }

   private void OnDisable() // Signals Disabling of Speech
   {
      if (Speaker.Instance != null)
      {
         // Unsubscribe event listeners
         Speaker.Instance.OnVoicesReady -= voicesReady;
         Speaker.Instance.OnSpeakStart -= speakStart;
         Speaker.Instance.OnSpeakComplete -= speakComplete;
      }
   }

   public void Speak(string SeparateDialogue) // Defines what is said during Agent Speech
   {
      

      if (AgentGender == "male") // Defines male voice
      {
         Gender = Crosstales.RTVoice.Model.Enum.Gender.MALE;
         Debug.Log(Gender + " voice");
      }

      if (AgentGender == "female") // Defines female voice
      {
         Gender = Crosstales.RTVoice.Model.Enum.Gender.FEMALE;
         Debug.Log(Gender + " voice");
      }

      uid = Speaker.Instance.Speak(SeparateDialogue, RPMaudio, Speaker.Instance.VoiceForGender(Gender, Culture), SpeakWhenReady, 1.15f); //Speak (audio file) with the first voice matching the given culture
      // Debug.Log("Dialogue: " + SeparateDialogue);
   }

   public void voicesReady() // Public Bool --> If checked, agent starts dialogue
   {
      Debug.Log($"RT-Voice: {Speaker.Instance.Voices.Count} voices are ready to use!");

      if (SpeakWhenReady) //Speak after the voices are ready
      {
         Debug.Log("SpeakWhenReady: " + SpeakWhenReady);

         StartCoroutine(PassiveDialogueSequence(ResultsFieldPassive, passiveAgentDialogue.Dialogue));
         Debug.Log("Passive Dialogue Initiated");

         // if (callPassive == true) // If it is a passive condition --> choose the passive dialogue
         // {
         //    StartCoroutine(PassiveDialogueSequence(ResultsFieldPassive, dbConnect.passiveAgentDialogue.Dialogue));
         //    Debug.Log("Passive Dialogue Initiated");
         // }

         // if (callActive == true) // If it is an active condition --> choose the active dialogue
         // {
         //    StartCoroutine(ActiveDialogueSequence(dbConnect.activeAgentDialogue.Dialogue));
         //    Debug.Log("Active Dialogue Initiated");
         // }
      }
         
   }

   private void speakStart(Wrapper wrapper) // Starts Agent Speech
   {
      if (wrapper.Uid == uid) //Only write the log message if it's "our" speech
         playingA = true;

         Debug.Log($"RT-Voice: speak started: {wrapper}");
   }

   private void speakComplete(Wrapper wrapper) // Signals end of Agent Speech
   {
      if (wrapper.Uid == uid) //Only write the log message if it's "our" speech
         playingA = false;
         Debug.Log($"RT-Voice: speak completed: {wrapper}");
   }
}
// © 2022-2023 crosstales LLC (https://www.crosstales.com)