namespace RPGMechanics
{
    public class RpgClock
    {
        private MechanicsManager _manager;
        
        public string Name { get; set; }
        public string Id { get; set; }
        public string Active {  get; set; }
        public string Segments { get; set; }
        public string Cycle { get; set; }
        public string Progress {  get; set; }
        

        public void SetManager(MechanicsManager manager)
        {
            _manager = manager;
        }

        public bool ActiveEval
        {
            get => _manager.Evaluate(Active).AsBool;
        }

        public int SegmentsEval
        {
            get => _manager.Evaluate(Segments).AsInt32;
        }

        public int CycleEval
        {
            get => _manager.Evaluate(Cycle).AsInt32;
        }

        public int ProgressEval
        {
            get => _manager.Evaluate(Progress).AsInt32;
        }

        // results:
        // - set: 'allowed_in_workshop'
        // value: 'false'

    }
}