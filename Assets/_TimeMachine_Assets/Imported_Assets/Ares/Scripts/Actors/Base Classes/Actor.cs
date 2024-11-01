using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Ares.Extensions;
using DamageNumbersPro;
using UnityEngine;
using UnityEngine.Events;

namespace Ares
{
    public abstract class Actor : MonoBehaviour
    {
        public ActorHighlighter.HighlightType highlighterApplied = ActorHighlighter.HighlightType.Default;
        //Events
        public IntEvent OnHPChange { get; private set; }
        public UnityEvent OnHPDeplete { get; private set; }
        public IntEvent OnDefenceChange { get; private set; } // IG_Hero Change


        public IntEvent OnIGChange { get; private set; }//IG_Hero Change
        public UnityEvent OnIGBlowUp { get; private set; }//IG_Hero Change
        public UnityEvent OnIGDeplete { get; private set; }//IG_Hero Change


        public Ability_StringEvent OnAbilityPreparationStart { get; private set; }
        public Ability_Int_StringEvent OnAbilityPreparationUpdate { get; private set; }
        public Ability_BoolEvent OnAbilityPreparationEnd { get; private set; }

        public AbilityEvent OnAbilityRecoveryStart { get; private set; }
        public Ability_Int_StringEvent OnAbilityRecoveryUpdate { get; private set; }
        public Ability_BoolEvent OnAbilityRecoveryEnd { get; private set; }

        public Ability_ActorsEvent OnAbilityStart { get; private set; }
        public Actors_Ability_AbilityActionEvent OnAbilityActionProcess { get; private set; }
        public Actors_Ability_AbilityActionEvent OnAbilityActionEnd { get; private set; }
        public Actors_Ability_AbilityActionEvent OnAbilityActionMiss { get; private set; }
        public Actor_Ability_AbilityActionEvent OnAbilityActionAvoid { get; private set; }
        public Ability_ActorsEvent OnAbilityEnd { get; private set; }

        public Item_StringEvent OnItemPreparationStart { get; private set; }
        public Item_Int_StringEvent OnItemPreparationUpdate { get; private set; }
        public Item_BoolEvent OnItemPreparationEnd { get; private set; }

        public ItemEvent OnItemRecoveryStart { get; private set; }
        public Item_Int_StringEvent OnItemRecoveryUpdate { get; private set; }
        public Item_BoolEvent OnItemRecoveryEnd { get; private set; }

        public Item_ActorsEvent OnItemStart { get; private set; }
        public Actors_Item_ItemActionEvent OnItemActionProcess { get; private set; }
        public Actors_Item_ItemActionEvent OnItemActionEnd { get; private set; }
        public Actors_Item_ItemActionEvent OnItemActionMiss { get; private set; }
        public Actor_Item_ItemActionEvent OnItemActionAvoid { get; private set; }
        public Item_ActorsEvent OnItemEnd { get; private set; }

        public AfflictionEvent OnAfflictionObtain { get; private set; }
        public AfflictionEvent OnAfflictionStart { get; private set; }
        public Affliction_IntEvent OnAfflictionStageChange { get; private set; }
        public Affliction_IntEvent OnAfflictionDurationChange { get; private set; }
        public Affliction_AfflictionActionEvent OnAfflictionActionProcess { get; private set; }
        public Affliction_AfflictionActionEvent OnAfflictionActionEnd { get; private set; }
        public Affliction_AfflictionActionEvent OnAfflictionActionAvoid { get; private set; }
        public AfflictionEvent OnAfflictionEnd { get; private set; }
        public AfflictionEvent OnAfflictionCure { get; private set; }

        public Stat_IntEvent OnStatBuff { get; private set; }
        public Stat_IntEvent OnStatDebuff { get; private set; }

        //Getters for serialized fields (to keep Editor UI functionality)
        public string DisplayName { get { return displayName; } }
        public Character Hero { get { return hero; } }
        public int MaxHP { get { return maxHP; } }
        public int MaxIG { get { return maxIG; } }      //IG_Hero Change
        public Ability[] Abilities { get { return abilities; } }
        public HashSet<Affliction> Afflictions { get { return afflictions; } }
        public List<TemporaryBuff> TemporaryBuffs { get { return temporaryBuffs; } }
        public Ability FallbackAbility { get { return fallbackAbility; } }
        public Dictionary<string, Stat> Stats { get { return statsMap; } }
        public bool IsCastingAbility { get; private set; }
        public bool IsUsingItem { get; private set; }
        public bool IsProcessingOwnAffliction { get; private set; }
        public bool hasRandomTarget;    //IG_Hero Change
        public bool hasMaterial;//IG_Hero Change
        public int nextRoundSpeed;//IG_Hero Change
        public bool defendActive;//IG_Hero Change
        public AfflictionData afflictionOnThisActor;//IG_Hero Change
        public AfflictionData.AfflictionType AfflictionType { get { return afflictionType; } }//IG_Hero Change
        public int HP
        {
            get
            {
                return hp;
            }
            private set
            {
                int newHp = Mathf.Clamp(value, 0, maxHP);

                OnHPChange.Invoke(newHp);

                if (newHp > HP)
                {
                    // Handle healing
                    Debug.Log(" healing...");
                   actorComponentHolder.LaunchHealingEffect();
                }

                hp = newHp;

                if (hp == 0)
                {
                    OnHPChange.Invoke(0);

                    Afflictions.RemoveWhere(a => a.Data.CureOnAfflictedDeath);

                    OnHPDeplete.Invoke();
                }
               
            }
        }
        #region IG_Hero Change
        public int IG
        {
            get
            {
                
                return ig;
            }
            private set
            {
                int newIG = Mathf.Clamp(value, 0, maxIG);

                OnIGChange.Invoke(newIG);
                ig = newIG;

                if (ig == maxIG)
                {
                    // To Do

                    //Afflictions.RemoveWhere(a => a.Data.CureOnAfflictedDeath);
                    OnIGBlowUp.Invoke();
                }
                if (ig == 0)
                {
                    if (actorComponentHolder.igBar.enabled)
                    {
                        OnIGDeplete.Invoke();
                    }
                }
            }
        }
        #endregion IG_Hero Change
        //Misc. properties
        public Battle Battle { get; private set; } //Only used as a convenience reference
        public BattleGroup Group { get { return Battle.ActorInfo[this].Group; } } //Only used as a convenience reference

