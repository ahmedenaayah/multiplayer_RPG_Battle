using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using MalbersAnimations.Events;
using UnityEditor;
using Ares.Examples;
using UnityEngine.Windows;
using System.Linq;

public class PlayerCollisions : MonoBehaviour
{
    [HideInInspector]
    public GameObject RedPipe;

    private BattlePopupButtons UIManager;
    private MalbersAnimations.MalbersInput input;
    private TreasureChestSpawner managerScript;

    private bool isExecuted = false;
    private void Awake()
    {
        UIManager = GameObject.FindGameObjectWithTag("MobileCanvas").gameObject.GetComponentInChildren<BattlePopupButtons>();
        input = gameObject.GetComponent<MalbersAnimations.MalbersInput>();
        managerScript = GameObject.FindGameObjectWithTag("ItemsSpawningManager").GetComponent<TreasureChestSpawner>();
    }
    private void OnCollisionEnter(Collision target)
    {
        if (target.gameObject.tag == "Prison")
        {
            StartCoroutine(Prison(target.gameObject.transform));
        }
        //if (target.gameObject.tag == "BossBattle") 
        //{
        //    input.enabled = false;
        //    UIManager.BattlePopupPanel.SetActive(true);
        //    RedPipe = target.gameObject;
        //}
        if (target.gameObject.tag == "Hero")
        {
            if (isExecuted == false)
            {
                isExecuted = true;
                var collider = target.gameObject.GetComponent<SphereCollider>();
                collider.enabled = false;

                managerScript.Currentworld.BossBattle.isBattleCompleted = true;
                int nextLevel = managerScript.worldData.worlds.IndexOf(managerScript.Currentworld) + 1;
                 //StartCoroutine(ShowLevelCompletedPanel());
                Invoke("ShowLevelCompletedPanel_", 2f);
            }
        }
    }
    IEnumerator Prison(Transform transform)
    {
        int count = 0;
        while (count != 20) 
        {

            Vector3 position = new Vector3(transform.position.x, transform.position.y + 0.5f, transform.position.z);
            transform.position = position;
            count++;

            yield return new WaitForSeconds(Time.deltaTime);
        }
    }
}
