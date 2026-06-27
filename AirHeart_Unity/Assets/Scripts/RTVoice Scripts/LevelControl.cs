using UnityEngine;
using Crosstales.RTVoice;
using Crosstales.RTVoice.Model;
using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine.UI;

public class LevelControl : MonoBehaviour
{
    [HideInInspector] public UnityEvent emoterEventNeutral;
    [HideInInspector] public UnityEvent emoterEventPositive;
    [HideInInspector] public UnityEvent emoterEventNegative;
    [HideInInspector] public UnityEvent a;
    [HideInInspector] public UnityEvent q;
    [HideInInspector] public UnityEvent waveAnim;
    [HideInInspector] public UnityEvent gestureAnim;
    [HideInInspector] public UnityEvent headnodAnim;
    [HideInInspector] public UnityEvent defineOutput;
    public emoterControl emoteInvoke;
    public animDriver animatorCtrl;
    public DialogueMain MainScript;
    [HideInInspector] public GameObject AgentBody;
    public GameObject AgentRig;
    public GameObject PassiveCanvas;
    public GameObject ActiveCanvas;
    public SQLconnect script;
    [HideInInspector] public string userName;
    [HideInInspector] public string moduleType;
    [HideInInspector] public string conditionType;
    [HideInInspector] public bool PassiveAgent = false;
    [HideInInspector] public bool ActiveAgent = false;
    // public RandomBackground BackgroundPicker;
    public GameObject MicrophoneGroup;
    public Image MicrophoneOn;
    
    void Start()
    {
        // DefineLevel();
        // Debug.Log("DefineLevel Called");

        gestureAnim.AddListener(TriggerGestureAnim);
        Debug.Log("Gesture Trigger Event Listener Added");

        headnodAnim.AddListener(TriggerHeadNodAnim);
        Debug.Log("Head Nod Trigger Event Listener Added");

        waveAnim.AddListener(TriggerWaveAnim);
        Debug.Log("Wave Trigger Event Listener Added");       

        emoterEventNeutral.AddListener(TriggerEmote);
        Debug.Log("Neutral Emote Event Listener Added");

        emoterEventPositive.AddListener(PosTriggerEmote);
        Debug.Log("Positive Emote Event Listener Added"); 

        emoterEventNegative.AddListener(NegTriggerEmote);
        Debug.Log("Negative Emote Event Listener Added");

        q.AddListener(TriggerQuestion);
        Debug.Log("question Listener Added");  

        a.AddListener(TriggerAnswer);
        Debug.Log("answer Listener Added");
    }

    // Update is called once per frame
    void Update()
    {
        // if (PassiveAgent == true)
        // {
        //     PassiveAgent = false;

        //     MainScript.voicesReady();

        //     PassiveCanvas.SetActive(true);

        //     AgentBody.SetActive(false);
        //     AgentRig.SetActive(false);
        //     MicrophoneGroup.SetActive(false);
        //     Debug.Log("Passive Agent enabled");
        // }

        // if (ActiveAgent == true)
        // {
        //     ActiveAgent = false;

        //     MainScript.voicesReady();

        //     PassiveCanvas.SetActive(false);

        //     AgentBody.SetActive(true);
        //     AgentRig.SetActive(true);
        //     MicrophoneGroup.SetActive(true);
        //     Debug.Log("Active Agent enabled");
        // }       
    }

    // public void DefineLevel()
    // {

    //     if (script.CurrentLevel == "1")
    //     {
    //         moduleType = script.Level01Reader; // current condition = script.Level01Reader
    //         Debug.Log("moduleType: " + moduleType);

    //         conditionType = script.Level01ReaderC; // current module = script.Level01Reader
    //         Debug.Log("conditionType: " + conditionType);

    //         CheckLevelCondition();
    //     }

    //     if (script.CurrentLevel == "2")
    //     {
    //         moduleType = script.Level02Reader; // current condition = script.Level02Reader
    //         Debug.Log("moduleType: " + moduleType);

    //         conditionType = script.Level02ReaderC; // current module = script.Level02Reader
    //         Debug.Log("conditionType: " + conditionType);

    //         CheckLevelCondition();     
    //     }

    //     if (script.CurrentLevel == "3")
    //     {
    //         moduleType = script.Level03Reader; // current condition = script.Level03Reader
    //         Debug.Log("moduleType: " + moduleType);

    //         conditionType = script.Level03ReaderC; // current module = script.Level03Reader
    //         Debug.Log("conditionType: " + conditionType);

    //         CheckLevelCondition();
    //     }

