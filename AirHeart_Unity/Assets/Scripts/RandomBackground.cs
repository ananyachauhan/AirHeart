using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomBackground : MonoBehaviour
{
    public bool Randomize;
    public GameObject Background;
    public Material[] textures;

    // Start is called before the first frame update
    void Start()
    {
        // randomlyGenerateBackground();
        if (Randomize)
        {
            randomlyGenerateBackground();
        }
    }

        public void randomlyGenerateBackground() 
        {
		float randomNum;

		// Get all material textures from resources folder
		//object[] textures = Resources.LoadAll ("Materials", typeof(Material));

		// Randomly select one texture to become the background for this session.
		randomNum = UnityEngine.Random.Range (0.0f, (float)textures.Length);
		Background.GetComponent<MeshRenderer> ().material = (Material)textures [(int)randomNum];
	    }

        public void GenerateBackground(float LevelSelect)
        {
            Background.GetComponent<MeshRenderer> ().material = (Material)textures [(int)LevelSelect];
        }
}
