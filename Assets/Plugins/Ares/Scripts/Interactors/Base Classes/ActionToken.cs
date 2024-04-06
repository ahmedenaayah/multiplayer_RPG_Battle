using UnityEngine;
using System;
using System.Collections.Generic;

namespace Ares
{
    [Serializable]
    public class ActionToken : ActionChainValueEvaluator
    {
        public string ID { get { return id; } }
        public PowerType EvaluationMode { get { return valueType; } }

        [SerializeField] private string id;
        [SerializeField] private PowerType valueType;
        [SerializeField] private float value1;
        [SerializeField] private float value2;
        [SerializeField] private string valueFormula;

        public float Evaluate(Dictionary<string, float> evaluatedValues)
        {
            return EvaluateValues(valueType, evaluatedValues, value1, value2, valueFormula);
        }
    }
}
