using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GUIControl_AvatarCreator : MonoBehaviour
{
    public GameObject MessageUI;
    private bool UIstop = false;

    void Update()
    {
        if (UIstop)
        {
            UIstop = false;

            MessageUI.SetActive(false);
        }
    }

    public void stopUI()
    {
        UIstop = true;
    }

}
