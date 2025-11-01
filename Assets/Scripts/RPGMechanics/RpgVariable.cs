using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using UnityEngine;

namespace RPGMechanics
{
    public class RpgVariables
    {
        private Dictionary<string, int> ints = new Dictionary<string, int>();
        private Dictionary<string, bool> bools = new Dictionary<string, bool>();
        private Dictionary<string, string> strings = new Dictionary<string, string>();

        public string[] getVariableNames()
        {
            return ints.Keys.Concat(bools.Keys).Concat(strings.Keys).ToArray();
        }

        public Type getType(string key)
        {
            if (ints.ContainsKey(key)) return typeof(Int32);
            if (bools.ContainsKey(key)) return typeof(bool);
            if (strings.ContainsKey(key)) return typeof(string);
            throw new Exception("key not found");
        }
        
        public bool variableExists(string key)
        {
            return (
                ints.ContainsKey(key) ||
                bools.ContainsKey(key) ||
                strings.ContainsKey(key)
            );
        }

        private void addVar(string key, string value)
        {
            strings.Add(key, value);
        }

        private void addVar(string key, int value)
        {
            ints.Add(key, value);
        }

        private void addVar(string key, bool value)
        {
            bools.Add(key, value);
        }
        
        public void AddVariable<t>(string key, t value)
        {
            Debug.Log(value.GetType().Name);
            if (variableExists(key)){
                throw new System.Exception("Variable already exists");
            }

            Debug.Log(value.GetType().Name);
            switch (value.GetType().Name)
            {
                case "Boolean": addVar(key, (bool)(object)value); break;
                case "Int32": addVar(key, (int)(object)value); break;
                case "String": addVar(key, (string)(object)value); break;
            }
        }

        public void getValue(string name, out int value)
        {
            value = ints[name];
        }

        public void getValue(string name, out bool value)
        {
            value = bools[name];
        }

        public void getValue(string name, out string value)
        {
            value = strings[name];
        }
    }
    
}