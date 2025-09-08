namespace RPGMechanics
{
    public class RpgLocation
    {
        private string _active = "false"; 
        
        public string Id { get; set; }
        public string Name { get; set; }

        public string Active
        {
            get => _active;
            set { _active = value; }
        }

        public string Text { get; set; }
        
        // id: "WORKSHOP"
        // name: "Workshop"
        // active: "allowed_in_workshop == true"
        // text: "This is the workshop"
        // clocks:

    }
}