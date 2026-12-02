using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Boss : MonoBehaviour
{
    public float Speed;         // Geschwindigkeit
    public float live = 10;     //Leben 

    private Rigidbody rb;
    private Vector3 position;

    
    void Start()//Startposition
    {
        rb = GetComponent<Rigidbody>();
        position = rb.position;
    }

    
    void Update()//Boss sucht sich eine neue Position und bewegt sich hin
    {
        if (rb.position == position)
        {
           position =new Vector3(Random.Range(-10.0f, 10.0f), Random.Range(-10.0f, 10.0f), 0); 
        }


        rb.position = Vector3.MoveTowards(rb.position, position, Speed*Time.deltaTime);
        



    }

    public void Hit(int DMG)//entfernt Lebenspunkte vom Boss bei Tod kommt abschluss Bildschirm
    {
        live -= DMG;

        if (live <= 0)
        {
            Destroy(gameObject);
            SceneManager.LoadScene(5);

        }
    }

}
