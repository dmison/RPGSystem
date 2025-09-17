using System.Collections.Generic;

namespace RPGMechanics
{
    public class RpgLocation
    {
        private MechanicsManager _manager;
        
        public string Id { get; set; }
        public string Name { get; set; }

        public string Active { get; set; }
        public string Text { get; set; }
        
        private List<RpgClock> _clocks = new List<RpgClock>();
        public List<RpgClock> Clocks  { get => _clocks; set => _clocks = value; }
        
        // ======================================================================== Evaluated 
        public bool ActiveEval
        {
            get => _manager.Evaluate(Active).AsBool;
        }

        // ========================================================================

        public void SetManager(MechanicsManager manager)
        {
            _manager = manager;
            if (Clocks.Count > 0)
            {
                foreach (RpgClock clock in Clocks)
                {
                    clock.SetManager(manager);
                }
            }
        }

        
        // id: "WORKSHOP"
        // name: "Workshop"
        // active: "allowed_in_workshop == true"
        // text: "This is the workshop"
        // clocks:

    }
}