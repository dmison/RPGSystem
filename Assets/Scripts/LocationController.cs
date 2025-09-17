using System;
using RPGMechanics;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class LocationController : MonoBehaviour
{
    [SerializeField] private TextMeshPro locationNameLabel;
    [SerializeField] private GameObject clockUI;
    
    private string locationId;
    private RpgLocation locationData;

    public void Awake()
    {
        clockUI = GameObject.FindGameObjectWithTag("clockUI");
    }

    public void SetValues(RpgLocation data)
    {
        if(locationNameLabel.text != data.Name)
            locationNameLabel.text = data.Name;
        if(locationNameLabel.enabled != data.ActiveEval) locationNameLabel.enabled = data.ActiveEval;
        locationId = data.Id;
        locationData = data;
           
    }

    private void OnTriggerEnter(Collider other)
    {
        GameManager.Instance.PlayerLocationId = locationId;
        clockUI.SetActive(locationData.Clocks?.Count > 0);

        clockUI.GetComponent<ClockViewController>().SetText(locationData.Clocks);
    }

}