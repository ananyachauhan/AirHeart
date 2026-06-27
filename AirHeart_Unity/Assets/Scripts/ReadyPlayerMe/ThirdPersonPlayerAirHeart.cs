using ReadyPlayerMe.AvatarLoader;
using UnityEngine;
using Crosstales.RTVoice;
using Crosstales.RTVoice.Model;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;
using System.Linq;
using CrazyMinnow.SALSA;
using System.Collections.Generic;
using UnityEngine.UI;

namespace ReadyPlayerMe.QuickStart
{
    public class ThirdPersonPlayerAirHeart : MonoBehaviour
    {
        private readonly Vector3 avatarPositionOffset = new Vector3(0, -0.08f, 0);
        private string avatarUrl;
        private GameObject avatar;
        private AvatarObjectLoader avatarObjectLoader;
        private AvatarRenderLoader avatarRenderer;
        private AvatarRenderScene renderScene = AvatarRenderScene.FullbodyPortraitTransparent;
        private string[] blendShapeMeshList = {"mouthSmile"};
        private Dictionary<string, float> renderBlend = new Dictionary<string, float>
        {
            {"mouthSmile", 0.7f}
        };
        public AvatarConfig PreAvatarConfig;

        [SerializeField][Tooltip("Animator to use on loaded avatar")] 
        private RuntimeAnimatorController animatorController;

        [SerializeField][Tooltip("Preview avatar to display until avatar loads. Will be destroyed after new avatar is loaded")]
        private GameObject previewAvatar;
        public ThirdPersonController AnimControl;
        public ReadURL readURLfile;
        public string Culture = "en";
        [HideInInspector] public string AgentGender; // grab from sql db
        private Crosstales.RTVoice.Model.Enum.Gender Gender;
        public bool SpeakWhenReady;
        private string uid; //Unique id of the speech
        public TextMeshProUGUI ResultsFieldPassive;
        public TextMeshProUGUI ResultsFieldActiveAgent;
        public TextMeshProUGUI ResultsFieldActiveUser;
        public DialogueInsert dControl;
        public FC_Modules FCM;
        [HideInInspector] public string textToTypeA = "";
        public bool Running;
        [HideInInspector] public string AgentName;
        private bool playingA;
        private bool playingB;
        public bool play = false; // plays agent dialogue
        public bool check = false; // checks user input
        private bool NeedTextInput = false; // requires text input
        public GameObject TextInput;
        public TMP_InputField TextInputText;
        public int[] DialogueNumber; // Requires User Verbal Input
        public int[] PauseNumberActive; // Requires a Pause After -- Active
        public int[] PauseNumberPassive; // Requires a Pause After -- Passive
        public int[] TextNumber; // Requires User Text Input
        public int[] SeriousQuestion; // Requires Neutral Facial Expression
        public DialogueObject passiveAgentDialogue;
        public DialogueObject activeAgentDialogue;
        public DialogueObject openingAgentDialogue;
        private bool ConversationalCondition = false;
        private bool AnimatedCondition = false;
        public bool IntroCondition = false;
        public AudioRecorder MicrophoneControl;
        public SpeechRecognizer DialogueRecognizer;
        public GameObject Subtitles;
        private bool AgentReady = false;
        private string head = "Head";
        public Camera MainCam;
        private bool RemoveScreen = false;
        public GameObject LoadingScreen;
        private Emoter emoter;
        public GameObject LevelButton;
        private bool ButtonOn = false;
        private string UserName;
        Animation anim;
        public GameObject MicrophoneOn; // Red Microphone --> used during active condition
        public GameObject EntireMic; // Entire Microphone --> turned off during passive condition
        private bool isBC = false;
        public GameObject renderPanel; // render (image) of avatar (non-animated condition)
        public bool TextSent = false;
        [HideInInspector] public string LevelName;
        private void Start()
        {
            LevelName = SceneManager.GetActiveScene().name;

            avatarObjectLoader = new AvatarObjectLoader();
            avatarObjectLoader.OnCompleted += OnLoadCompleted;
            avatarObjectLoader.OnFailed += OnLoadFailed;
            avatarObjectLoader.AvatarConfig = PreAvatarConfig; // Load in the Avatar Configuration (assign blendshapes)
            
            avatarRenderer = new AvatarRenderLoader();
            avatarRenderer.OnCompleted = Completed;
            avatarRenderer.OnFailed = Fail;

            if (previewAvatar != null)
            {
                previewAvatar.SetActive(true);
                Subtitles.SetActive(false);
            }           

            LoadingScreen.SetActive(true);
            LevelButton.SetActive(false);
            TextInput.SetActive(false);
        }

