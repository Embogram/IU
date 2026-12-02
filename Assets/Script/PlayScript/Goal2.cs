using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Goal2 : MonoBehaviour//beim berühren wird der Bossraum geladen
{
   public void OnTriggerEnter(Collider other)
    {
        SceneManager.LoadScene(3);
    }
}

