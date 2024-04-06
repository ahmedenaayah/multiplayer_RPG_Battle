using System.Collections;
using System.Collections.Generic;
using Ares.Examples;
using UnityEngine;

[CreateAssetMenu(fileName = "ActorType", menuName = "IGHero/ActorTypeMap")]

/// <summary>A ScriptableObject that maps actor types to their corresponding prefabs.</summary>
public class ActorTypeMap : ScriptableObject
{
    [SerializeField] private ActorMap[] linkActorType;
    [SerializeField] private List<AttackMultiplier> actorMultiplersMap;

    public Dictionary<ActorType, Sprite> actorTypeMap;

    [System.Serializable]
    /// <summary>Represents a map of actors in a game.</summary>
    public class ActorMap
    {
        [SerializeField] private ActorType actorType;
        [SerializeField] private Sprite actorTypeIcon;

        public ActorType ActorsType => actorType;
        public Sprite ActorTypeIcon => actorTypeIcon;
    }
    [System.Serializable]
    /// <summary>Represents an attack multiplier.</summary>
    /// <remarks>An attack multiplier is a value that is used to multiply the base damage of an attack to determine the actual damage dealt.</remarks>
    private class AttackMultiplier
    {
        [SerializeField] private ActorType actorType1;
        [SerializeField] private ActorType actorType2;

        [SerializeField] private float multiplierValue;

        public AttackMultiplier(ActorType actorType1, ActorType actorType2, float multiplierValue)
        {
            this.actorType1 = actorType1;
            this.actorType2 = actorType2;
            this.multiplierValue = multiplierValue;
        }

        public ActorType ActorType1 => actorType1;
        public ActorType ActorType2 => actorType2;

        public float MultiplierValue => multiplierValue;


    }
    /// <summary>Enumerates the different types of actors in a biological system.</summary>

    public enum ActorType
    {
        Antibody, Toxin, Granule, Bacteria, Virus, Algae, Parasites, Fungi, None

    }
    /// <summary>Represents the type of matrix for an actor.</summary>
    public enum ActorMatrix
    {
        Strong, Weak, None
    }
    /// <summary>Gets the actor matrix for a given attack actor type and target actor type.</summary>
    /// <param name="attackActorType">The type of the attacking actor.</param>
    /// <param name="targetActorType">The type of the target actor.</param>
    /// <returns>The actor matrix for the given attack actor type and target actor type.</returns>
    /// <remarks>
    /// The actor matrix is a table that determines the strength of an attack actor against a target actor.
    /// The matrix is defined as follows:
    /// - Antibody: Strong against Bacteria and Parasites, weak against Fungi, none against Virus.
    /// - Granule: Strong against Fungi and Parasites, weak against Virus, none against B
    public ActorMatrix GetActorMatrix(ActorType attackActorType, ActorType targetActorType)
    {
        switch (attackActorType)
        {
            case ActorType.Antibody:
                switch (targetActorType)
                {
                    case ActorType.Virus:
                        return ActorMatrix.None;

                    case ActorType.Bacteria:
                        return ActorMatrix.Strong;

                    case ActorType.Fungi:
                        return ActorMatrix.Weak;

                    case ActorType.Parasites:
                        return ActorMatrix.Weak;
                }

                break;

            case ActorType.Granule:
                switch (targetActorType)
                {
                    case ActorType.Virus:
                        return ActorMatrix.Weak;

                    case ActorType.Bacteria:
                        return ActorMatrix.None;

                    case ActorType.Fungi:
                        return ActorMatrix.Strong;

                    case ActorType.Parasites:
                        return ActorMatrix.Strong;
                }

                break;

            case ActorType.Toxin:
                switch (targetActorType)
                {
                    case ActorType.Virus:
                        return ActorMatrix.Strong;

                    case ActorType.Bacteria:
                        return ActorMatrix.Weak;

                    case ActorType.Fungi:
                        return ActorMatrix.None;

                    case ActorType.Parasites:
                        return ActorMatrix.None;
                }
                break;

            case ActorType.Virus:
                switch (targetActorType)
                {
                    case ActorType.Antibody:
                        return ActorMatrix.None;

                    case ActorType.Granule:
                        return ActorMatrix.Weak;

                    case ActorType.Toxin:
                        return ActorMatrix.Strong;
                }
                break;

            case ActorType.Bacteria:
                switch (targetActorType)
                {
                    case ActorType.Antibody:
                        return ActorMatrix.Strong;

                    case ActorType.Granule:
                        return ActorMatrix.None;

                    case ActorType.Toxin:
                        return ActorMatrix.Weak;
                }
                break;

            case ActorType.Fungi:
                switch (targetActorType)
                {
                    case ActorType.Antibody:
                        return ActorMatrix.Weak;

                    case ActorType.Granule:
                        return ActorMatrix.Strong;

                    case ActorType.Toxin:
                        return ActorMatrix.None;
                }
                break;

            case ActorType.Parasites:
                switch (targetActorType)
                {
                    case ActorType.Antibody:
                        return ActorMatrix.Weak;

                    case ActorType.Granule:
                        return ActorMatrix.Strong;

                    case ActorType.Toxin:
                        return ActorMatrix.None;
                }
                break;
        }
        return ActorMatrix.None;
    }

