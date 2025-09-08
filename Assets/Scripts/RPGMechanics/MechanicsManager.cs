using System.Collections.Generic;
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
                .Build();

            _worldModel = deserializer.Deserialize<RpgWorldModel>(yaml);
            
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