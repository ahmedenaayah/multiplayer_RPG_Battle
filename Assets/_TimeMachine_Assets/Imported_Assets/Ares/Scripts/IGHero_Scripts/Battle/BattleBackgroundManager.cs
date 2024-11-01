using Ares.Examples;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;

public class BattleBackgroundManager : MonoBehaviour
{
    [SerializeField] private GameObject finalBattleBackgroundPrefab;

    [SerializeField] private GameObject[] BackgroundPrefabs;
    [SerializeField] private Transform parent;

    [HideInInspector] public  BattleBackground battleBackground; 
  
    public void SetRandomBackground()
    {
        if (BattleManager2D.IsFinalBattle)
        {
            battleBackground = Instantiate(finalBattleBackgroundPrefab, parent).GetComponent<BattleBackground>();
        }
        else
        {
            var randomBackground = Random.Range(0, BackgroundPrefabs.Length);
            battleBackground = Instantiate(BackgroundPrefabs[randomBackground], parent).GetComponent<BattleBackground>();
        }
    }

  
}