        private void Update()
        {

            if (ButtonOn)
            {
               ButtonOn = false;
               LevelButton.SetActive(true);
               MicrophoneOn.SetActive(false);
               EntireMic.SetActive(false);
            }

            if (RemoveScreen)
            {
               RemoveScreen = false;
               LoadingScreen.SetActive(false);
            }

            if (AgentReady) // Start RTVoice
            {
               // Subscribe event listeners
               AgentReady = false;
               Speaker.Instance.OnVoicesReady += voicesReady;
               Speaker.Instance.OnSpeakStart += speakStart;
               Speaker.Instance.OnSpeakComplete += speakComplete;
            }

            if (readURLfile.ready)
            {
                readURLfile.ready = false;

                if (readURLfile.URLreader != string.Empty)
                {

                  AgentName = readURLfile.VH_Namereader;
                  AgentGender = readURLfile.VH_Genderreader;
                  UserName = readURLfile.User_Namereader;
                  Debug.Log("ConditionTypeReader = " + readURLfile.ConditionTypeReader);

                  if (readURLfile.ConditionTypeReader == "1") // Conversational x Animated
                  {
                     Debug.Log("ConditionType = " + readURLfile.ConditionTypeReader);

                     LoadAvatar(readURLfile.URLreader); // Animated
                     AnimatedCondition = true;
                     ConversationalCondition = true; // Conversational
                     EntireMic.SetActive(true); // Conversational Uses Mic

                  }

                  if (readURLfile.ConditionTypeReader == "2") // Non-Conversational x Animated
                  {
                     Debug.Log("ConditionType = " + readURLfile.ConditionTypeReader);

                     LoadAvatar(readURLfile.URLreader); // Animated
                     AnimatedCondition = true;
                     ConversationalCondition = false; // Non-Conversational
                     EntireMic.SetActive(false); // Non-Conversational doesn't use Mic

                  }

                  if (readURLfile.ConditionTypeReader == "3") // Conversational x Non-Animated
                  {
                     Debug.Log("ConditionType = " + readURLfile.ConditionTypeReader);

                     LoadRender(readURLfile.URLreader); // Non-Animated
                     AnimatedCondition = false;
                     ConversationalCondition = true; // Conversational
                     EntireMic.SetActive(true); // Conversational Uses Mic

                  }

                  if (readURLfile.ConditionTypeReader == "4") // Non-Conversational x Non-Animated
                  {
                     Debug.Log("ConditionType = " + readURLfile.ConditionTypeReader);

                     LoadRender(readURLfile.URLreader); // Non-Animated
                     AnimatedCondition = false;
                     ConversationalCondition = false; // Non-Conversational
                     EntireMic.SetActive(false); // Non-Conversational doesn't use Mic

                  }

               }
              
            }

            if (play) // This variable is continually being populated over multiple frames -- don't check for null
            {
               Debug.Log(" play=true in Update");
               play = false;

               MicrophoneControl.OnStop(); // Turn off Mic

               MicrophoneOn.SetActive(false); // Turns off red mic --> Agent Talking
               Debug.Log("Microphone is turned off");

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
               MicrophoneOn.SetActive(true); // Turns on red mic --> Agent Listening
               Debug.Log("Microphone is turned on");

               // Turn User Text On
               ResultsFieldActiveUser.enabled = true;

               // Turn Agent Text Off
               ResultsFieldActiveAgent.enabled = false;

               ResultsFieldActiveUser.text = "";

               // Turn on User Input
               MicrophoneControl.OnStart();
            }

            if (NeedTextInput)
            {
               NeedTextInput = false;

               TextInputText.text = string.Empty; // Empty the previous text

               TextInput.SetActive(true);

               // Turn User Text On
               ResultsFieldActiveUser.enabled = true;

               // Turn Agent Text Off
               ResultsFieldActiveAgent.enabled = false;

               ResultsFieldActiveUser.text = "";

            }

            if (DialogueRecognizer.readyR)
            {
               DialogueRecognizer.readyR = false;
               StartCoroutine(ShowUserResult());
               Debug.Log("readyR=true -- Answer is complete");
            }

            if (TextSent)
            {
               TextSent = false;
               StartCoroutine(ShowUserText());
            }
        }

        private IEnumerator ShowUserResult()
        {
           MicrophoneControl.OnStop(); // Turn Off User Input

           MicrophoneOn.SetActive(false); // Turns off red mic --> Agent Talking
           Debug.Log("Microphone is turned off");

           // Prints this single string in the text box
           ResultsFieldActiveUser.text = DialogueRecognizer.UserResult;
           Debug.Log("ResultsFieldActiveUser.text : " + ResultsFieldActiveUser.text);

           dControl.insert_function(ResultsFieldActiveAgent.text, ResultsFieldActiveUser.text, LevelName); // Inserts Agent x User Statements into ConversationData           
           FCM.sendDialogue(); // Send to DB
           // Cue Backchanneling
           isBC = true;
           var random = new System.Random();
           var backchannel = new List<string> {"okay", "alright", "k", "got it"}; // most common examples of backchanneling
           int index = random.Next(backchannel.Count); // randomly selects backchannel option from the list
           Debug.Log("backchannel[index]: " + backchannel[index]);
           Speak(backchannel[index]); // backchanneling

           ResultsFieldActiveAgent.text = "";

           yield return new WaitForSeconds(2);
        }

        private IEnumerator ShowUserText()
        {
            ResultsFieldPassive.text = "";

            yield return new WaitForSeconds(1);

            check = false;
            playingA = true;
        }

        private void OnLoadFailed(object sender, FailureEventArgs args)
        {

        }

