using System.Collections.Generic;
using RPGMechanics;
using RPGMechanics.Inputs;
using UnityEngine;
using YamlDotNet.Serialization;


public class TestGame : MonoBehaviour
{
    private string yamlString = @"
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
    Active: 'allowed_in_workshop == true'
    Text: 'This is the workshop'
";
    
    void Start()
    {
        var deserializer = new DeserializerBuilder()
            .Build();

        var p = deserializer.Deserialize<RpgWorldModel>(yamlString);
        Debug.Log(p.Locations[0].Active);
    }

    void Update()
    {
        
    }
    
}
