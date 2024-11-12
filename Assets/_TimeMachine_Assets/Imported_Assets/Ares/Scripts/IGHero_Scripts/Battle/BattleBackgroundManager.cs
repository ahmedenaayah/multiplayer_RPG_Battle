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
    internal static BattleBackground currentBackgroundBg;

    public void SetRandomBackground()
    {
        if (BattleManager2D.IsFinalBattle)
        {
            // Instantiate the final battle background if it's the final battle
            battleBackground = Instantiate(finalBattleBackgroundPrefab, parent).GetComponent<BattleBackground>();
        }
        else
        {
            if (UI_Manager.isBattleRestart)
            {
                // Use the previously used background if the battle is restarting
                battleBackground = Instantiate(currentBackgroundBg, parent).GetComponent<BattleBackground>();
                UI_Manager.isBattleRestart = false;
                Debug.Log("IS GAME RESTART: " + UI_Manager.isBattleRestart);
            }
            else if (!UI_Manager.isBattleRestart)
            {
                // Pick a random background if not restarting
                int randomIndex = Random.Range(0, BackgroundPrefabs.Length);
                GameObject selectedBackground = BackgroundPrefabs[randomIndex];
                battleBackground = Instantiate(selectedBackground, parent).GetComponent<BattleBackground>();

                // Update the current background to the one just instantiated
                currentBackgroundBg = selectedBackground.GetComponent<BattleBackground>();
                Debug.Log("IS GAME NOT RESTART: " + UI_Manager.isBattleRestart);
            }
        }
    }


}
