using PotatoEval;

namespace RPGMechanics
{
    public class RpgLocation
    {
        private Evaluator _mEvaluator;
        private Context _mContext;
        
        public string Id { get; set; }
        public string Name { get; set; }

        public string Active { get; set; }
        
        public bool ActiveEval
        {
            get {
                _mEvaluator = new Evaluator();
                InstructionBlock expression = _mEvaluator.ToExpression(Active);
                _mContext = new Context(ContextErrorMode.Throw);
                Value value = _mEvaluator.Evaluate(expression, _mContext);
                return value.AsBool;
            }
        }

        public string Text { get; set; }
        
        // id: "WORKSHOP"
        // name: "Workshop"
        // active: "allowed_in_workshop == true"
        // text: "This is the workshop"
        // clocks:

    }
}