using UnityEngine;
using System;
using System.Collections.Generic;

namespace Ares
{
    [Serializable]
    public class ChainableAction : ActionChainValueEvaluator
    {
        public enum EnvironmentVariableSetType { Set, Unset }

        public ChainEvaluator.ActionType Action { get { return action; } set { action = value; } }// IG_HERO CHANGE
        public PowerType PowerMode { get { return powerType; } set { powerType = value; } }// IG_HERO CHANGE
        public PowerType SpecialMode { get { return specialType; } }
        public AfflictionData Affliction { get { return affliction; } set { affliction = value; } }// IG_HERO CHANGE
        public StatData Stat { get { return stat; } }
        public EnvironmentVariableData EnvironmentVariable { get { return environmentVariable; } }
        public EnvironmentVariableSetType EnvironmentVariableSetMode { get { return environmentVariableSetType; } }
        public float HitChance { get { return chance; } set { chance = value; } }// IG_HERO CHANGE
        public bool IsChildEffect { get { return isChildEffect; } set { isChildEffect = true; } }// IG_HERO CHANGE
        public float Duration { get { return duration; } set { duration = value; } }// IG_HERO CHANGE
        public float NormalizedProcessTime { get { return normalizedProcessTime; } }
        public bool BreaksChainOnMiss { get { return breaksChainOnMiss; } }

        [SerializeField] private ChainEvaluator.ActionType action;
        [SerializeField] private PowerType powerType;
        [SerializeField] private PowerType specialType;
        [SerializeField] private StatData stat;
        [SerializeField] private EnvironmentVariableData environmentVariable;
        [SerializeField] private EnvironmentVariableSetType environmentVariableSetType;
        [SerializeField] private AfflictionData affliction;
        [SerializeField] private bool isChildEffect = false;
        [SerializeField] private float duration = 1f;
        [SerializeField, Range(0f, 1f)] private float normalizedProcessTime = 1f;
        [SerializeField, Range(0f, 1f)] private float chance = 1f;
        public float power1;
        public float power2;
        public string powerFormula;
        [SerializeField] private float special1;
        [SerializeField] private float special2;
        [SerializeField] private string specialFormula;
        [SerializeField] private bool breaksChainOnMiss;

        public float EvaluatePower(Dictionary<string, float> evaluatedValues)
        {
            return EvaluateValues(powerType, evaluatedValues, power1, power2, powerFormula);
        }

        public float EvaluateSpecial(Dictionary<string, float> evaluatedValues)
        {
            return EvaluateValues(specialType, evaluatedValues, special1, special2, specialFormula);
        }

    }
}
