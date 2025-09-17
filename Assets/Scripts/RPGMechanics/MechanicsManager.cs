using System;
using System.Collections.Generic;
using YamlDotNet.Serialization;
using PotatoEval;
using UnityEngine;


namespace RPGMechanics
{
    public class MechanicsManager
    {
        private Evaluator _mEvaluator;
        private Context _mContext;

        private RpgWorldModel _worldModel;
        public RpgWorldModel WorldModel { get => _worldModel; }

        private void PopulateContext()
        {
            foreach (RpgVariable v in _worldModel.Variables)
            {
                switch (v.Type)
                {
                    case "int":
                        _mContext.AddVariable(new Identifier(v.Name),  Int32.Parse(v.Value));
                        break;
                    case "boolean":
                        _mContext.AddVariable(new Identifier(v.Name), bool.Parse(v.Value));
                        break;
                }   
            }
        }
        
        public MechanicsManager(string yaml)
        {
            var deserializer = new DeserializerBuilder().Build();
            _worldModel = deserializer.Deserialize<RpgWorldModel>(yaml);
            _mEvaluator = new Evaluator();
            _mContext = new Context(ContextErrorMode.Throw);
            _worldModel.SetManager(this);
            PopulateContext();

        }

        public Value Evaluate(string expressionString)
        {
            InstructionBlock expression = _mEvaluator.ToExpression(expressionString);
            Value value = _mEvaluator.Evaluate(expression, _mContext);
            return value;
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