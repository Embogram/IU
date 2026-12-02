using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeaveButton : MonoBehaviour
{
    
    public Color ActiveColor;       //Farbe wenn Maus gedrückt wird
    public float Scale;             //Vergrösserung bei Berührung

    private Vector3 baseScale;      //Normale Größe
    private Vector3 activscale;     //Vergrössert
    private Color baseColor;        //Normale Farbe
    private Transform mash;         //Der Knopf
    private bool activate = false;  //Ob gedrückt ist



    void Start()
    {
        mash = transform.GetChild(0);// farbe und größe der Knöpfe

        baseColor = mash.GetComponent<Renderer>().material.color;

        baseScale = mash.localScale;
        activscale = baseScale * Scale;

    }


    private void OnMouseEnter()//Maus über schalter vergössert und spielt ton
    {
        mash.localScale = activscale;
        GetComponent<AudioSource>().Play();
    }

    private void OnMouseExit()//maus weg wird wieder normal
    {
        mash.localScale = baseScale;
        mash.GetComponent<Renderer>().material.color = baseColor;
        activate = false;
    }

    private void OnMouseDown()//bei klick farbe wechsel 
    {
        mash.GetComponent<Renderer>().material.color = ActiveColor;
        activate = true;
    }

    private void OnMouseUpAsButton()//maustaste loslasen aktion wird ausgeführt
    {

        mash.GetComponent<Renderer>().material.color = baseColor;

        if (activate)
        {
            Application.Quit();//beendet das spiel
        }

    }
}