        private void OnLoadCompleted(object sender, CompletionEventArgs args)
        {
            if (previewAvatar != null)
            {
                // Destroy(previewAvatar);
                previewAvatar.SetActive(false);
                previewAvatar = null;
                Subtitles.SetActive(true);
            }
            SetupAvatar(args.Avatar);

        }

        public void SetupAvatar(GameObject targetAvatar)
        {
            if (avatar != null)
            {
                Destroy(avatar);
            }
            
            avatar = targetAvatar;
            // Re-parent and reset transforms
            avatar.transform.parent = transform;
            avatar.transform.localPosition = avatarPositionOffset;
            avatar.transform.localRotation = Quaternion.Euler(0, 0, 0);
            
            // SET UP SALSA EYES ------------------------------------------------------------------
            Eyes eyes = avatar.AddComponent<Eyes>(); // add SALSA eye animation
            QueueProcessor qp = avatar.AddComponent<QueueProcessor>(); // add SALSA queue processor
            eyes.lookTarget = MainCam.transform; 
            eyes.useAffinity = true; 
            eyes.affinityPercentage = 1.0f;
            eyes.characterRoot = avatar.transform;
            eyes.queueProcessor =  qp;

            // SET UP HEAD
            eyes.BuildHeadTemplate(Eyes.HeadTemplates.Bone_Rotation_XY);
            eyes.heads[0].expData.controllerVars[0].bone = Eyes.FindTransform(eyes.characterRoot, head);
            eyes.heads[0].expData.name = "head";
            eyes.heads[0].expData.components[0].name = "head";
            eyes.headTargetOffset.y = 0.225f;
            eyes.CaptureMin(ref eyes.heads);
            eyes.CaptureMax(ref eyes.heads);

            // SET UP EYELIDS
            GameObject smrObject = GameObject.Find("Renderer_Avatar");
            SkinnedMeshRenderer smr = smrObject.GetComponent<SkinnedMeshRenderer>();

            eyes.BuildEyelidTemplate(Eyes.EyelidTemplates.BlendShapes, Eyes.EyelidSelection.Upper);
            eyes.blinklids[0].expData.name = "RightEye_Blink";
            eyes.blinklids[0].expData.components[0].name = "eyeBlinkRight";
            eyes.blinklids[0].expData.controllerVars[0].smr = smr;
            eyes.blinklids[0].expData.controllerVars[0].blendIndex = 29;
            eyes.blinklids[0].expData.controllerVars[0].maxShape = 0.01f;

            eyes.blinklids[1].expData.name = "LeftEye_Blink";
            eyes.blinklids[1].expData.components[0].name = "eyeBlinkLeft";
            eyes.blinklids[1].expData.controllerVars[0].smr = smr;
            eyes.blinklids[1].expData.controllerVars[0].blendIndex = 29;
            eyes.blinklids[1].expData.controllerVars[0].maxShape = 0.01f;

            // INITIALIZE 
            eyes.UpdateRuntimeExpressionControllers(ref eyes.heads);
            eyes.UpdateRuntimeExpressionControllers(ref eyes.eyes);
            eyes.UpdateRuntimeExpressionControllers(ref eyes.blinklids);
            eyes.Initialize();

            // SET UP SALSA LIPSYNC ------------------------------------------------------------------
            var audSrc = avatar.GetComponent<AudioSource>();
            if (audSrc == null)
                audSrc = avatar.AddComponent<AudioSource>();
            audSrc.playOnAwake = false;

            audSrc.loop = false;
            var salsa = avatar.GetComponent<Salsa>();
            if (salsa == null)
                salsa = avatar.AddComponent<Salsa>();
            salsa.audioSrc = audSrc;
            salsa.queueProcessor = qp;
            
            // adjust salsa settings
            salsa.autoAdjustAnalysis = true;
            salsa.autoAdjustMicrophone = false;
            salsa.audioUpdateDelay = 0.0875f;
            //  - advanced dynamics
            salsa.loCutoff = 0.015f;
            salsa.hiCutoff = 0.75f;
            salsa.useAdvDyn = true;
            salsa.advDynPrimaryBias = 0.40f;
            salsa.useAdvDynJitter = true;
            salsa.advDynJitterAmount = 0.10f;
            salsa.advDynJitterProb = 0.20f;
            salsa.advDynSecondaryMix = 0.0f;

            // setup visemes
            salsa.visemes.Clear(); // start fresh

            salsa.visemes.Add(new LipsyncExpression("viseme_sil", new InspectorControllerHelperData(), 0f));
            var silViseme = salsa.visemes[0].expData; // cache the say small viseme...
            silViseme.components[0].name = "silViseme component";
            silViseme.controllerVars[0].smr = smr;
            silViseme.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("viseme_sil");
            silViseme.controllerVars[0].minShape = 0f;
            silViseme.controllerVars[0].maxShape = 0.01f;

            salsa.visemes.Add(new LipsyncExpression("viseme_PP", new InspectorControllerHelperData(), 0f));
            var ppViseme = salsa.visemes[1].expData; // cache the say small viseme...
            ppViseme.components[0].name = "ppViseme component";
            ppViseme.controllerVars[0].smr = smr;
            ppViseme.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("viseme_PP");
            ppViseme.controllerVars[0].minShape = 0f;
            ppViseme.controllerVars[0].maxShape = 0.01f;

            salsa.visemes.Add(new LipsyncExpression("viseme_FF", new InspectorControllerHelperData(), 0f));
            var ffViseme = salsa.visemes[2].expData; // cache the say small viseme...
            ffViseme.components[0].name = "ffViseme component";
            ffViseme.controllerVars[0].smr = smr;
            ffViseme.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("viseme_FF");
            ffViseme.controllerVars[0].minShape = 0f;
            ffViseme.controllerVars[0].maxShape = 0.01f;

            salsa.visemes.Add(new LipsyncExpression("viseme_TH", new InspectorControllerHelperData(), 0f));
            var thViseme = salsa.visemes[3].expData; // cache the say small viseme...
            thViseme.components[0].name = "thViseme component";
            thViseme.controllerVars[0].smr = smr;
            thViseme.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("viseme_TH");
            thViseme.controllerVars[0].minShape = 0f;
            thViseme.controllerVars[0].maxShape = 0.01f;

            salsa.visemes.Add(new LipsyncExpression("viseme_DD", new InspectorControllerHelperData(), 0f));
            var ddViseme = salsa.visemes[4].expData; // cache the say small viseme...
            ddViseme.components[0].name = "ddViseme component";
            ddViseme.controllerVars[0].smr = smr;
            ddViseme.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("viseme_DD");
            ddViseme.controllerVars[0].minShape = 0f;
            ddViseme.controllerVars[0].maxShape = 0.01f;

            salsa.visemes.Add(new LipsyncExpression("viseme_kk", new InspectorControllerHelperData(), 0f));
            var kkViseme = salsa.visemes[5].expData; // cache the say small viseme...
            kkViseme.components[0].name = "kkViseme component";
            kkViseme.controllerVars[0].smr = smr;
            kkViseme.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("viseme_kk");
            kkViseme.controllerVars[0].minShape = 0f;
            kkViseme.controllerVars[0].maxShape = 0.01f;

            salsa.visemes.Add(new LipsyncExpression("viseme_CH", new InspectorControllerHelperData(), 0f));
            var chViseme = salsa.visemes[6].expData; // cache the say small viseme...
            chViseme.components[0].name = "chViseme component";
            chViseme.controllerVars[0].smr = smr;
            chViseme.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("viseme_CH");
            chViseme.controllerVars[0].minShape = 0f;
            chViseme.controllerVars[0].maxShape = 0.01f;

            salsa.visemes.Add(new LipsyncExpression("viseme_SS", new InspectorControllerHelperData(), 0f));
            var ssViseme = salsa.visemes[7].expData; // cache the say small viseme...
            ssViseme.components[0].name = "ssViseme component";
            ssViseme.controllerVars[0].smr = smr;
            ssViseme.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("viseme_SS");
            ssViseme.controllerVars[0].minShape = 0f;
            ssViseme.controllerVars[0].maxShape = 0.01f;

            salsa.visemes.Add(new LipsyncExpression("viseme_nn", new InspectorControllerHelperData(), 0f));
            var nnViseme = salsa.visemes[8].expData; // cache the say small viseme...
            nnViseme.components[0].name = "nnViseme component";
            nnViseme.controllerVars[0].smr = smr;
            nnViseme.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("viseme_nn");
            nnViseme.controllerVars[0].minShape = 0f;
            nnViseme.controllerVars[0].maxShape = 0.01f;

            salsa.visemes.Add(new LipsyncExpression("viseme_RR", new InspectorControllerHelperData(), 0f));
            var rrViseme = salsa.visemes[9].expData; // cache the say small viseme...
            rrViseme.components[0].name = "rrViseme component";
            rrViseme.controllerVars[0].smr = smr;
            rrViseme.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("viseme_RR");
            rrViseme.controllerVars[0].minShape = 0f;
            rrViseme.controllerVars[0].maxShape = 0.01f;

            salsa.visemes.Add(new LipsyncExpression("viseme_aa", new InspectorControllerHelperData(), 0f));
            var aaViseme = salsa.visemes[10].expData; // cache the say small viseme...
            aaViseme.components[0].name = "aaViseme component";
            aaViseme.controllerVars[0].smr = smr;
            aaViseme.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("viseme_aa");
            aaViseme.controllerVars[0].minShape = 0f;
            aaViseme.controllerVars[0].maxShape = 0.01f;

            salsa.visemes.Add(new LipsyncExpression("viseme_E", new InspectorControllerHelperData(), 0f));
            var eViseme = salsa.visemes[11].expData; // cache the say small viseme...
            eViseme.components[0].name = "eViseme component";
            eViseme.controllerVars[0].smr = smr;
            eViseme.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("viseme_E");
            eViseme.controllerVars[0].minShape = 0f;
            eViseme.controllerVars[0].maxShape = 0.01f;

            salsa.visemes.Add(new LipsyncExpression("viseme_I", new InspectorControllerHelperData(), 0f));
            var iViseme = salsa.visemes[12].expData; // cache the say small viseme...
            iViseme.components[0].name = "iViseme component";
            iViseme.controllerVars[0].smr = smr;
            iViseme.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("viseme_I");
            iViseme.controllerVars[0].minShape = 0f;
            iViseme.controllerVars[0].maxShape = 0.01f;

            salsa.visemes.Add(new LipsyncExpression("viseme_O", new InspectorControllerHelperData(), 0f));
            var oViseme = salsa.visemes[13].expData; // cache the say small viseme...
            oViseme.components[0].name = "oViseme component";
            oViseme.controllerVars[0].smr = smr;
            oViseme.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("viseme_O");
            oViseme.controllerVars[0].minShape = 0f;
            oViseme.controllerVars[0].maxShape = 0.01f;

            salsa.visemes.Add(new LipsyncExpression("viseme_U", new InspectorControllerHelperData(), 0f));
            var uViseme = salsa.visemes[14].expData; // cache the say small viseme...
            uViseme.components[0].name = "uViseme component";
            uViseme.controllerVars[0].smr = smr;
            uViseme.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("viseme_U");
            uViseme.controllerVars[0].minShape = 0f;
            uViseme.controllerVars[0].maxShape = 0.01f;

            // apply api trigger distribution...
            salsa.DistributeTriggers(LerpEasings.EasingType.SquaredIn);
            // at runtime: apply controller baking...
            salsa.UpdateExpressionControllers();

            // SET UP SALSA EMOTER ------------------------------------------------------------------     
            emoter = avatar.GetComponent<Emoter>();
            if (emoter == null)
                emoter = avatar.AddComponent<Emoter>();

            emoter.queueProcessor = qp;
            emoter.emotes.Clear();

            // EMOTER: SMILE
            emoter.emotes.Add(new EmoteExpression("mouthSmile", new InspectorControllerHelperData(), true, false, false, 0f));
            emoter.emotes[0].isRandomEmote = false;
            emoter.emotes[0].isLipsyncEmphasisEmote = false;
            var mouthSmile = emoter.emotes[0].expData; // cache the emote expression...
            // create an expression component for the emote exression...
            mouthSmile.components[0].name = "mouthSmile component";
            mouthSmile.components[0].durationOn = .5f;
            mouthSmile.components[0].durationHold = .5f;
            mouthSmile.components[0].durationOff = .3f;
            mouthSmile.controllerVars[0].smr = smr;
            mouthSmile.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("mouthSmile");
            mouthSmile.controllerVars[0].minShape = 0f;
            mouthSmile.controllerVars[0].maxShape = 0.005f;
            // emoter.ManualEmote("mouthSmile", ExpressionComponent.ExpressionHandler.RoundTrip, 2.0f); 

            // EMOTER: BROWS UP
            emoter.emotes.Add(new EmoteExpression("browsUp", new InspectorControllerHelperData(), true, false, false, 0f));
            emoter.emotes[0].isRandomEmote = false;
            emoter.emotes[0].isLipsyncEmphasisEmote = true;
            var browsUp = emoter.emotes[1].expData; // cache the emote expression...
            // create an expression component for the emote exression...
            browsUp.components[0].name = "browInnerUp component";
            browsUp.components[0].durationOn = .5f;
            browsUp.components[0].durationHold = .5f;
            browsUp.components[0].durationOff = .3f;
            browsUp.controllerVars[0].smr = smr;
            browsUp.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("browInnerUp");
            browsUp.controllerVars[0].minShape = 0f;
            browsUp.controllerVars[0].maxShape = 0.0025f;
            
            // EMOTER: SQUINT
            emoter.emotes.Add(new EmoteExpression("squint", new InspectorControllerHelperData(), true, false, false, 0f));
            emoter.emotes[0].isRandomEmote = false;
            emoter.emotes[0].isLipsyncEmphasisEmote = true;
            var squint = emoter.emotes[2].expData; // cache the emote expression...
            // create an expression component for the emote exression...
            squint.components[0].name = "eyeSquintLeft component";
            squint.components[0].durationOn = .5f;
            squint.components[0].durationHold = .8f;
            squint.components[0].durationOff = .3f;
            squint.controllerVars[0].smr = smr;
            squint.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("eyeSquintLeft");
            squint.controllerVars[0].minShape = 0f;
            squint.controllerVars[0].maxShape = 0.005f;
            squint.controllerVars.Add(new InspectorControllerHelperData()); // see SALSA example  for explanation...
            squint.components.Add(new ExpressionComponent()); // see SALSA example for explanation...
            squint.components[1].name = "eyeSquintRight component";
            squint.components[1].durationOn = .5f;
            squint.components[1].durationHold = .3f;
            squint.components[1].durationOff = .3f;
            // It is necessary to set the easing and control type on subsequently added components.
            squint.components[1].easing = LerpEasings.EasingType.CubicOut;
            squint.components[1].controlType = ExpressionComponent.ControlType.Shape;
            squint.controllerVars[1].smr = smr;
            squint.controllerVars[1].blendIndex = smr.sharedMesh.GetBlendShapeIndex("eyeSquintRight");
            squint.controllerVars[1].minShape = 0f;
            squint.controllerVars[1].maxShape = 0.005f;

            // EMOTER: CONCERN
            emoter.emotes.Add(new EmoteExpression("concern", new InspectorControllerHelperData(), true, false, false, 0f));
            emoter.emotes[0].isRandomEmote = false;
            emoter.emotes[0].isLipsyncEmphasisEmote = false;
            var concern = emoter.emotes[3].expData; // cache the emote expression...
            // create an expression component for the emote exression...
            concern.components[0].name = "mouthFrownLeft component";
            concern.components[0].durationOn = .5f;
            concern.components[0].durationHold = .2f;
            concern.components[0].durationOff = .3f;
            concern.controllerVars[0].smr = smr;
            concern.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("mouthFrownLeft");
            concern.controllerVars[0].minShape = 0f;
            concern.controllerVars[0].maxShape = 0.005f;
            concern.controllerVars.Add(new InspectorControllerHelperData()); // see SALSA example  for explanation...
            concern.components.Add(new ExpressionComponent()); // see SALSA example for explanation...
            concern.components[1].name = "mouthFrownRight component";
            concern.components[1].durationOn = .5f;
            concern.components[1].durationHold = .3f;
            concern.components[1].durationOff = .3f;
            // It is necessary to set the easing and control type on subsequently added components.
            concern.components[1].easing = LerpEasings.EasingType.CubicOut;
            concern.components[1].controlType = ExpressionComponent.ControlType.Shape;
            concern.controllerVars[1].smr = smr;
            concern.controllerVars[1].blendIndex = smr.sharedMesh.GetBlendShapeIndex("mouthFrownRight");
            concern.controllerVars[1].minShape = 0f;
            concern.controllerVars[1].maxShape = 0.005f;
            // emoter.ManualEmote("concern", ExpressionComponent.ExpressionHandler.RoundTrip, 2.0f); 

            // EMOTER: BROWS DOWN
            emoter.emotes.Add(new EmoteExpression("browsDown", new InspectorControllerHelperData(), true, false, false, 0f));
            emoter.emotes[0].isRandomEmote = false;
            emoter.emotes[0].isLipsyncEmphasisEmote = true;
            var browsDown = emoter.emotes[4].expData; // cache the emote expression...
            // create an expression component for the emote exression...
            browsDown.components[0].name = "browDownRight component";
            browsDown.components[0].durationOn = .5f;
            browsDown.components[0].durationHold = .5f;
            browsDown.components[0].durationOff = .3f;
            browsDown.controllerVars[0].smr = smr;
            browsDown.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("browDownRight");
            browsDown.controllerVars[0].minShape = 0f;
            browsDown.controllerVars[0].maxShape = 0.005f;
            browsDown.controllerVars.Add(new InspectorControllerHelperData()); // see SALSA example  for explanation...
            browsDown.components.Add(new ExpressionComponent()); // see SALSA example for explanation...
            browsDown.components[1].name = "browDownLeft component";
            browsDown.components[1].durationOn = .5f;
            browsDown.components[1].durationHold = .5f;
            browsDown.components[1].durationOff = .3f;
            // It is necessary to set the easing and control type on subsequently added components.
            browsDown.components[1].easing = LerpEasings.EasingType.CubicOut;
            browsDown.components[1].controlType = ExpressionComponent.ControlType.Shape;
            browsDown.controllerVars[1].smr = smr;
            browsDown.controllerVars[1].blendIndex = smr.sharedMesh.GetBlendShapeIndex("browDownLeft");
            browsDown.controllerVars[1].minShape = 0f;
            browsDown.controllerVars[1].maxShape = 0.005f;

            // EMOTER: BROWS DOWN
            emoter.emotes.Add(new EmoteExpression("eyesWide", new InspectorControllerHelperData(), true, false, false, 0f));
            emoter.emotes[0].isRandomEmote = false;
            emoter.emotes[0].isLipsyncEmphasisEmote = true;
            var eyesWide = emoter.emotes[5].expData; // cache the emote expression...
            // create an expression component for the emote exression...
            eyesWide.components[0].name = "eyeWideRight component";
            eyesWide.components[0].durationOn = .5f;
            eyesWide.components[0].durationHold = .5f;
            eyesWide.components[0].durationOff = .3f;
            eyesWide.controllerVars[0].smr = smr;
            eyesWide.controllerVars[0].blendIndex = smr.sharedMesh.GetBlendShapeIndex("eyeWideRight");
            eyesWide.controllerVars[0].minShape = 0f;
            eyesWide.controllerVars[0].maxShape = 0.0025f;
            eyesWide.controllerVars.Add(new InspectorControllerHelperData()); // see SALSA example  for explanation...
            eyesWide.components.Add(new ExpressionComponent()); // see SALSA example for explanation...
            eyesWide.components[1].name = "eyeWideLeft component";
            eyesWide.components[1].durationOn = .5f;
            eyesWide.components[1].durationHold = .5f;
            eyesWide.components[1].durationOff = .3f;
            // It is necessary to set the easing and control type on subsequently added components.
            eyesWide.components[1].easing = LerpEasings.EasingType.CubicOut;
            eyesWide.components[1].controlType = ExpressionComponent.ControlType.Shape;
            eyesWide.controllerVars[1].smr = smr;
            eyesWide.controllerVars[1].blendIndex = smr.sharedMesh.GetBlendShapeIndex("eyeWideLeft");
            eyesWide.controllerVars[1].minShape = 0f;
            eyesWide.controllerVars[1].maxShape = 0.0025f;

            // Configure EmoteR's Random Emotes options...
            emoter.useRandomEmotes = true;
            emoter.randomChance = 1f;
            emoter.isChancePerEmote = true;
            emoter.NumRandomEmotesPerCycle = 2;
            emoter.randomEmoteMinTimer = 1.5f;
            emoter.randomEmoteMaxTimer = 3f;
            emoter.useRandomFrac = true;
            emoter.useRandomHoldDuration = true;
            emoter.randomHoldDurationMin = .15f;
            emoter.randomHoldDurationMax = .53f;
            emoter.randomFracBias = .25f;

            // at runtime: apply controller baking...
            emoter.UpdateExpressionControllers();
            // at runtime: update the emote specialty lists...
            emoter.UpdateEmoteLists();

            var controller = GetComponent<ThirdPersonController>();
            if (controller != null)
            {
                controller.Setup(avatar, animatorController);
            }

            // AGENT IS READY -----------------------------------------------------------------------
            AgentReady = true;

         }

