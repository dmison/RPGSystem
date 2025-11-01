using System.Collections.Generic;

namespace RPGMechanics
{
    public class RpgLocation
    {
        private MechanicsManager manager;                                                      // MECHANICS MANAGER
        
        public string Id { get; set; }                                                          // ID
        public string Name { get; set; }                                                        // NAME

        public string Active { get; set; }                                                      // ACTIVE
        public string Text { get; set; }                                                        // TEXT
        
        private List<RpgClock> clocks = new List<RpgClock>();                                  // CLOCKS
        public List<RpgClock> Clocks  { get => clocks; set => clocks = value; }
        
        private List<RpgAction> actions = new List<RpgAction>();                               // ACTIONS
        public List<RpgAction> Actions  { get => actions; set => actions = value; }

        // public List<iRpgVariable> CustomData { get; set; }
        
        // ======================================================================== Evaluated 
        public bool ActiveEval
        {
            get => manager.Evaluate(Active).AsBool;
        }

        // ========================================================================

        public void SetManager(MechanicsManager manager)
        {
            this.manager = manager;
            if (Clocks.Count > 0)
            {
                foreach (RpgClock clock in Clocks)
                {
                    clock.SetManager(manager);
                }
            }
            if (Actions.Count > 0)
            {
                foreach (RpgAction action in Actions)
                {
                    action.SetManager(manager);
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