using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Ares.Examples
{
    /// <summary>
    /// throws a object towards the target actor
    /// </summary>
    public class ThrowAttack : BattleDelayElement
    {
        //public int actorID;
        [Space]
        public EffectPosition effectLaunchPosition;
        public EffectPosition effectHitPosition;

        public AbilityData actorAbility;
        public Actor[] actorTarget;
        public Actor actor;
        private bool hasActionsPerformed;

        public GameObject regularAttack, specialAttack;

       
        /// <summary>
        /// link references
        /// </summary>
        protected override void Start()
        {
            base.Start();
            this.actor = GetComponent<Actor>();
            if (this.actor)
            {
                this.actor.OnAbilityStart.AddListener(OnAbilityStart);
            }
        }
        public void InitReference(Actor actorRef, GameObject regularEffect, GameObject specialEffect)
        {
            regularAttack = regularEffect;
            specialAttack = specialEffect;

            this.actor = actorRef;
            this.actor.OnAbilityStart.AddListener(OnAbilityStart);

           // print(string.Format("{0} regular attck = {1} : special attack {2} ",gameObject.name,regularAttack,specialAttack));
        }

        /// <summary>
        /// on ability(attack) starts select target to throw object
        /// </summary>
        /// <param name="ability"></param>
        /// <param name="targets"></param>
        private void OnAbilityStart(Ability ability, Actor[] targets)
        {
            if (ability.Data == actorAbility)
            {
                actorTarget = targets;
            }
        }

        /// <summary>
        /// object instantiaion on attackAnimation play
        /// </summary>
        public void ThrowAttackEffect()
        {
            if ((actor.actorComponentHolder.hero &&(actor.actorComponentHolder.heroCharacterData.actor_Type!= ActorTypeMap.ActorType.Healer))||
                (actor.actorComponentHolder.villain && (actor.actorComponentHolder.villainCharacterData.actor_Type!= ActorTypeMap.ActorType.Healer)))
            {
                if (actorAbility)
                {
                    hasActionsPerformed = false; 

                    for (var i = 0; i < actorTarget.Length; i++)
                    {
                        //                    Debug.Log(actor.DisplayName+ " ATTACKING  " + actorTarget[i].DisplayName+ " actorAbility DisplayName " + actorAbility.DisplayName + " actorAbility Description " + actorAbility.Description);
                        SpawnAttackHitEffectProjectile.Instance.firePoint = effectLaunchPosition ? effectLaunchPosition.gameObject : gameObject;

                        var hitPoint = actorTarget[i].GetComponent<ThrowAttack>().effectHitPosition.gameObject;

                        //SpawnAttackHitEffectProjectile.Instance.target = hitPoint ? hitPoint : actorTarget[i].gameObject;
                        SpawnAttackHitEffectProjectile.Instance.target = hitPoint ? hitPoint.gameObject : gameObject;
                        SpawnAttackHitEffectProjectile.Instance.targetActor = actorTarget[i];

                        SpawnAttackHitEffectProjectile.Instance.throwAttack = this;

                        if (actorAbility.abilityType == BattleInteractorData.AbilityType.Regular)
                        {

                            SpawnAttackHitEffectProjectile.Instance.effectToSpawn = regularAttack;
                        }
                        else if (actorAbility.abilityType == BattleInteractorData.AbilityType.Special)
                        {
                            SpawnAttackHitEffectProjectile.Instance.effectToSpawn = specialAttack;
                        }

                        SpawnAttackHitEffectProjectile.Instance.SpawnVFX();

                        /*   var targetHit = Instantiate(actor.hero ? actor.hero.attackThrowPrefab : actor.villain.attackThrowPrefab).GetComponent<HitTarget>();
                           targetHit.target = actorTarget[i].transform;
                           targetHit.duration = actor.hero ? actor.hero.AttackDuration : actor.villain.AttackDuration;

                           if (actorAbility.abilityType == BattleInteractorData.AbilityType.Regular)
                           {
                               targetHit.targetHitEffect = actor.hero ? actor.hero.regularTargetHitEffectPrefab : actor.villain.regularTargetHitEffectPrefab;
                           }
                           else if (actorAbility.abilityType == BattleInteractorData.AbilityType.Special)
                           {
                               targetHit.targetHitEffect = actor.hero ? actor.hero.specialTargetHitEffectPrefab : actor.villain.specialTargetHitEffectPrefab;
                           }

                           targetHit.throwAttack = this;
                           if (launchPosition)
                           {
                               targetHit.transform.position = launchPosition.position;
                           }
                           else
                           {
                               targetHit.transform.position = transform.position;
                           }*/
                    }


                    if (actorAbility.abilityType == BattleInteractorData.AbilityType.Special)
                    {
                        //actor.LooseIG(actor.MaxIG);
                    }

                    RequestBattleDelayLock((gameObject.name + " throw"), DelayRequestReason.AbilityEvent);
                }
            }
        }

        /// <summary>
        /// ReleaseBattleDelayLock on onjects hit target
        /// </summary>
        public void AbilityDelayManage()
        {
            if (!hasActionsPerformed)
            {
                hasActionsPerformed = true;
                actor.hitTarget = true;

                ReleaseBattleDelayLock((gameObject.name + " throw"));
                //Debug.LogError(" Target Hitted  Releasing Lock");

            }
        }
    }
}