        //Public fields
        public Inventory inventory;

        //Actual fields for Editor UI
        [SerializeField] private string displayName = "Actor Name";
        [SerializeField] private Character hero;
        public AfflictionData.AfflictionType afflictionType = AfflictionData.AfflictionType.None;
        [SerializeField] private int ig; //IG_Hero Change
        [SerializeField] private int maxIG;//IG_Hero Change
        [SerializeField] private int hp;
        [SerializeField] private int maxHP;
        [SerializeField] private Ability[] abilities;
        [SerializeField] private Ability fallbackAbility;
        [SerializeField] private List<Stat> stats;
        private Dictionary<string, Stat> statsMap;
        private HashSet<Affliction> afflictions;
        private List<TemporaryBuff> temporaryBuffs;
        private List<DelayRequest> abilityEndDelays;
        private HashSet<BattleDelayElement> abilityEndDelayLocks;


        
        public Examples.HeroDefend heroDefend;//IG_Hero Change
        public Examples.ActorComponentHolder actorComponentHolder;//IG_Hero Change
        public int currentDefend;//IG_Hero Change
        public bool actorTurn;//IG_Hero Change

        private bool abilityEndedForcily = false;

        public int IgUseCount = 2;

        public int ActorID;

        public Ares.Examples.ThrowAttack throwAttack;

        public bool actorInTirednessState;
        public bool actorInConfusionState;

        public bool popUpShown = false;

#if UNITY_EDITOR
        //private void OnValidate()
        //{
        //    maxHP = Mathf.Max(0, maxHP);
        //    hp = Mathf.Clamp(hp, 0, maxHP);

        //    maxIG = Mathf.Max(0, maxIG);
        //    ig = Mathf.Clamp(ig, 0, maxIG);
        //}

        //private void Reset()
        //{
        //    hp = maxHP = 100;
        //    abilities = new Ability[0];
        //}
#endif