        public void LoadAvatar(string url)
        {
            // avatarUrl = readURLfile.URLreader;
            //remove any leading or trailing spaces
            avatarUrl = url.Trim(' ');
            Debug.Log("avatarURL: " + avatarUrl);
            avatarObjectLoader.LoadAvatar(avatarUrl);
            renderPanel.SetActive(false);
        }

        public void LoadRender(string url)
        {
            avatarUrl = url.Trim(' ');
            Debug.Log("avatarURL: " + avatarUrl);
            avatarRenderer.LoadRender(avatarUrl, renderScene, blendShapeMeshList, renderBlend);
            renderPanel.SetActive(true);
        }

        private void Completed(Texture2D render)
        {
            Sprite renderSprite = Sprite.Create(render, new Rect(0.0f, 0.0f, render.width, render.height), new Vector2(0.5f, 0.5f), 100.0f);
            renderPanel.GetComponent<Image>().sprite = renderSprite;
            renderPanel.AddComponent<AudioSource>();
            AgentReady = true;
        }

        private void Fail(FailureType type, string message)
        {

        }
        public IEnumerator OpeningDialogueSequence(TMP_Text textLabel, string[] dialogueArray)
         {
           if (!Running)
           {

               EntireMic.SetActive(false); // Loading Scene doesn't need a conversation
               RemoveScreen = true;

               Running = true;
               playingA = false;

               int index = 0;

               if (AnimatedCondition)
               {
                  AnimControl.waveAnim.Invoke();
                  emoter.ManualEmote("mouthSmile", ExpressionComponent.ExpressionHandler.RoundTrip, 2.0f); 
               }

               dialogueArray[0] = "Hello, " + UserName + "! My name is " + AgentName + " your personal virtual therapist.";
               // Hello (user’s name), my name is (chosen name for the agent), and I’m your virtual therapist. 

               while (Running && index < dialogueArray.Length)
               {
                  yield return null;

                  if (index < dialogueArray.Length)
                  {
                    textToTypeA = dialogueArray[index];

                    Speak(textToTypeA);

                    if (AnimatedCondition)
                    {
                       AnimControl.gestureAnim.Invoke(); 
                    }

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
                  }  while (playingA && Running);

                  textToTypeA = string.Empty;

                  yield return null;

                  index++;

                 if (index >= dialogueArray.Length)
                 {
                    ButtonOn = true;
                 }
               }

               Running = false;
            }  
         }

