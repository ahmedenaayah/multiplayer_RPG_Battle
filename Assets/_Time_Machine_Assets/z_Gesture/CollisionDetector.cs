using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionDetector : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D target)
    {
        if (target.name == "Capsule (1)")
        {
            GameObject enemy = GameObject.Find("Character_Alien_Male_02");
            enemy.transform.localScale = new Vector3(3.2f, 3.2f, 3.2f);
        }
    }
    private void OnTriggerExit2D(Collider2D target)
    {
        if (target.name == "Capsule (1)")
        {
            GameObject enemy = GameObject.Find("Character_Alien_Male_02");
            enemy.transform.localScale = new Vector3(3, 3, 3);
        }
    }
}
