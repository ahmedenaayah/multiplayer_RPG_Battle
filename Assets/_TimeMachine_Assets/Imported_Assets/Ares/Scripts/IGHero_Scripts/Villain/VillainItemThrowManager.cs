using System.Collections.Generic;
using UnityEngine;
namespace Ares.Examples
{

    /// <summary>Manages the throwing of villain items during a battle  whenever hero uses special attack on villain.</summary>
    /// <remarks>Inherits from BattleDelayElement.</remarks>
    public class VillainItemThrowManager : BattleDelayElement
    {
        [SerializeField] private GameObject itemThrowPrefab;

        [HideInInspector] public AbilityData actorAbility;
        [HideInInspector] public Actor actorTarget;
        [HideInInspector] public Actor actor;
        [HideInInspector] public bool itemDroppped;
        public List<int> itemDropIds = new List<int>();
        [HideInInspector] public float itemDropChance;
        private bool hasActionsPerformed;

        /// <summary>Drops an item with the specified ID.</summary>
        /// <param name="id">The ID of the item to drop.</param>
        /// <remarks>
        ///     This method instantiates a VillainItemThrow prefab and sets its properties based on the item with the specified ID.
        ///     The prefab is then positioned at the current position of the object that this method is called on.
        ///     A battle delay lock is requested to prevent other actions from being performed while the item is being thrown.
        /// </remarks>
        public void DropItem(int id)
        {
            if (!itemDroppped)
            {
                itemDroppped = true;
                hasActionsPerformed = false;

                var targetHit = Instantiate(itemThrowPrefab).GetComponent<VillainItemThrow>();
                var currentItems = GameManager.Instance.items;

                for (var i = 0; i < currentItems.Length; i++)
                {
                    if (currentItems[i].consumableItemId == id)
                    {
                        targetHit.spriteRenderer.sprite = currentItems[i].itemIcon;
                        break;
                    }
                }

                targetHit.transform.position = transform.position;
                targetHit.duration = 2;
                targetHit.throwAttack = this;
                RequestBattleDelayLock(name, DelayRequestReason.AbilityEvent);
            }
        }


        /// <summary>Manages the delay for an ability.</summary>
        /// <remarks>
        /// If no actions have been performed, sets the itemDropped flag to false, sets the hasActionsPerformed flag to true,
        /// and releases the battle delay lock.
        /// </remarks>
        public void AbilityDelayManage()
        {
            if (!hasActionsPerformed)
            {
                itemDroppped = false;
                hasActionsPerformed = true;

                ReleaseBattleDelayLock(name);
            }
        }
    }
}