    /// <summary>Links actor types to their corresponding sprite icons.</summary>
    /// <remarks>Populates the actorTypeMap dictionary with the actor types and their corresponding sprite icons.</remarks>
    public void LinkReferences()
    {
        actorTypeMap = new Dictionary<ActorType, Sprite>(linkActorType.Length);

        foreach (var map in linkActorType)
        {
            actorTypeMap.Add(map.ActorsType, map.ActorTypeIcon);
        }
    }

    /// <summary>Returns the icon associated with a given actor type.</summary>
    /// <param name="actorType">The type of actor.</param>
    /// <returns>The icon associated with the given actor type, or null if no icon is found.</returns>
    public Sprite GetActorTypeIcon(ActorType actorType)
    {
        //var actorType = ActorType.None;

        //foreach (var map in linkActorType)
        //{
        //    if (map.ActorsType.ToString() == actorTypeString)
        //    {
        //        actorType = map.ActorsType;
        //    }
        //}

        if (actorTypeMap.ContainsKey(actorType))
        {
            return actorTypeMap[actorType];
        }
        return null;
    }

    /// <summary>Gets the attack multiplier for a given attacking actor type and target actor type.</summary>
    /// <param name="attackActorType">The type of the attacking actor.</param>
    /// <param name="targetActorType">The type of the target actor.</param>
    /// <returns>The attack multiplier for the given attacking actor type and target actor type.</returns>
    /// <remarks>If no multiplier is found for the given actor types, the default value of 1 is returned.</remarks>
    public float GetActorAttackMultipler(ActorType attackActorType, ActorType targetActorType)
    {
        foreach (var actorMultipier in actorMultiplersMap)
        {
            if (actorMultipier.ActorType1 == attackActorType && actorMultipier.ActorType2 == targetActorType)
            {
                return actorMultipier.MultiplierValue;
            }
        }
        return 1;
    }
    /// <summary>Creates a new list of AttackMultiplier objects.</summary>
    /// <remarks>This method initializes the actorMultiplersMap field to a new empty list of AttackMultiplier objects.</remarks>
    public void CreateNewActorMultiplierReferences()
    {
        actorMultiplersMap = new List<AttackMultiplier>();

    }
    /// <summary>Sets the multiplier for a given attack actor type and target actor type.</summary>
    /// <param name="attackActorType">The type of the attacking actor.</param>
    /// <param name="targetActorType">The type of the target actor.</param>
    /// <param name="multiplier">The multiplier to set.</param>
    public void SetActorMultiplierReference(ActorType attackActorType, ActorType targetActorType, float multiplier)
    {
        var map = new AttackMultiplier(attackActorType, targetActorType, multiplier);
        actorMultiplersMap.Add(map);
    }
    /// <summary>Converts a string value to an ActorType enum value.</summary>
    /// <param name="value">The string value to convert.</param>
    /// <returns>The corresponding ActorType enum value.</returns>
    /// <remarks>If the string value doesn't match any of the ActorType enum values, ActorType.None is returned.</remarks>
    public ActorType GetActorType(string value)
    {
        if (value == ActorType.Antibody.ToString())
        {
            return ActorType.Antibody;
        }
        else if (value == ActorType.Toxin.ToString())
        {
            return ActorType.Toxin;
        }
        else if (value == ActorType.Granule.ToString())
        {
            return ActorType.Granule;
        }
        else if (value == ActorType.Bacteria.ToString())
        {
            return ActorType.Bacteria;
        }
        else if (value == ActorType.Virus.ToString())
        {
            return ActorType.Virus;
        }
        else if (value == ActorType.Fungi.ToString())
        {
            return ActorType.Fungi;
        }
        else if (value == ActorType.Parasites.ToString())
        {
            return ActorType.Parasites;
        }
        return ActorType.None;
    }
}