    //     if (script.CurrentLevel == "4")
    //     {
    //         moduleType = script.Level04Reader; // current condition = script.Level04Reader
    //         Debug.Log("moduleType: " + moduleType);

    //         conditionType = script.Level04ReaderC; // current module = script.Level0Reader
    //         Debug.Log("conditionType: " + conditionType);

    //         CheckLevelCondition();

    //     }
    // }

    // public void CheckModulePassive() // Check the Passive Modules --> Dialogue and Background Type
    // {
    //         if (moduleType == "A")
    //         {
    //             script.passiveAgentDialogue = script.DialoguePassiveAgent[0]; // Select the first option
    //             Debug.Log(script.passiveAgentDialogue);

    //             BackgroundPicker.GenerateBackground(0);
    //             Debug.Log("Background A Selected");

    //         }     

    //         if (moduleType == "B")
    //         {
    //             script.passiveAgentDialogue = script.DialoguePassiveAgent[1]; // Select the first option
    //             Debug.Log(script.passiveAgentDialogue);

    //             BackgroundPicker.GenerateBackground(1);
    //             Debug.Log("Background B Selected");

    //         }

    //         if (moduleType == "C")
    //         {
    //             script.passiveAgentDialogue = script.DialoguePassiveAgent[2]; // Select the first option
    //             Debug.Log(script.passiveAgentDialogue);

    //             BackgroundPicker.GenerateBackground(2);
    //             Debug.Log("Background C Selected");

    //         }

    //         if (moduleType == "D")
    //         {
    //             script.passiveAgentDialogue = script.DialoguePassiveAgent[3]; // Select the first option
    //             Debug.Log(script.passiveAgentDialogue);

    //             BackgroundPicker.GenerateBackground(3);
    //             Debug.Log("Background D Selected");

    //         }
    // }

    // public void CheckModuleActive() // Check the Active Modules --> Dialogue and Background Type
    // {
    //         if (moduleType == "A")
    //         {
    //             script.activeAgentDialogue = script.DialogueActiveAgent[0]; // Select the Agent Dialogue
    //             Debug.Log(script.activeAgentDialogue);

    //             BackgroundPicker.GenerateBackground(0);
    //             Debug.Log("Background A Selected");

    //         }     

    //         if (moduleType == "B")
    //         {
    //             script.activeAgentDialogue = script.DialogueActiveAgent[1]; // Select the Agent Dialogue
    //             Debug.Log(script.activeAgentDialogue);

    //             BackgroundPicker.GenerateBackground(1);
    //             Debug.Log("Background B Selected");

    //         }

    //         if (moduleType == "C")
    //         {
    //             script.activeAgentDialogue = script.DialogueActiveAgent[2]; // Select the Agent Dialogue
    //             Debug.Log(script.activeAgentDialogue);

    //             BackgroundPicker.GenerateBackground(2);
    //             Debug.Log("Background C Selected");

    //         }

    //         if (moduleType == "D")
    //         {
    //             script.activeAgentDialogue = script.DialogueActiveAgent[3]; // Select the Agent Dialogue
    //             Debug.Log(script.activeAgentDialogue);

    //             BackgroundPicker.GenerateBackground(3);
    //             Debug.Log("Background D Selected");

    //         }
    // }

    public void CheckLevelCondition() // Check if the level condition is active or passive
    {
        if (conditionType == "P")
        {
            PassiveAgent = true;
            MainScript.callPassive = true;

            // CheckModulePassive();
        }

        if (conditionType == "A")
        {
            ActiveAgent = true;
            MainScript.callActive = true;

            // CheckModuleActive();
        }
    }

    public void TriggerGestureAnim()
    {
        animatorCtrl.GestureAnim();
    }

    public void TriggerHeadNodAnim()
    {
        animatorCtrl.HeadNodAnim();
    }

    public void TriggerWaveAnim()
    {
        animatorCtrl.WaveAnim();
    }

    public void TriggerEmote()
    {
        emoteInvoke.EmoterController();
    }

    public void PosTriggerEmote()
    {
        emoteInvoke.PosEmoterController();
    }

    public void NegTriggerEmote()
    {
        emoteInvoke.NegEmoterController();
    }

    public void TriggerQuestion()
    {
        Debug.Log("TriggerQuestion Function");
        script.question_text_insert();
    }

    public void TriggerAnswer()
    {
        headnodAnim.Invoke();
        Debug.Log("Head Nod Event is Invoked");

        Debug.Log("TriggerAnswer Function");
        script.answer_text_insert();
    }

    public void GetUserName()
    {
        userName = script.NameFreaders;
        Debug.Log("User Name: " + userName);
    }
}
