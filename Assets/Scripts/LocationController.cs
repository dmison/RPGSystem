using RPGMechanics;
using TMPro;
using UnityEngine;

public class LocationController : MonoBehaviour
{
    [SerializeField] private TextMeshPro locationNameLabel;

    public void SetValues(RpgLocation data)
    {
        if(locationNameLabel.text != data.Name)
            locationNameLabel.text = data.Name;
        
    }
        
}