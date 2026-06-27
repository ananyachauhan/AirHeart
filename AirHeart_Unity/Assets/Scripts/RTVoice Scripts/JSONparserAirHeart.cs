using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using Newtonsoft.Json;

public class JSONparserAirHeart : MonoBehaviour
{
    public TextAsset myJsonResponse;

    [HideInInspector]
    public Dictionary<string, string> NodesVisitedDic;
    
    void Start()
    {  
        // Loads the JSON File
        // myJsonResponse = File.ReadAllText(Application.dataPath + "/Clinical-Questionnaire-DialogNodes-Dictionary.json");
        JSONDictionary();
    }

    public void JSONDictionary()
    {
        // Dictionary<string, string> htmlAttributes = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
        NodesVisitedDic = JsonConvert.DeserializeObject<Dictionary<string, string>>(myJsonResponse.text);
        Debug.Log("JSON Dictionary has been Deserialized");
    }

}
