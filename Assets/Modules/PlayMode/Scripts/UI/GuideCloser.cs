using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;
using System.Collections;
using System;

public class ButtonCloser : MonoBehaviour
{
    public void closeButton()
    {
        gameObject.SetActive(false);
    }
}
