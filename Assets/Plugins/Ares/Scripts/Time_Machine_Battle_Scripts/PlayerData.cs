using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Ares.Examples;



[CreateAssetMenu(fileName = "PlayerData", menuName = "TimeMachine/PlayerData")]
public class PlayerData : ScriptableObject
{
    public int levelsCompleted;
    public int coins;
    public int gems;
}
