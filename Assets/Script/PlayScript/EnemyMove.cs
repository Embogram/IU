using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class EnemyMove : MonoBehaviour
{
    public GameObject Player;
    public float MoveSpeed = 4;     //geschwindigkeit
    public float Lives = 1;         //Leben
    private Vector3 playerPosition; //letzte position des Spielers 

    public void Start()//suche beim start Spieler
    {
        
        Player = GameObject.FindGameObjectWithTag("Player");
    }

    public void Update()//berechnet die position des Spielers und fliegt hin
    {

        playerPosition = Player.transform.position;

        Vector3 targetVector = playerPosition - transform.position;

        Quaternion targetRotation = Quaternion.LookRotation(targetVector);

        //transform.Rotation = Quaternion.Slerp(transform.Rotation, targetRotation, Rotation * Time.deltaTime);


        GetComponent<Rigidbody>().linearVelocity = targetVector.normalized * MoveSpeed;

        

    }

    public void Hit(int DMG)//bei treffer wird das Leben reduziert bei 0 wird er zerstört
    {
        Lives -= DMG;

        if (Lives <= 0)
        {
            Destroy(gameObject);
        }
    }
}
