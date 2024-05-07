using UnityEngine;

namespace Ares
{
    [System.Serializable]
    public class AbilityAction : ChainableAction
    {
        public enum TargetType { ChosenTarget, Self, RandomEnemy, RandomAlly, SelectedVillain, SelectedHero, RandomActor, AllHeroes, AllVillains }

        public enum AbilityActionTargetType { Self, RandomHero, RandomEnemy, RandomAlly, SelectedVillain, SelectedHero, RandomActor, AllHeroes, AllVillains }// IG_HERO CHANGE
        public AbilityActionTargetType abilityActionTargetType;// IG_HERO CHANGE
        public TargetType TargetMode { get { return targetType; } set { targetType = value; } }// IG_HERO CHANGE
        public int stages;
        [SerializeField] private TargetType targetType;
        public bool hasDifferentTargets;// IG_HERO CHANGE
        public enum SpecialHealTargets { Allies, Villains }// IG_HERO CHANGE
        public SpecialHealTargets specialHealTargets;// IG_HERO CHANGE
        public bool useDefaultActionDelay = true;// IG_HERO CHANGE
    }
}
