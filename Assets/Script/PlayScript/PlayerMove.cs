using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [Range(1, 10)] 
    
    Vector3 playerPosition;
    
    public float JumpVelocity;      //geschwindigkeit sprung

    public float FallMulti = 2.5f;  //versterkung der schwerkraft wenn in der luft
    public float LowJumpMulti = 2f; //versterkung wenn nur kutz auf leertaste gedrückt wird

    public float Speed;
    private Vector3 inputVector;
    private Vector3 moveVector;

    Rigidbody rb;


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        
    }

    private void Update()//sprung nur wen leertaste gedrückt wird und figur am boden steht
    {



        if (Input.GetButtonDown("Jump")&& isGrounded())
        {
            GetComponent<Rigidbody>().linearVelocity = Vector3.up * JumpVelocity;
        }

        if (rb.linearVelocity.y <= 0)
        {
            rb.linearVelocity += Vector3.up * Physics.gravity.y * (FallMulti - 1) * Time.deltaTime;
        }
        else if (rb.linearVelocity.y >=0 && !Input.GetButton("Jump"))
        {
            rb.linearVelocity += Vector3.up * Physics.gravity.y * (LowJumpMulti - 1) * Time.deltaTime;
        }



        Debug.DrawRay(GetComponent<Rigidbody>().position, Vector3.down,Color.red);//erzeugt eine line zum boden war nur für deebuging
        bool isGrounded()
        {
            return Physics.Raycast(GetComponent<Rigidbody>().position + Vector3.up, Vector3.down, 2f);

        }


    }




}
