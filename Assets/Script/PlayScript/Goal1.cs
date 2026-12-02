using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Goal1 : MonoBehaviour
{
   public void OnTriggerEnter(Collider other)//beim berühren wird lvl 2 geladen
    {
        SceneManager.LoadScene(2);
    }
}

