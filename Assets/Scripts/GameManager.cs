using System;
using System.Collections.Generic;
using RPGMechanics;
using UnityEngine;
using Math = System.Math;

public class GameManager : MonoBehaviour
{
    private MechanicsManager mechanicsManager;
    [SerializeField] private GameObject locationPrefab;
    private List<GameObject> locationGos = new List<GameObject>();
    
    private void Start()
    {
      string yamlString = @"
Variables:
  - Name: 'allowed_in_workshop'
    Type: 'boolean'
    Value: 'true'
  - Name: 'noticed_Progress'
    Type: 'int'
    Value: '0'
  - Name: 'found_clues'
    Type: 'int'
    Value: '0'
  - Name: 'got_materials'
    Type: 'int'
    Value: '0'
Locations:
  - Id: 'WORKSHOP'
    Name: 'Workshop'
    Active: 'true'
    Text: 'This is the workshop'
  - Id: 'LIBRARY'
    Name: 'Library'
    Active: 'true'
    Text: 'This is the library'
  - Id: 'TOWNSQUARE'
    Name: 'Town Square'
    Active: 'true'
    Text: 'This is the town square'
  - Id: 'SCHOOL'
    Name: 'School'
    Active: 'false'
    Text: 'This is the school'
";
    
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
