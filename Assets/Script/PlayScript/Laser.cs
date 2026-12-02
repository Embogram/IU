using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Laser : MonoBehaviour
{

    public float Speed;//geschwindigkeit

    private void Start()//zerstört den Laser nach 5sekunden
    {
        Destroy(gameObject, 5f);
    }

    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)//treffer wird gemeldet projektil entfernt
    {
        other.SendMessage("Hit",1,SendMessageOptions.DontRequireReceiver);
        Destroy(gameObject);
    }
}