        private void Awake()
        {
            popUpShown = false;
            actorInTirednessState = false;
            abilityEndedForcily = false;
            // GetComponentInParent<Examples.ActorComponentHolder>().transform.localScale = new Vector2(1, 1); //IG_Hero Change
            OnHPChange = new IntEvent();
            OnHPDeplete = new UnityEvent();

            #region IG_Hero Change
            OnIGChange = new IntEvent();
            OnIGBlowUp = new UnityEvent();
            OnIGDeplete = new UnityEvent();

            OnDefenceChange = new IntEvent();
            #endregion IG_Hero Change
            OnAbilityPreparationStart = new Ability_StringEvent();
            OnAbilityPreparationUpdate = new Ability_Int_StringEvent();
            OnAbilityPreparationEnd = new Ability_BoolEvent();

            OnAbilityRecoveryStart = new AbilityEvent();
            OnAbilityRecoveryUpdate = new Ability_Int_StringEvent();
            OnAbilityRecoveryEnd = new Ability_BoolEvent();

            OnAbilityStart = new Ability_ActorsEvent();
            OnAbilityActionProcess = new Actors_Ability_AbilityActionEvent();
            OnAbilityActionEnd = new Actors_Ability_AbilityActionEvent();
            OnAbilityActionMiss = new Actors_Ability_AbilityActionEvent();
            OnAbilityActionAvoid = new Actor_Ability_AbilityActionEvent();
            OnAbilityEnd = new Ability_ActorsEvent();

            OnItemPreparationStart = new Item_StringEvent();
            OnItemPreparationUpdate = new Item_Int_StringEvent();
            OnItemPreparationEnd = new Item_BoolEvent();

            OnItemRecoveryStart = new ItemEvent();
            OnItemRecoveryUpdate = new Item_Int_StringEvent();
            OnItemRecoveryEnd = new Item_BoolEvent();

            OnItemStart = new Item_ActorsEvent();
            OnItemActionProcess = new Actors_Item_ItemActionEvent();
            OnItemActionEnd = new Actors_Item_ItemActionEvent();
            OnItemActionMiss = new Actors_Item_ItemActionEvent();
            OnItemActionAvoid = new Actor_Item_ItemActionEvent();
            OnItemEnd = new Item_ActorsEvent();

            OnAfflictionObtain = new AfflictionEvent();
            OnAfflictionStart = new AfflictionEvent();
            OnAfflictionStageChange = new Affliction_IntEvent();
            OnAfflictionDurationChange = new Affliction_IntEvent();
            OnAfflictionActionProcess = new Affliction_AfflictionActionEvent();
            OnAfflictionActionEnd = new Affliction_AfflictionActionEvent();
            OnAfflictionActionAvoid = new Affliction_AfflictionActionEvent();
            OnAfflictionEnd = new AfflictionEvent();
            OnAfflictionCure = new AfflictionEvent();

            OnStatBuff = new Stat_IntEvent();
            OnStatDebuff = new Stat_IntEvent();

            afflictions = new HashSet<Affliction>();
            temporaryBuffs = new List<TemporaryBuff>();

            abilityEndDelays = new List<DelayRequest>();
            abilityEndDelayLocks = new HashSet<BattleDelayElement>();

            OnAbilityStart.AddListener((a, t) => { IsCastingAbility = true; });
            OnAbilityEnd.AddListener((a, t) => { IsCastingAbility = false; });
            OnItemStart.AddListener((a, t) => { IsUsingItem = true; });
            OnItemEnd.AddListener((a, t) => { IsUsingItem = false; });


            OnAfflictionStart.AddListener(a => { IsProcessingOwnAffliction = a.Afflicter == this; });

            OnAfflictionEnd.AddListener(a => { IsProcessingOwnAffliction = false; });

            OnAbilityPreparationEnd.AddListener((a, i) => { if (i) { a.preparationTurnsRemaining = 0; } });
            OnAbilityRecoveryEnd.AddListener((a, i) => { if (i) { a.recoveryTurnsRemaining = 0; } });
            OnItemPreparationEnd.AddListener((it, i) => { if (i) { it.preparationTurnsRemaining = 0; } });
            OnItemRecoveryEnd.AddListener((it, i) => { if (i) { it.recoveryTurnsRemaining = 0; } });

            #region IG_Hero Change
           
             actorComponentHolder = GetComponentInParent<Examples.ActorComponentHolder>();
            #endregion IG_Hero Change
            SetupStats();
        }

        #region IG_Hero Change
        public void ChangeHp(int value)
        {
            HP = value;
        }
        public bool HasIG()
        {
            return false;
            return ig > 0;
            //	return true;

        }
        #endregion IG_Hero Change
        public void SetupStats(bool sort = false)
        {
            statsMap = new Dictionary<string, Stat>(System.StringComparer.OrdinalIgnoreCase);

            if (stats == null)
            {
                stats = new List<Stat>();
            }

            stats.RemoveAll(s => s.Data == null);

            foreach (StatData statData in StatData.All)
            {
                bool needsAdding = true;

                foreach (Stat stat in stats)
                {
                    if (stat.Data == statData)
                    {
                        statsMap.Add(stat.Data.name, stat);

                        needsAdding = false;
                        break;
                    }
                }

                if (needsAdding)
                {
                    Stat stat = new Stat(statData);

                    statsMap.Add(stat.Data.name, stat);
                    stats.Add(stat);
                }
            }

            if (sort)
            {
                stats.OrderBy(s => s);
            }
        }
        #region IG_Hero Change - > IG fields added
      
        public void Init(string displayName, Character hero, int hp, int maxHP, int ig, int maxIG, Dictionary<string, int> stats, Ability[] abilities,
                         Ability fallbackAbility, HashSet<Affliction> afflictions, Inventory inventory)
        {
            this.displayName = displayName;
            if (hero != null)
            {
                this.hero = hero;
            }
            this.hp = hp;
            this.maxHP = maxHP;

            this.ig = ig;
            this.maxIG = maxIG;

            this.fallbackAbility = fallbackAbility;
            this.abilities = abilities == null ? new Ability[0] : abilities;
            this.afflictions = afflictions == null ? new HashSet<Affliction>() : afflictions;
            this.inventory = inventory;

            foreach (KeyValuePair<string, int> statInfo in stats)
            {
                Stats[statInfo.Key].baseValue = statInfo.Value;
            }
        }
        #endregion IG_Hero Change

        public void LinkToBattle(Battle battle)
        {
            Battle = battle;
        }

