using System;
using RPGMechanics;
using UnityEditor.UI;
using UnityEngine;

public class ActionButtonController : MonoBehaviour
{
    [SerializeField] private GameObject actionButton;    
    [SerializeField] private TMPro.TextMeshProUGUI labelText;
    public string ActionId;
    // public string labelText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void SetAction(RpgAction action)
    {
        labelText.text = action.Name;
    }
}
