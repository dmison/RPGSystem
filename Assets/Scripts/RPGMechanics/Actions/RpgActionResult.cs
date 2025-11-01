using System.Collections.Generic;

namespace RPGMechanics.Actions
{
    public class RpgActionResult
    {
        public string Text { get; set; }
        public  List<RpgActionResultStep> Steps { get; set; }
    }

    public class RpgActionResultStep
    {
        public string Set { get; set; }
        public string Value { get; set; }
    }
}