        #region IG_Hero Change -> for defend functionality takeDamage method modified
        /// <summary>Inflicts damage on the actor.</summary>
        /// <param name="power">The amount of damage to inflict.</param>
        /// <returns>The amount of damage taken.</returns>
        /// <remarks>
        /// If the actor has a shield activated and is a hero, no damage is taken.
        /// The damage inflicted is multiplied by the attacking actor's attack multiplier.
        /// If a tutorial is in progress, the damage taken may be modified.
        /// If the actor has a defend active, the damage taken may be reduced or negated.
        /// </remarks>
        public int TakeDamage(int power)
        {
            if (actorComponentHolder.heroDefend && Examples.GameManager.Instance.hasShieldActivated)
            {
                return 0;
            }


            var attackingActor = actorComponentHolder.battleManager.battle.GetCurrentActor();

            var attackingActorType = attackingActor.actorComponentHolder.hero ? attackingActor.actorComponentHolder.heroCharacterData.actor_Type : attackingActor.actorComponentHolder.villainCharacterData.actor_Type;
            var targetActorType = actorComponentHolder.hero ? actorComponentHolder.heroCharacterData.actor_Type : actorComponentHolder.villainCharacterData.actor_Type;

            var multiplier = Examples.GameManager.Instance.actorTypeMap.GetActorAttackMultipler(attackingActorType, targetActorType);

        //    Debug.Log(displayName + " original power  " + power + " multiplier " + multiplier);

            power = (int)(power * multiplier);
//            Debug.Log(displayName + " Taking Damage -  " + power);

            var debugString = "Last Damage Taken " + power + " From " + attackingActor.displayName;

            if (TutorialManager.tutorialInProgress)
            {
                if (TutorialManager.hitPlasma)
                {
                    power = hp / 2;

                }
                else if (TutorialManager.exitToxyFromBattle)
                {
                    power = hp;
                }
            }
            if (defendActive)
            {
                int takeDamage = 0;
                int currentDefendDamage = currentDefend;
                currentDefendDamage -= power;

                //Debug.LogError(power + " <- looseHp  defend->  "+ Stats["defense"].baseValue+ "  current defend> " + currentDefendDamage);


                if (currentDefendDamage <= 0)
                {
                    heroDefend.DestroyDefendShield();
                    power = (int)(-currentDefendDamage);
                    //                    Debug.LogError(".. " + power);
                    currentDefendDamage = 0;

                    takeDamage = power;

                    Vector3 spawnPosition = new Vector3(actorComponentHolder.gameObject.transform.position.x, actorComponentHolder.gameObject.transform.position.y + 4f, actorComponentHolder.gameObject.transform.position.z);
                    DamageNumber damageNumber = actorComponentHolder.takeDamageAmountText.Spawn(spawnPosition, "-" + Mathf.Max(0, takeDamage));

                }


                currentDefend = currentDefendDamage;

                heroDefend.UpdateDefendShield();

                power = takeDamage;

                debugString += "\n DefendApplied Damage : " + power;




            }
            else
            {

                Vector3 spawnPosition = new Vector3(actorComponentHolder.gameObject.transform.position.x, actorComponentHolder.gameObject.transform.position.y + 4f, actorComponentHolder.gameObject.transform.position.z);
                DamageNumber damageNumber = actorComponentHolder.takeDamageAmountText.Spawn(spawnPosition, "-" + Mathf.Max(0, power));


            }
            int oldHP = HP;

            HP -= Mathf.Max(0, power);



            actorComponentHolder.debugString = debugString;

            if (actorComponentHolder.heroDefend)
            {
                 //AudioManager.Instance.PlaySfx(AudioClipId.SWORD_Hit_Armor_Hard_RR4_mono_OneShot, 0f);
            }
            else
            {
                 //AudioManager.Instance.PlaySfx(AudioClipId.GORE_Splat_Hit_Bubbles_mono_OneShot, 0f);
            }
            if (attackingActor.actorComponentHolder.hero && actorComponentHolder.hero!=true)
            {


                if (attackingActor.actorComponentHolder.heroCharacterData.coinReward > 0)
                {
                   // Debug.Log(displayName + " Coin Reward   " + attackingActor.actorComponentHolder.heroCharacterData.coinReward);

                    Vector3 spawncoinRewardPosition = new Vector3(actorComponentHolder.gameObject.transform.position.x, actorComponentHolder.gameObject.transform.position.y+5f, actorComponentHolder.gameObject.transform.position.z);
                    DamageNumber coinReward = actorComponentHolder.coinDropText.Spawn(spawncoinRewardPosition, "" + attackingActor.actorComponentHolder.heroCharacterData.coinReward);
                    //   coinReward.SetFollowedTarget(actorComponentHolder.battleManager.coinsText.transform);


                    PlayerPrefsConfiguration.SetCoins(PlayerPrefsConfiguration.currentPlayerId, PlayerPrefsConfiguration.GetCoins(PlayerPrefsConfiguration.currentPlayerId) + attackingActor.actorComponentHolder.heroCharacterData.coinReward);
                    StartCoroutine(updateCoinsAndGems(actorComponentHolder.battleManager.coinsText, attackingActor.actorComponentHolder.heroCharacterData.coinReward));

                }

                if (attackingActor.actorComponentHolder.heroCharacterData.gemReward > 0)
                {
                  //  Debug.Log(displayName + " gem Reward   " + attackingActor.actorComponentHolder.heroCharacterData.gemReward);

                    Vector3 spawnGemRewardPosition = new Vector3(actorComponentHolder.gameObject.transform.position.x, actorComponentHolder.gameObject.transform.position.y + 5f, actorComponentHolder.gameObject.transform.position.z);
                    DamageNumber gemReward = actorComponentHolder.gemDropText.Spawn(spawnGemRewardPosition, "" + attackingActor.actorComponentHolder.heroCharacterData.gemReward);
                    //   coinReward.SetFollowedTarget(actorComponentHolder.battleManager.coinsText.transform);
                    PlayerPrefsConfiguration.SetGems(PlayerPrefsConfiguration.currentPlayerId, PlayerPrefsConfiguration.GetGems(PlayerPrefsConfiguration.currentPlayerId) + attackingActor.actorComponentHolder.heroCharacterData.gemReward);
                    // this.actorComponentHolder.battleManager.gemsText.number = PlayerPrefsConfiguration.GetGems(PlayerPrefsConfiguration.currentPlayerId);
                    StartCoroutine(updateCoinsAndGems(actorComponentHolder.battleManager.gemsText, attackingActor.actorComponentHolder.heroCharacterData.gemReward));
                }

            }
            if(actorComponentHolder.villain)
            {
                Debug.Log(actorComponentHolder.villain+"  Taking Damage");
            }
            return oldHP - HP;
        }
        #endregion IG_Hero Change
        public int Heal(int power)
        {
            int oldHP = HP;

            HP += Mathf.Max(0, power);


     

                Vector3 spawnPosition = new Vector3(actorComponentHolder.gameObject.transform.position.x, actorComponentHolder.gameObject.transform.position.y + 4f, actorComponentHolder.gameObject.transform.position.z);
                DamageNumber damageNumber = actorComponentHolder.healedAmountText.Spawn(spawnPosition,"+"+ Mathf.Max(0, power));

            return HP - oldHP;
        }

