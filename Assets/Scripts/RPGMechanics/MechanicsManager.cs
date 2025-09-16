using System.Collections;
using System.Collections.Generic;
using RPGMechanics.Inputs;
using UnityEngine;
using YamlDotNet.Serialization;

namespace RPGMechanics
{
    public class MechanicsManager
    {
        private RpgWorldModel _worldModel;
        public RpgWorldModel WorldModel { get { return _worldModel; } }
        
        public MechanicsManager(string yaml)
        {
            var deserializer = new DeserializerBuilder()
                .IgnoreFields()
                .Build();

            // object wm = deserializer.Deserialize(yaml);
            //
            // // foreach (var p in wm.GetType().GetProperties())
            // // {
            // //     Debug.Log(p);
            // // }
            
            _worldModel = deserializer.Deserialize<RpgWorldModel>(yaml);
            
            // foreach (var f in (IEnumerable)wm)
            // {
            //     Debug.Log(f.GetType());
            // }
            
            
            
        }

        public List<RpgLocation> GetLocations()
        {
            return _worldModel.Locations;
        }

        public RpgLocation GetLocation(string Id)
        {
            return _worldModel.Locations.Find(x => x.Id == Id);
        }
        
    }
}