using System.Collections.Generic;
using RPGMechanics;
using TMPro;
using UnityEngine;

public class HUDController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI locationNameText;
    [SerializeField] private GameObject clockUI;
    [SerializeField] private GameObject actionsUI;
    [SerializeField] private GameObject actionButton1;
    [SerializeField] private GameObject actionButton2;
    [SerializeField] private GameObject actionButton3;
    [SerializeField] private TextMeshProUGUI clockText1;
    [SerializeField] private TextMeshProUGUI clockText2;
    [SerializeField] private TextMeshProUGUI clockText3;
    
    public void SetLocationData(RpgLocation location)
    {
        locationNameText.text = location.Name;
        SetClocks(location.Clocks);
        SetActions(location.Actions);
    }

    // this feels pretty nasty
    // I experimented a little with Unity's UI Toolkit for its listview component
    // but was a major main.  Ideally this should be a dynmaically populated list of actionButton
    // objects
    public void SetActions(List<RpgAction> Actions)
    {
        actionsUI.SetActive(Actions?.Count > 0);
        actionButton1.SetActive(false);
        actionButton2.SetActive(false);
        actionButton3.SetActive(false);
        
        if (Actions?.Count == 0) return;

        var offset = 0;
        
        for (var index = 0; index < Actions.Count; index++)
        {
            var action = Actions[index];

            var btn = (index + 1) switch
            {
                1 => actionButton1,
                2 => actionButton2,
                3 => actionButton3,
                _ => null
            };

            if (btn == null) continue;
            
            btn.SetActive(true);
            var abController = btn.GetComponent<ActionButtonController>();
            abController.SetAction(action);
        }
    }
    public void SetClocks(List<RpgClock> Clocks)
    {
        clockUI.SetActive(Clocks?.Count > 0);
        clockText1.gameObject.SetActive(false);
        clockText2.gameObject.SetActive(false);
        clockText3.gameObject.SetActive(false);
        
        if (Clocks?.Count == 0) return;

        var offset = 0;
        
        for (var index = 0; index < Clocks.Count; index++)
        {
            var clock = Clocks[index];

            var txt = (index + 1) switch
            {
                1 => clockText1,
                2 => clockText2,
                3 => clockText3,
                _ => null
            };

            if (txt == null) continue;
            txt.text = Clocks[index].Name+"\n";
            txt.text += Clocks[index].ProgressEval + "/" + Clocks[index].Segments;
            txt.gameObject.SetActive(true);

        }

    }
    
}
