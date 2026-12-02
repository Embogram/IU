using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class Cross : MonoBehaviour
{

    public GameObject Crosshair;//Fadenkreuz
    
    public GameObject player; // is Wisp
    public GameObject BulletPrefab;//vorlage projektil
    public GameObject BulletStart;//abschusspunkt Projektil

    public float BulletSpeed = 60.0f;//geschwindigkeit 

    private Vector3 target;   //ziel position

    private float laserTime = 1;    //zeit zum letzten schuss
    private float fireRate = 0.5f;  //schussintervall



    void Start()//mauszeiger verschwindet
    {
        Cursor.visible = false;

    }


    void Update()//mausposition im Bildschirm
    {
        target = transform.GetComponent<Camera>()
            .ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, transform.position.z));
        Crosshair.transform.position = new Vector2(target.x, target.y);
        //wisp dreht sich zur mausposition
        Vector3 difference = target - player.transform.position;
        float rotationZ = Mathf.Atan2(difference.y, difference.x) * Mathf.Rad2Deg;
        player.transform.rotation = Quaternion.Euler(0.0f, 0.0f, rotationZ);

        //schussintervall 
        if (laserTime < fireRate)
        {
            laserTime += Time.deltaTime;
        }
        else if (Input.GetMouseButton(0))//maus drücken schuss in zielrichtung
        {

            float distance = difference.magnitude;
            Vector2 direction = difference / distance;
            direction.Normalize();
            fireBullet(direction, rotationZ);
            laserTime = 0;

        }
        
        void fireBullet(Vector2 direction, float rotationZ)//erzeugt ein projektil
        {
            GameObject b = Instantiate(BulletPrefab) as GameObject;
            b.transform.position = BulletStart.transform.position;
            b.transform.rotation = Quaternion.Euler(0.0f, 0.0f, rotationZ);
            b.GetComponent<Rigidbody>().linearVelocity = direction * BulletSpeed;
        }

        if (Input.GetKeyDown(KeyCode.Escape))//esc zurück ins hauptmenü
        {
            SceneManager.LoadScene(0);
        }

    }
}