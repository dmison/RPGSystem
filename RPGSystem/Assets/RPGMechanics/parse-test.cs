
using PotatoEval;
using UnityEngine;

namespace RPGMechanics
{
    public class ParseTest: MonoBehaviour
    {
        private Evaluator _mEvaluator;
        private Context _mContext;

        private void Start() {
            // Evaluator is used to parse strings to expressions, 
            // as well as evaluate expressions.
            _mEvaluator = new Evaluator();

            InstructionBlock expression = _mEvaluator.ToExpression("x + 2");

            // An IContext implementation is needed to provide the
            // evaluator with variable state information such as 
            // functions, variables, and child contexts
            _mContext = new Context(ContextErrorMode.Throw);

            Value value = _mEvaluator.Evaluate(expression, _mContext);

            // logs: 4
            Debug.Log(value.ToString());

        }

    }
}

