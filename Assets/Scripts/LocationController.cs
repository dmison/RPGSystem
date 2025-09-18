using System;
using RPGMechanics;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class LocationController : MonoBehaviour
{
    [SerializeField] private TextMeshPro locationNameLabel;
    [SerializeField] private GameObject locationUI;
    
    private string locationId;
    private RpgLocation locationData;
    
    public void Awake()
    {
        locationUI = GameObject.FindGameObjectWithTag("locationUI");
    }

    public void SetValues(RpgLocation data)
    {
        
        
        if(locationNameLabel.enabled != data.ActiveEval) locationNameLabel.enabled = data.ActiveEval;
        
        if(locationNameLabel.text != data.Name)
            locationNameLabel.text = data.Name;
        if(locationNameLabel.enabled != data.ActiveEval) locationNameLabel.enabled = data.ActiveEval;
        
        locationId = data.Id;
        locationData = data;
           
    }

    private void OnTriggerEnter(Collider other)
    {
        GameManager.Instance.PlayerLocationId = locationId;
        // locationUI.SetActive(locationData.Clocks?.Count > 0);
        
        locationUI.GetComponent<LocationViewController>().SetLocationData(locationData);
        locationUI.SetActive(locationData.ActiveEval);
    }

}