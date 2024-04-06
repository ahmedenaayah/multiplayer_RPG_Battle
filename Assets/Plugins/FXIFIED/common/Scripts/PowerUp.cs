using Ares.Examples;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class PowerUp : MonoBehaviour
{

    [SerializeField] private GameObject pickupEffect;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Animal"))
        {
            Pickup();
        }
    }

    void Pickup()
    {
        var effect = Instantiate(pickupEffect, transform.position, transform.rotation);

        gameObject.SetActive(false);
        Destroy(effect, 1);
    }
}
