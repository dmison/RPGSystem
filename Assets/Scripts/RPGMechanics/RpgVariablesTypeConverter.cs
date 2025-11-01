using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.Schemas;

// thanks to: https://anthonysimmon.com/yamldotnet-custom-type-converters/

namespace RPGMechanics
{
    public class RpgVariablesTypeConverter : IYamlTypeConverter
    {
        public static readonly IYamlTypeConverter Instance = new RpgVariablesTypeConverter();

        public bool Accepts(Type type)
        {
            return type == typeof(RpgVariables);
        }

        public object ReadYaml(IParser parser, Type type, ObjectDeserializer rootDeserializer)
        {
            if (!parser.TryConsume<MappingStart>(out _))
                throw new InvalidOperationException("Expected a YAML object");
            
            var variables = new RpgVariables();

            while (!parser.Accept<MappingEnd>(out _))
            {
                var key = parser.Consume<Scalar>();
                var value = parser.Consume<Scalar>();

                switch (value.Tag.ToString())
                {
                    case "tag:yaml.org,2002:bool":
                        variables.AddVariable(key.Value, bool.Parse(value.Value));
                        break;
                    case "tag:yaml.org,2002:int":
                        variables.AddVariable(key.Value, int.Parse(value.Value));
                        break;
                    default:
                        variables.AddVariable(key.Value, value.Value.ToString());
                        break;
                }
            }

            parser.MoveNext();
            
            return variables;
        }

        public void WriteYaml(IEmitter emitter, object value, Type type, ObjectSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }
}