        public IEnumerator PassiveDialogueSequence(TMP_Text textLabel, string[] dialogueArray) // Iterates through multiple lines of dialogue in the passive condition
        {
           if (!Running)
           {

               RemoveScreen = true;

               Running = true;
               playingA = false;

               int index = 0;

               if (AnimatedCondition)
               {
                  AnimControl.waveAnim.Invoke();
                  emoter.ManualEmote("mouthSmile", ExpressionComponent.ExpressionHandler.RoundTrip, 2.0f); 
               }

               dialogueArray[0] = "Hello, " + UserName + "! My name is " + AgentName + " your personal virtual therapist.";

               while (Running && index < dialogueArray.Length)
               {
                  yield return null;

                  if (index < dialogueArray.Length)
                  {
                    textToTypeA = dialogueArray[index];

                    Speak(textToTypeA);

                    if (AnimatedCondition)
                    {
                       AnimControl.gestureAnim.Invoke(); 
                    }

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
                  }  while (playingA && Running);

                  textToTypeA = string.Empty;

                  yield return null;

                  if (Running) // User Speaking
                  {
                        if (TextNumber.Contains(index))
                        {
                           NeedTextInput = true;
                           playingA = false;
                           Debug.Log("playingA=false and check=true, wait for user input");
                        }

                        else if (PauseNumberPassive.Contains(index))
                        {
                           yield return new WaitForSeconds(5);
                           check = false;
                           playingA = true;
                           Debug.Log("playingA=true and check=false, continue to next dialogue statement");
                        }

                        else
                        {
                           check = false;
                           playingA = true;
                           Debug.Log("playingA=true and check=false, continue to next dialogue statement");
                        }

                     do
                     {
                        yield return null;
                     } while (!playingA && Running);

                  }

                  index++;

                 if (index >= dialogueArray.Length)
                 {
                    ButtonOn = true;
                 }

               }

               Running = false;
            }
         }

