using System.Collections.Generic;
using RPGMechanics;
using TMPro;
using UnityEditor;
using UnityEngine;

public class LocationViewController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private TextMeshProUGUI clockText; 
    [SerializeField] private TextMeshProUGUI locationNameText;
    [SerializeField] private GameObject clockUI;
    public void SetLocationData(RpgLocation location)
    {
        locationNameText.text = location.Name;
        SetClocks(location.Clocks);
    }
    
    public void SetClocks(List<RpgClock> Clocks)
    {
        clockUI.SetActive(Clocks?.Count > 0);
        string text = "";
        foreach (RpgClock clock in Clocks)
        {
            text += clock.Name + ": "+ clock.ProgressEval + "/"+clock.SegmentsEval+"\n";
        }
        clockText.text = text;
            
    }
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
