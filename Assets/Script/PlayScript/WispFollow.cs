using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WispFollow : MonoBehaviour
{
    public float Speed;             //geschwindigkeit Wisp
    public Transform WispWay;       //ziel wo sich der wisp hinbewegt
    
    private Vector3 playerPosition;   //position des spielers
    private Rigidbody rb;               //der wisp

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

   
    void Update()//bewegt den wisp zum spieler
    {

        if (rb.position != WispWay.position)
        {
            rb.position = Vector3.MoveTowards(rb.position, WispWay.position, Speed * Time.deltaTime);
        }

    

        Vector3 targetVector = playerPosition - transform.position;

        


    }
}
