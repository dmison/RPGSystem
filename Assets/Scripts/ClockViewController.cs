using System.Collections.Generic;
using RPGMechanics;
using TMPro;
using UnityEngine;

public class ClockViewController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI clockText; 
    
    
    

    // Update is called once per frame
    public void SetText(List<RpgClock> Clocks)
    {
        string text = "";
        foreach (RpgClock clock in Clocks)
        {
            text += clock.Name + ": "+ clock.ProgressEval + "/"+clock.SegmentsEval+"\n";
        }
        clockText.text = text;
            
    }
}
