using System.Collections.Generic;

namespace RPGMechanics
{
    public class RpgWorldModel
    {
        public List<RpgLocation> Locations { get; set; }
        public List<RpgVariable> Variables { get; set; }
        
        public void SetManager(MechanicsManager manager)
        {
            foreach (RpgLocation l in Locations)
            {
                l.SetManager(manager);
            }
        }
        
    }
}