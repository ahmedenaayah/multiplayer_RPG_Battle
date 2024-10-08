using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;

public class StatsManager : MonoBehaviour
{
    [SerializeField] PlayerData playerData;

    [SerializeField] private TMP_Text textValue;

    [SerializeField] private Stat_Type stat;
    private enum Stat_Type
    {
        coins,gems,
    }
    public void Update()
    {
        if (stat == Stat_Type.coins)
        {
            textValue.text = playerData.coins.ToString();
        }
        else if (stat == Stat_Type.gems)
        {
            textValue.text = playerData.gems.ToString();
        }
    }

    /*
     *  Worlds           Descriptions 
     *                      Needed
     *  
     *  City           -     4
     *  Dungeon        -     3
     *  BattleRoyale   -     3
     *  Samurai        -     3
     *  Knights        -     2
     *  SciFiCity      -     2
     *  Viking         -     1
     *  Nature         -     1
     *  Heist          -     1
     */
}
