using System;
using System.Collections.Generic;
using YamlDotNet.Serialization;
using PotatoEval;
using UnityEngine;
using RPGMechanics.Actions;


namespace RPGMechanics
{
    public class MechanicsManager
    {
        private Evaluator _mEvaluator;
        private Context _mContext;

        public RpgWorldModel WorldModel { get; }

        private IRpgActionResolver ActionResolver;
        
        private void PopulateContext()
        {
            foreach (string key in WorldModel.Variables.getVariableNames())
            {
                switch (WorldModel.Variables.getType(key).Name)
                {
                    case "Boolean":
                        WorldModel.Variables.getValue(key, out bool newBool);
                        _mContext.AddVariable(new Identifier(key),  newBool); 
                        break;
                    case "Int32": 
                        WorldModel.Variables.getValue(key, out int newInt);
                        _mContext.AddVariable(new Identifier(key),  newInt); 
                        break;
                    case "String": 
                        WorldModel.Variables.getValue(key, out string newString);
                        _mContext.AddVariable(new Identifier(key),  newString); 
                        break;
                }
            }
        }
        
        public MechanicsManager(string yaml, IRpgActionResolver actionResolver)
        {
            var tc = RpgVariablesTypeConverter.Instance;

            ActionResolver = actionResolver;
            
            var deserializer = new DeserializerBuilder().WithTypeConverter(tc).Build();
            WorldModel = deserializer.Deserialize<RpgWorldModel>(yaml);
            _mEvaluator = new Evaluator();
            _mContext = new Context(ContextErrorMode.Throw);
            WorldModel.SetManager(this);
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
            return WorldModel.Locations;
        }

        public RpgLocation GetLocation(string Id)
        {
            return WorldModel.Locations.Find(x => x.Id == Id);
        }

        public void ResolveAction(string Id)
        {
            
        }
    }


}