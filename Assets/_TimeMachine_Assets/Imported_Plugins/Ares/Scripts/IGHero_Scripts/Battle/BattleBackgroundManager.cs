using Ares.Examples;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;

public class BattleBackgroundManager : MonoBehaviour
{
    [SerializeField] private GameObject[] BackgroundPrefabs;
    [SerializeField] private Transform parent;

    [HideInInspector] public  BattleBackground battleBackground;


    //Temporary
    private BattleBackground[] backgrounds;
    private int backgroundIndex = 0;

    private void Awake()
    {
        //Awake fundtion is defined temporary for testing
        backgrounds = new BattleBackground[BackgroundPrefabs.Length];
        for (int i = 0; i < backgrounds.Length; i++)
        {
            backgrounds[i] = Instantiate(BackgroundPrefabs[i], parent).GetComponent<BattleBackground>();
            backgrounds[i].gameObject.SetActive(false);
        }
    }

    public void SetRandomBackground()
    {
        var randomBackground = Random.Range(0, BackgroundPrefabs.Length);
        battleBackground = Instantiate(BackgroundPrefabs[randomBackground], parent).GetComponent<BattleBackground>();
        backgroundIndex = randomBackground;
    }

    public void NextBack()
    {
        if (backgroundIndex < backgrounds.Length - 1)
        {
            backgrounds[backgroundIndex].gameObject.SetActive(false);
            backgroundIndex++;
            backgrounds[backgroundIndex].gameObject.SetActive(true);
            battleBackground = backgrounds[backgroundIndex].GetComponent<BattleBackground>();
        }
    }

    public void PrevBack()
    {
        if (backgroundIndex > 0)
        {
            backgrounds[backgroundIndex].gameObject.SetActive(false);
            backgroundIndex--;
            backgrounds[backgroundIndex].gameObject.SetActive(true);
            battleBackground = backgrounds[backgroundIndex].GetComponent<BattleBackground>();
        }
    }
}
