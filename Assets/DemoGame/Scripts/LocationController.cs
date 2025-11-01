using System;
using RPGMechanics;
using TMPro;
using Unity.Properties;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class LocationController : MonoBehaviour
{
    private string locationId;
    [SerializeField] private GameObject hud;
    private HUDController hudController;
    private RpgLocation locationData;
    
    public void Awake()
    {
        hud = GameObject.Find("HUD");
        hudController = hud.GetComponent<HUDController>();

    }

    public void SetValues(RpgLocation data)
    {
        // if(locationNameLabel.enabled != data.ActiveEval) locationNameLabel.enabled = data.ActiveEval;
        // if(locationNameLabel.text != data.Name)
        //     locationNameLabel.text = data.Name;
        // if(locationNameLabel.enabled != data.ActiveEval) locationNameLabel.enabled = data.ActiveEval;
        locationId = data.Id;
        locationData = data;
           
    }

    private void OnTriggerEnter(Collider other)
    {
        GameManager.Instance.PlayerLocationId = locationId;
        hudController.SetLocationData(locationData);
        // locationUI.SetActive(locationData.Clocks?.Count > 0);

        // locationUI.GetComponent<LocationViewController>().SetLocationData(locationData);
        // locationUI.SetActive(locationData.ActiveEval);
    }

}