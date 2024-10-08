using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class test : MonoBehaviour
{
    //[SerializeField]   int additionMultiplier = 10;// = slider1.value;
    //[SerializeField] int powerMultiplier = 2;// = slider2.value;
    //[SerializeField] int divisionMultiplier = 7;// = slider3.value;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(startC());
    }
    IEnumerator startC()
    {
        int l = 1;
        while (l < 50)
        {
            int xpT = CalculateXPForLevel(l);
            Debug.Log("Level" + l + "XPT" + xpT);
            l++;
        }
        yield return new WaitForSeconds(10);
        StartCoroutine(startC());


    }
    public  int CalculateXPForLevel(int level)
    {
        int baseXP = 100;  // The base XP required for the first level-up.
        float growthRate = 1.05f;  // This is the growth rate per level; 15% increase per level.

        // Calculate XP required for the given level using exponential growth formula
        if (level == 1)
        {
            return baseXP-99;  // Level 1 to Level 2 XP threshold
        }
        else
        {
            return (int)Math.Floor(baseXP * Math.Pow(growthRate, level - 1))-99;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