        public IEnumerator updateCoinsAndGems(DamageNumber amountText, int increaseAmount)
        { 
            for (int i = 1; i < 3; i++)
            {
                amountText.SetScale(1.5f);
                yield return new WaitForSeconds(Random.Range(0.1f, 0.2f));

                amountText.SetScale(1f);
                yield return new WaitForSeconds(Random.Range(0.05f, 0.2f));

                amountText.SetScale(1.5f);
                yield return new WaitForSeconds(Random.Range(0.1f, 0.2f));

                if (i==2)
                {
                    amountText.number += increaseAmount;
                    amountText.UpdateText();
                }
                amountText.SetScale(1f);
                yield return new WaitForSeconds(Random.Range(0.1f, 0.2f));
            }
          
        }
       
    /// <summary>Reduces the current IG (Influence Gauge) by a certain amount.</summary>
    /// <returns>The amount by which the IG was reduced.</returns>
    /// <remarks>
    /// If the character is a hero, the IG reduction is determined by the maximum IG and the number of times the hero has used IG.
    /// Otherwise, the IG reduction is determined by the maximum IG only.
    /// </remarks>
    public int LooseIG()
        {
            int power = maxIG;

            if (actorComponentHolder.heroDefend)
            {
                IgUseCount = IgUseCount <= 0 ? 1 : IgUseCount;
                power = maxIG / (IgUseCount--);
            }
            int oldIG = IG;

            IG -= Mathf.Max(0, power);

            return oldIG - IG;
        }

        /// <summary>Increases the IG (Influence Gauge) by a given amount of power.</summary>
        /// <param name="power">The amount of power to increase the IG by.</param>
        /// <returns>The difference between the new IG value and the old IG value.</returns>
        /// <remarks>If the character is a hero, plays a sound effect and sets the IgUseCount to 2.</remarks>
        public int GainIG(int power)
        {
            if (actorComponentHolder.heroDefend)
            {
                //AudioManager.Instance.PlaySfx(AudioClipId.GLASS_Fragment_11_mono_OneShot, 0f);

                IgUseCount = 2;
            }
            int oldIG = IG;

            IG += Mathf.Max(0, power);

            return IG - oldIG;
        }

        public int BuffStat(StatData statData, int stages)
        {
            return BuffStat(Stats[statData.name], stages);
        }

        public int BuffStat(Stat stat, int stages)
        {
            int oldStage = stat.Stage;

            if (stages > 0)
            {
                OnStatBuff.Invoke(stat, Mathf.Min(stat.Stage + stages, stat.Data.MaxStage));
                stat.Buff(stages);
            }
            else
            {
                OnStatDebuff.Invoke(stat, Mathf.Max(stat.Stage - stages, stat.Data.MinStage));
                stat.Debuff(-stages);
            }

            return stat.Stage - oldStage;
        }

