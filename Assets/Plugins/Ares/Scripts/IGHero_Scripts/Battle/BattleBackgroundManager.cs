using Ares.Examples;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleBackgroundManager : MonoBehaviour
{
    [SerializeField] private GameObject[] BackgroundPrefabs;
    [SerializeField] private Transform parent;

    [HideInInspector] public  BattleBackground battleBackground;


    //Temporary
    private GameObject[] backgrounds;
    private int backgroundIndex = 0;

    public AnchorGameObject[] heroAnchor;
    public AnchorGameObject[] villainAnchor;

    private void Awake()
    {
        //Awake fundtion is defined temporary for testing
        backgrounds = new GameObject[BackgroundPrefabs.Length];
        for(int i = 0; i < backgrounds.Length; i++)
        {
            backgrounds[i] = Instantiate(BackgroundPrefabs[i], parent);
            backgrounds[i].SetActive(false);
        }
    }

    public void SetRandomBackground()
    {
        var randomBackground = Random.Range(0, BackgroundPrefabs.Length);
        battleBackground = Instantiate(BackgroundPrefabs[randomBackground], parent).GetComponent<BattleBackground>();
        backgroundIndex = randomBackground;
    }

    public Vector3 GetHeroNewPosition(int heroParentIndex)
    {
        switch(heroParentIndex)
        {
            case 0:
                return battleBackground.heroPosition1;
            case 1:
                return battleBackground.heroPosition2;
            case 2:
                return battleBackground.heroPosition3;
            default:
                return Vector3.zero;
        }
    }

    public Vector3 GetVillainNewPosition(int villainParentIndex)
    {
        switch (villainParentIndex)
        {
            case 0:
                return battleBackground.villainPosition1;
            case 1:
                return battleBackground.villainPosition2;
            case 2:
                return battleBackground.villainPosition3;
            default:
                return Vector3.zero;
        }
    }

    public void NextBack()
    {
        if (backgroundIndex < backgrounds.Length - 1)
        {
            backgrounds[backgroundIndex].SetActive(false);
            backgroundIndex++;
            backgrounds[backgroundIndex].SetActive(true);
            battleBackground = backgrounds[backgroundIndex].GetComponent<BattleBackground>();
            ChangeActorsPositions();
        }
    }

    public void PrevBack()
    {
        if (backgroundIndex > 0)
        {
            backgrounds[backgroundIndex].SetActive(false);
            backgroundIndex--;
            backgrounds[backgroundIndex].SetActive(true);
            battleBackground = backgrounds[backgroundIndex].GetComponent<BattleBackground>();
            ChangeActorsPositions();
        }
    }

    private void ChangeActorsPositions()
    {
        for (int i = 0; i < heroAnchor.Length; i++)
        {
            heroAnchor[i].anchorOffset = GetHeroNewPosition(i);
        }
        for (int i = 0; i < villainAnchor.Length; i++)
        {
            villainAnchor[i].anchorOffset = GetVillainNewPosition(i);
        }
    }
}
