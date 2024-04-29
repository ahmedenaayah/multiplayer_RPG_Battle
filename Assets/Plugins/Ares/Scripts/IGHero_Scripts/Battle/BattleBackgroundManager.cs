using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleBackgroundManager : MonoBehaviour
{
    [SerializeField] private GameObject[] BackgroundPrefabs;
    [SerializeField] private Transform parent;

    [HideInInspector] public BattleBackground battleBackground;

    //Temporary
    private GameObject[] backgrounds;
    private int backgroundIndex = 0;

    private void Awake()
    {
        backgrounds = new GameObject[BackgroundPrefabs.Length];
        for(int i = 0; i < backgrounds.Length; i++)
        {
            backgrounds[i] = Instantiate(BackgroundPrefabs[i], parent);
            backgrounds[i].SetActive(false);
        }
        backgrounds[backgroundIndex].SetActive(true);
    }

    public void SetRandomBackground()
    {
        var randomBackground = Random.Range(0, BackgroundPrefabs.Length);
        battleBackground = Instantiate(BackgroundPrefabs[randomBackground], parent).GetComponent<BattleBackground>();
    }

    public void SetActorPositions(Vector3 vectorToChange, Vector3 newVector)
    {
        vectorToChange = newVector;
    }

    public void NextBack()
    {
        if (backgroundIndex < backgrounds.Length - 1)
        {
            backgrounds[backgroundIndex].SetActive(false);
            backgroundIndex++;
            backgrounds[backgroundIndex].SetActive(true);
        }
    }

    public void PrevBack()
    {
        if (backgroundIndex > 0)
        {
            backgrounds[backgroundIndex].SetActive(false);
            backgroundIndex--;
            backgrounds[backgroundIndex].SetActive(true);
        }
    }
}
