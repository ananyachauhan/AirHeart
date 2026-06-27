using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CrazyMinnow.SALSA;
using UnityEngine.Events;

public class animDriver : MonoBehaviour
{
    public Animator valAnim;

    public void WaveAnim()
    {
        // Trigger Wave Animation
        valAnim.SetTrigger("WaveTrigger");
    }

    public void GestureAnim()
    {
        // Trigger Gesture Animation
        valAnim.SetTrigger("GestureTrigger");
    }

    public void HeadNodAnim()
    {
        // Trigger Head Nod Animation
        valAnim.SetTrigger("HeadNodTrigger");
    }

}
