using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleBackground : MonoBehaviour
{
    public Sprite[] backgrounds;
    public Image image;
    private int backgroundIndex = 0;

    void Start()
    {
        //Random_Background();
        image.sprite = backgrounds[0];

        var worldIndex = PlayerPrefsConfiguration.GetCurrentWorldID()-1;
        worldIndex = 90;
        if(worldIndex <backgrounds.Length)
        {
            image.sprite = backgrounds[worldIndex];
        }
        else
        {
            backgroundIndex = Random.Range(0, backgrounds.Length);
            image.sprite = backgrounds[backgroundIndex];
        }
    }

    private void Random_Background()
    {
        //backgroundIndex = Random.Range(0, backgrounds.Length);
        //image.sprite = backgrounds[backgroundIndex];
        //print(backgroundIndex);
    }
    public void NextBack()
    {
        if (backgroundIndex < backgrounds.Length - 1)
        {
            backgroundIndex++;
            image.sprite = backgrounds[backgroundIndex];
            print(backgroundIndex);
        }
    }

    public void PrevBack()
    {
        if (backgroundIndex > 0)
        {
            backgroundIndex--;
            image.sprite = backgrounds[backgroundIndex];
            print(backgroundIndex);
        }
    }
}