        public int Afflict(AfflictionData afflictionData, int stage, int currentBattleTurn, Actor inflicter)
        {
            Affliction affliction = afflictions.FirstOrDefault(a => a.Data == afflictionData);

            if (affliction == null)
            {
                if (actorComponentHolder.heroDefend && Examples.GameManager.Instance.hasShieldActivated)
                {
                    return 0;
                }
                affliction = new Affliction(afflictionData, stage, currentBattleTurn, inflicter);

                afflictions.Add(affliction);
                OnAfflictionObtain.Invoke(affliction);
                affliction.OnObtain(inflicter, this);

                return 1;
            }

            switch (affliction.Data.DoubleSetDurationBehaviour)
            {
                case DoubleSetDurationAction.IncreaseByOne:
                    OnAfflictionDurationChange.Invoke(affliction, 1);

                    affliction.RoundsRemaining++;

                    break;
                case DoubleSetDurationAction.ResetToStart:
                    if (affliction.RoundInflicted != Battle.CurrentRound)
                    {
                        OnAfflictionDurationChange.Invoke(affliction, Battle.CurrentRound - affliction.RoundInflicted);

                        affliction.ResetEndTurn(Battle.CurrentRound);
                    }
                    break;
            }

            switch (affliction.Data.DoubleSetStageBehaviour)
            {
                case DoubleSetStageAction.IncreaseByOne:
                    if (affliction.Stage < affliction.Data.MaxStage)
                    {
                        OnAfflictionStageChange.Invoke(affliction, 1);

                        affliction.Stage++;

                        return 1;
                    }
                    break;
                case DoubleSetStageAction.ModifyByValue:
                    int newStage = Mathf.Clamp(affliction.Stage + stage, affliction.Data.MinStage, affliction.Data.MaxStage);

                    if (newStage != affliction.Stage)
                    {
                        OnAfflictionStageChange.Invoke(affliction, newStage - affliction.Stage);

                        affliction.Stage += stage;

                        return stage;
                    }
                    break;
                case DoubleSetStageAction.SetToValue:
                    if (stage != affliction.Stage)
                    {
                        OnAfflictionStageChange.Invoke(affliction, stage - affliction.Stage);

                        affliction.Stage = stage;

                        return stage - affliction.Stage;
                    }
                    break;
            }

            return 0;
        }

        public int Cure(AfflictionData afflictionData, int stages)
        {
            return Cure(afflictions.FirstOrDefault(a => a.Data == afflictionData), stages);
        }

        public int Cure(Affliction affliction, int stages)
        {
            if (affliction != null)
            {
                if (stages == -1)
                {
                    OnAfflictionCure.Invoke(affliction);
                    affliction.OnEnd(this);
                    afflictions.Remove(affliction);

                    return affliction.Stage;
                }
                else
                {
                    int delta = Mathf.Max(0, stages);

                    if (delta == 0)
                    {
                        return 0;
                    }

                    int oldStage = affliction.Stage;
                    int newStage = Mathf.Max(affliction.Stage - delta, affliction.Data.MinStage);

                    OnAfflictionStageChange.Invoke(affliction, newStage);

                    if (newStage > oldStage)
                    {
                        affliction.OnStageIncrease(this);
                    }
                    else
                    {
                        affliction.OnStageDecrease(this);
                    }

                    affliction.Stage -= delta;

                    if (affliction.Stage < affliction.Data.MinStage)
                    {
                        OnAfflictionCure.Invoke(affliction);
                        affliction.OnEnd(this);
                        afflictions.Remove(affliction);
                    }

                    return oldStage - affliction.Stage;
                }

            }

            return 0;
        }

        public int Worsen(AfflictionData afflictionData, int stages)
        {
            return Worsen(afflictions.FirstOrDefault(a => a.Data == afflictionData), stages);
        }

        public int Worsen(Affliction affliction, int stages)
        {
            if (affliction != null)
            {
                if (stages < 1)
                {
                    return 0;
                }
                else
                {
                    int delta = Mathf.Max(0, stages);
                    int oldStage = affliction.Stage;
                    int newStage = Mathf.Min(affliction.Stage + delta, affliction.Data.MaxStage);

                    OnAfflictionStageChange.Invoke(affliction, newStage);

                    if (newStage > oldStage)
                    {
                        affliction.OnStageIncrease(this);
                    }
                    else
                    {
                        affliction.OnStageDecrease(this);
                    }

                    affliction.Stage += delta;

                    return oldStage - affliction.Stage;
                }

            }

            return 0;
        }

        public BattleInteractorData.HitStatus PerformHitTest(Actor caster, AbilityData ability, AbilityAction action)
        {
            //Speed, evasiveness, type immunity, etc. can be incorporated here

            if (Random.Range(0f, 1f) <= action.HitChance)
            {
                return BattleInteractorData.HitStatus.Hit;
            }

            return BattleInteractorData.HitStatus.Evade;
        }

        public BattleInteractorData.HitStatus PerformHitTest(Actor caster, ItemData item, AbilityAction action)
        {
            //Speed, evasiveness, item immunity, etc. can be incorporated here

            if (Random.Range(0f, 1f) <= action.HitChance)
            {
                return BattleInteractorData.HitStatus.Hit;
            }

            return BattleInteractorData.HitStatus.Evade;
        }

        public BattleInteractorData.HitStatus PerformHitTest(Actor inflicter, AfflictionData affliction, AfflictionAction action)
        {
            //Special evade effects etc. can be incorporated here

            if (Random.Range(0f, 1f) <= action.HitChance)
            {
                return BattleInteractorData.HitStatus.Hit;
            }

            return BattleInteractorData.HitStatus.Evade;
        }

