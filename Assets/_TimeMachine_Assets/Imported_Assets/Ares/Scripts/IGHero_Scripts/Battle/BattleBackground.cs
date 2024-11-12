using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleBackground : MonoBehaviour
{
    public RawImage background;

    [Space]

    public Transform heroPosition_1;
    public Transform heroPosition_2;
    public Transform heroPosition_3;

    [Space]

    public Transform villainPosition_1;
    public Transform villainPosition_2;
    public Transform villainPosition_3;

    [Space]
    public Transform bossPosition;

    private void Awake()
    {
        heroPosition_1.GetComponent<Image>().enabled = false;
        heroPosition_2.GetComponent<Image>().enabled = false;
        heroPosition_3.GetComponent<Image>().enabled = false;
        villainPosition_1.GetComponent<Image>().enabled = false;
        villainPosition_2.GetComponent<Image>().enabled = false;
        villainPosition_3.GetComponent<Image>().enabled = false;
        bossPosition.GetComponent<Image>().enabled = false;
    }

}