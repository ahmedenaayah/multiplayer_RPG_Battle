using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HumanTrigger : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "item")
        { 
            SceneManager.LoadScene(Strings.PLAY_GROUND_LEVEL);
            print("yess");
        }
    }
}