        //Ability confirmations
        public void ConfirmAbilityActionSuccess(Actor[] targets, Ability ability, AbilityAction action)
        {//, System.Action<Actor, Ability, AbilityAction> onProcessCallback){
            VerboseLogger.Log(string.Format("{0} succesfully landed ability {1}'s {2} action on {3}", DisplayName, ability.Data.DisplayName, action.Action,
                string.Join(",", targets.Select(t => t.displayName).ToArray())));
            if (abilityEndedForcily == false)
            {
                StartCoroutine(ScheduleOnAbilityActionProcessedAndEnded(targets, ability, action));
            }
        }

        public void ConfirmAbilityActionFail(Actor[] targets, Ability ability, BattleInteractorData.HitStatus[] hitStatuses, AbilityAction action, bool canEndAbility)
        {
            VerboseLogger.Log(string.Format("{0} did not land ability {1}'s {2} action on {3}", DisplayName, ability.Data.DisplayName, action.Action,
                string.Join(",", targets.Select(t => t.displayName).AresZip(hitStatuses, (t, h) => string.Format("{0} ({1})", t, h)).ToArray())));

            OnAbilityActionMiss.Invoke(targets, ability, action);
            OnAbilityActionEnd.Invoke(targets, ability, action);

            if (action.BreaksChainOnMiss && canEndAbility)
            {
                OnAbilityEnd.Invoke(ability, targets);
            }
        }

        public void ConfirmAbilityActionAvoid(Actor caster, Ability ability, BattleInteractorData.HitStatus hitStatus, AbilityAction action)
        {
            VerboseLogger.Log(string.Format("{0} avoided ability {1}'s {2} action from {3}", DisplayName, ability.Data.DisplayName, action.Action, caster.DisplayName));

            OnAbilityActionAvoid.Invoke(caster, ability, action);
        }

        //Item confirmations
        public void ConfirmItemActionSuccess(Actor[] targets, Item item, ItemAction action)
        {//, System.Action<Actor, Ability, AbilityAction> onProcessCallback){
            VerboseLogger.Log(string.Format("{0} succesfully landed item {1}'s {2} action on {3}", DisplayName, item.Data.DisplayName, action.Action,
                string.Join(",", targets.Select(t => t.displayName).ToArray())));

            StartCoroutine(ScheduleOnItemActionProcessedAndEnded(targets, item, action));
        }

        public void ConfirmItemActionFail(Actor[] targets, Item item, BattleInteractorData.HitStatus[] hitStatuses, ItemAction action, bool canEndItem)
        {
            VerboseLogger.Log(string.Format("{0} did not land item {1}'s {2} action on {3} (Hit status: x)", DisplayName, item.Data.DisplayName, action.Action,
                string.Join(",", targets.Select(t => t.displayName).AresZip(hitStatuses, (t, h) => string.Format("{0} ({1})", t, h)).ToArray())));

            OnItemActionMiss.Invoke(targets, item, action);
            OnItemActionEnd.Invoke(targets, item, action);

            if (action.BreaksChainOnMiss && canEndItem)
            {
                OnItemEnd.Invoke(item, targets);
            }
        }

        public void ConfirmItemActionAvoid(Actor caster, Item item, BattleInteractorData.HitStatus hitStatus, ItemAction action)
        {
            VerboseLogger.Log(string.Format("{0} avoided item {1}'s {2} action from {3}", DisplayName, item.Data.DisplayName, action.Action, caster.DisplayName));

            OnItemActionAvoid.Invoke(caster, item, action);
        }

        //Affliction confirmations
        public void ConfirmAfflictionActionSuccess(Affliction affliction, AfflictionAction action)
        {
            VerboseLogger.Log(string.Format("{0} succesfully got afflicted by {1} ({2})", DisplayName, affliction.Data.DisplayName, action.Action));

            StartCoroutine(ScheduleOnAfflictionActionProcessedAndEnded(affliction, action));
        }

        public void ConfirmAfflictionActionFail(Affliction affliction, BattleInteractorData.HitStatus[] hitStatus, AfflictionAction action, bool canEndAffliction)
        {
            VerboseLogger.Log(string.Format("{0} avoided afflicted action {1}", DisplayName, affliction.Data.DisplayName));

            //Debug.LogError(".... Affliction FAIL");

            OnAfflictionActionAvoid.Invoke(affliction, action);
            OnAfflictionActionEnd.Invoke(affliction, action); //V1.3

            if (action.BreaksChainOnMiss && canEndAffliction)
            {
                OnAfflictionEnd.Invoke(affliction);
            }
        }

        public void AddAbilityEndDelay(float delay)
        {
            abilityEndDelays.Add(new DelayRequest(delay));
        }

        public void AddAbilityEndDelayLock(BattleDelayElement requestor)
        {
            abilityEndDelayLocks.Add(requestor);
        }

        public void ReleaseAbilityEndDelayLock(BattleDelayElement requestor)
        {
            //            Debug.LogError("REmoving lock "+requestor.name);
            abilityEndDelayLocks.Remove(requestor);
        }
        private bool applyActionsOnTarget;
        public bool hitTarget;
        public bool itemDropped = false;

