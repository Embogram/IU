using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Move : MonoBehaviour
{
    private Vector3 inputVector;    //eingabe der horizontalachse
    private Vector3 moveVector;     //bewegungs geschwindigkeit
    public float Speed = 2f;        //laufgeschwindigkeit

    private void Update()// liest die eingabe und setzt die geschwindigkeit
    {

        inputVector.x = Input.GetAxis("Horizontal");



        moveVector = inputVector;



        moveVector.x *= Speed;
        moveVector.y = GetComponent<Rigidbody>().linearVelocity.y;
        moveVector.z *= Speed;

        GetComponent<Rigidbody>().linearVelocity = moveVector;

    }

    private void OnTriggerEnter(Collider other)//bei berührung mit feind,fall oder boss ladet Gameover screen
    {
        if (other.transform.tag== "Enemy")
        {
            LastGameScene.lastLoadedSceneIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(4);
        }
        
    }

}
