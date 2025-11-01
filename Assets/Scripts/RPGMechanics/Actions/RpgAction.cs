using System.Collections.Generic;
using RPGMechanics.Actions;
using UnityEngine;

namespace RPGMechanics
{
    public class RpgAction
    {
        private MechanicsManager manager;
        private List<RpgActionRequirement> requirements = new List<RpgActionRequirement>();
        public RpgActionResults Results { get; set; }

        public string Id { get; set; }

        public string Name { get; set; }

        public string Active { get; set; }

        public string Text { get; set; }

        public List<RpgActionRequirement> Requirements
        {
            get => requirements;
            set => requirements = value;
        }

        public bool ActiveEval
        {
            get => manager.Evaluate(Active).AsBool;
        }
        
        public void SetManager(MechanicsManager manager)
        {
            this.manager = manager;
            
        }
    }

    public class RpgActionResults
    {
        public RpgActionResult Success { get; set; }
        public RpgActionResult Mixed { get; set; }
        public RpgActionResult Fail { get; set; }
    }
}