        #region IG_Hero Change -> for custom ig Actor ActionFunctionality method modified
        private IEnumerator ScheduleOnAbilityActionProcessedAndEnded(Actor[] targets, Ability ability, AbilityAction action)
        { //TODO: Move these to Battle.cs?

            yield return new WaitForSeconds(action.Duration * action.NormalizedProcessTime);
 
            /* for (int i = 0; i < targets.Length; i++)
                 Debug.LogError(".... attack " + displayName + "  Target " + targets[i].displayName + "  " + action.Action + " ThrowAttackDepend " + !action.useDefaultActionDelay);
 */
            //Debug.LogError("...Action Delay STARTED For "+ action.Action);
            ability.Data.useDefaultActionDelay = action.useDefaultActionDelay;

            hitTarget = (ability.Data.useDefaultActionDelay);

            while (!applyActionsOnTarget)
            {
                yield return null;
                //              	 Debug.LogError(displayName + "...  waiting ... for hit  1");
                if (hitTarget)
                {
                    hitTarget = false;
                    applyActionsOnTarget = true;
                    //	Debug.LogError("... ienumeatero 2 after wait ");
                    OnAbilityActionProcess.Invoke(targets, ability, action);

                    yield return new WaitForSeconds(action.Duration * (1f - action.NormalizedProcessTime));
                    //	Debug.LogError("...Action Delay COMPLETED  ");
                    float startTime = Time.time;
                    float maxDelay = abilityEndDelays.Count > 0 ? abilityEndDelays.Max(d => d.TimeRemaining) : 0f;

                    while (maxDelay > 0 || abilityEndDelayLocks.Count > 0)
                    {
                        abilityEndDelays.RemoveAll(d => d.TimeRemaining == 0f);
                        maxDelay = abilityEndDelays.Count > 0 ? abilityEndDelays.Max(d => d.TimeRemaining) : 0f;

                        yield return null;
                    }

                    //                    Debug.LogError(displayName+" ability action end INVOKE  HP-> "+hp); 

                    OnAbilityActionEnd.Invoke(targets, ability, action);



                    if (ability.Data.Actions[ability.Data.Actions.Count - 1] == action)
                    {
                        OnAbilityEnd.Invoke(ability, targets);
                    }
                    else
                    {
                        if (hp <= 0)
                        {
                            if (abilityEndedForcily == false)
                            {
                                /* on first ability action actor ability does not ended check following 
                             * if attacking actor dies in some cases
                          * like in confusion state or in other
                           * ignore its other action such as affliction or other healing action etc.
                                   * in that situation end its ability before actor exit from the battle
                              */
                                abilityEndedForcily = true;
                                Debug.LogError(displayName + " ability END Forcilyt ");
                                OnAbilityEnd.Invoke(ability, targets);
                                actorComponentHolder.battleManager.battle.ForcilyEndAbility();



                            }
                        }
                    }
                }   
            }

            if (!itemDropped)
            {
                if (actorComponentHolder.heroDefend)
                {
                    if (ability.Data.abilityType == BattleInteractorData.AbilityType.Special)
                    {
                        itemDropped = true;
                        if (targets[0].actorComponentHolder.heroDefend == null)
                        {
                            //Examples.VillainItemThrowManager targetHit = targets[0].GetComponent<Examples.VillainItemThrowManager>();

                           // if (targetHit.itemDropIds.Count > 0)
                            {
                                int itemDropId = Random.Range(0, 5);
                                Examples.GameManager.Instance.recievedItemsIds.Add(itemDropId);

                                //								Debug.LogError("Item Dropping 111  ///////////////");


                                //targetHit.DropItem(itemDropId);
                            }
                        }
                    }
                }
            }



            hitTarget = false;
            applyActionsOnTarget = false;
        }
        #endregion IG_Hero Change
        private IEnumerator ScheduleOnItemActionProcessedAndEnded(Actor[] targets, Item item, ItemAction action)
        {
            yield return new WaitForSeconds(action.Duration * action.NormalizedProcessTime);
            yield return null;

            OnItemActionProcess.Invoke(targets, item, action);

            yield return new WaitForSeconds(action.Duration * (1f - action.NormalizedProcessTime));

            OnItemActionEnd.Invoke(targets, item, action);

            if (item.Data.Actions[item.Data.Actions.Count - 1] == action)
            {
                OnItemEnd.Invoke(item, targets);
            }
        }
        #region IG_Hero Change - > commented  a line for stopping affliction on actor turn end
        private IEnumerator ScheduleOnAfflictionActionProcessedAndEnded(Affliction affliction, AfflictionAction action)
        {
            yield return new WaitForSeconds(action.Duration * action.NormalizedProcessTime);

            //            Debug.LogError(displayName + " .... Affliction END Shecdule");

            OnAfflictionActionProcess.Invoke(affliction, action);

            yield return new WaitForSeconds(action.Duration * (1f - action.NormalizedProcessTime));

            OnAfflictionActionEnd.Invoke(affliction, action);

            if (affliction.Data.Actions[affliction.Data.Actions.Count - 1] == action)
            {
                //OnAfflictionEnd.Invoke(affliction);
            }
        }
        #endregion IG_Hero Change
    }
}
