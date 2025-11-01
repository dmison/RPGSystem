using System;
using System.Collections.Generic;
using NUnit.Framework.Constraints;
using RPGMechanics;
using UnityEngine;
using Math = System.Math;

public class GameManager : MonoBehaviour
{
  
    public static GameManager Instance { get; private set; }
    public string PlayerLocationId { get; set; }
    
    private void Awake() 
    { 
      // If there is an instance, and it's not me, delete myself.
      
      if (Instance != null && Instance != this) 
      { 
        Destroy(this); 
      } 
      else 
      { 
        Instance = this; 
      } 
    }
  
    private MechanicsManager mechanicsManager;
    [SerializeField] private GameObject locationPrefab;
    private List<GameObject> locationGos = new List<GameObject>();
    
    private void Start()
    {
      
      var yamlAsset = Resources.Load<TextAsset>("gamedata");
      var yamlString = yamlAsset.text;
    
      mechanicsManager = new MechanicsManager(yamlString, new GameActionResolver());  
      DrawMap();
      UpdateMap();
    }

    private void UpdateMap()
    {
      var locations = mechanicsManager.GetLocations();
      var index = 0;
      foreach (var l in locationGos)
      {
        var lc = l.GetComponent<LocationController>();
        lc.SetValues(locations[index]);
        index++;
      }
    }
    
    private void DrawMap()
    {
      var locations = mechanicsManager.GetLocations();
      
      // determine width
      // this feels ridiculous
      int gridWidth = Convert.ToInt16(
          Math.Round(
            Math.Sqrt(locations.Count), 
            MidpointRounding.AwayFromZero
            )
          );
      
      // loop & instance prefabs
      var xPos = 0;
      var zPos = 0;
      
      for(var i = 0; i < locations.Count; i++)
      {
        locationGos.Add(Instantiate(locationPrefab, new Vector3(5*xPos, 0, 5*zPos), Quaternion.identity));
        zPos = xPos == gridWidth - 1 ? zPos + 1 : zPos;
        xPos = xPos < gridWidth - 1 ? xPos + 1 : 0;
      }
      
    }
  
    
}
