using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Ares;
using Ares.Examples;
using UnityEngine.EventSystems;
using UnityEngine.Events;
public class ConsumableItemEffectManager : BattleDelayElement
{
  
    public EffectPosition effectLaunchPosition;
    public EffectPosition effectHitPosition;

    public AbilityData actorAbility;
    public Actor[] actorTarget;
     private bool hasActionsPerformed;

    public GameObject effect;


    protected override void Start()
    {
        base.Start();
     
    }
    public void InitReferences( GameObject effect)
    {
        this.effect = effect;     
    }

  

    /// <summary>
    /// object instantiaion on attackAnimation play
    /// </summary>
    public void ThrowAttackEffect( )
    {
         hasActionsPerformed = false;
 
        for (var i = 0; i < actorTarget.Length; i++)
        {
             SpawnAttackHitEffectProjectile.Instance.firePoint = actorTarget[i].actorComponentHolder.gameObject;

            var hitPoint = actorTarget[i].throwAttack.effectHitPosition.gameObject;

            //SpawnAttackHitEffectProjectile.Instance.target = hitPoint ? hitPoint : actorTarget[i].gameObject;
            SpawnAttackHitEffectProjectile.Instance.target = hitPoint ? hitPoint.gameObject : gameObject;
            SpawnAttackHitEffectProjectile.Instance.targetActor = actorTarget[i];

            SpawnAttackHitEffectProjectile.Instance.throwAttack = null;
            SpawnAttackHitEffectProjectile.Instance.consumableItemEffectManager = this;

            SpawnAttackHitEffectProjectile.Instance.effectToSpawn = effect;



            SpawnAttackHitEffectProjectile.Instance.SpawnVFX();


        }

        RequestBattleDelayLock((gameObject.name + " throw"), DelayRequestReason.AbilityEvent);


    }

    /// <summary>
    /// ReleaseBattleDelayLock on onjects hit target
    /// </summary>
    public void AbilityDelayManage()
    {
        if (!hasActionsPerformed)
        {
            hasActionsPerformed = true;
       

            ReleaseBattleDelayLock((gameObject.name + " throw"));
            //Debug.LogError(" Target Hitted  Releasing Lock");

        }
    }
}