        public IEnumerator ActiveDialogueSequence(TMP_Text textLabel, string[] dialogueArray) // Iterates through multiple lines of dialogue while conversing with the user
        {  
            if (!Running)
            {
               Running = true;

               RemoveScreen = true;
               
               playingA = false; // Agent
               playingB = false; // User

               int index = 0;               

               dialogueArray[0] = "Hello, " + UserName + "! My name is " + AgentName + " your personal virtual therapist. Please speak when the on-screen microphone is red.";

               while (Running && index < dialogueArray?.Length)
               {
                  yield return null;

                  if (index < dialogueArray?.Length) // Agent starts the conversation
                  {  
                     play = true;

                     if (dialogueArray[index] == dialogueArray[0])
                     {  
                        if (AnimatedCondition)
                        {
                           AnimControl.waveAnim.Invoke();
                           emoter.ManualEmote("mouthSmile", ExpressionComponent.ExpressionHandler.RoundTrip, 2.0f); 
                        }
                     }

                     else if (isBC)
                     {
                        if (AnimatedCondition)
                        {
                           AnimControl.headnodAnim.Invoke();

                           if (!SeriousQuestion.Contains(index - 1))
                           {
                              emoter.ManualEmote("mouthSmile", ExpressionComponent.ExpressionHandler.RoundTrip, 2.0f); 
                           }                            
                        }

                        yield return new WaitForSeconds(1);

                        StartCoroutine(DialogueRecognizer.ClearData());

                        yield return new WaitForSeconds(1);

                        isBC = false;
                        playingA = true;
                     }

                     else
                     {
                        if (AnimatedCondition)
                        {
                           AnimControl.gestureAnim.Invoke(); // start gestural animation
                           Debug.Log("Gestures Invoked");
                        }
                     }

                     textToTypeA = dialogueArray[index];

                     Speak(textToTypeA);

                     textLabel.text = textToTypeA;
                     Debug.Log("textLabel.text : " + textLabel.text);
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
                        if (DialogueNumber.Contains(index))
                        {
                           check = true;
                           playingA = false;
                           Debug.Log("playingA=false and check=true, wait for user input");
                        }

                        else if (PauseNumberActive.Contains(index))
                        {
                           yield return new WaitForSeconds(5);
                           check = false;
                           playingA = true;
                           Debug.Log("playingA=true and check=false, continue to next dialogue statement");
                        }

                        else
                        {
                           check = false;
                           playingA = true;
                           Debug.Log("playingA=true and check=false, continue to next dialogue statement");
                        }

                     do
                     {
                        yield return null;
                     } while (!playingA && Running);

                  }

                  index++;

                 if (index >= dialogueArray.Length)
                 {
                    ButtonOn = true;
                 }

               }

               Running = false;
            }

       // At this point, start the next level.
        }

