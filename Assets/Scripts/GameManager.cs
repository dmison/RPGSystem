using System;
using System.Collections.Generic;
using NUnit.Framework.Constraints;
using RPGMechanics;
using UnityEngine;
using Math = System.Math;

public class GameManager : MonoBehaviour
{
//   private boolean allowed_in_workshop = false;
//   noticed_Progress'
// found_clues'
// got_materials'
// Type: 'int'
// Value: '0'
  
  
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
      
      TextAsset yamlAsset = Resources.Load<TextAsset>("gamedata");
      string yamlString = yamlAsset.text;
    
      mechanicsManager = new MechanicsManager(yamlString);  
      DrawMap();
      UpdateMap();
    }

    private void UpdateMap()
    {
      List<RpgLocation> locations = mechanicsManager.GetLocations();
      int index = 0;
      foreach (GameObject l in locationGos)
      {
        LocationController lc = l.GetComponent<LocationController>();
        lc.SetValues(locations[index]);
        index++;
      }
    }
    
    private void DrawMap()
    {
      List<RpgLocation> locations = mechanicsManager.GetLocations();
      
      // determine width
      // this feels ridiculous
      int gridWidth = Convert.ToInt16(
          Math.Round(
            Math.Sqrt(locations.Count), 
            MidpointRounding.AwayFromZero
            )
          );
      
      // loop & instance prefabs
      int xPos = 0;
      int zPos = 0;
      
      for(int i = 0; i < locations.Count; i++)
      {
        locationGos.Add(Instantiate(locationPrefab, new Vector3(5*xPos, 0, 5*zPos), Quaternion.identity));
        zPos = xPos == gridWidth - 1 ? zPos + 1 : zPos;
        xPos = xPos < gridWidth - 1 ? xPos + 1 : 0;
      }
      
    }
  
    
}