        private void OnEnable() // Signals Enabling of Speech
        {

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

           if (AnimatedCondition)
           {
               uid = Speaker.Instance.Speak(SeparateDialogue, avatar.GetComponent<Salsa>().audioSrc, Speaker.Instance.VoiceForGender(Gender, Culture), SpeakWhenReady, 1, 1); //Speak (audio file) with the first voice matching the given culture
           }

           if (!AnimatedCondition)
           {
               uid = Speaker.Instance.Speak(SeparateDialogue, renderPanel.GetComponent<AudioSource>(), Speaker.Instance.VoiceForGender(Gender, Culture), SpeakWhenReady, 1, 1); //Speak (audio file) with the first voice matching the given culture
           }

           
           // Debug.Log("Dialogue: " + SeparateDialogue);
        }

        public void voicesReady() // Public Bool --> If checked, agent starts dialogue
        {
           Debug.Log($"RT-Voice: {Speaker.Instance.Voices.Count} voices are ready to use!");

           if (SpeakWhenReady) //Speak after the voices are ready
           {
              Debug.Log("SpeakWhenReady: " + SpeakWhenReady);

              if (IntroCondition) // If it is a passive condition --> choose the passive dialogue
              {
                 StartCoroutine(OpeningDialogueSequence(ResultsFieldPassive, openingAgentDialogue.Dialogue));
                 Debug.Log("Passive Dialogue Initiated");
               //   EntireMic.SetActive(false);
              }

              else
              {
                  if (ConversationalCondition) // If it is an active condition --> choose the active dialogue
                  {
                     StartCoroutine(ActiveDialogueSequence(ResultsFieldActiveAgent, activeAgentDialogue.Dialogue));
                     Debug.Log("Active Dialogue Initiated");
                     // EntireMic.SetActive(true); // turn on microphone
                  }

                  else // If it is a passive condition --> choose the passive dialogue
                  {
                     StartCoroutine(PassiveDialogueSequence(ResultsFieldPassive, passiveAgentDialogue.Dialogue));
                     Debug.Log("Passive Dialogue Initiated");
                     // EntireMic.SetActive(false); // turn off microphone GUI
                  }
              }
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
}   
