using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    public GameObject Enemy; //Vorlage Gegner

    public float SpawnTime; //zeit zwischen den Spawnen
    public float Border = 14f;  //Bereich für die Höhe


    void Start()//startet Spawn des ersten gegeners
    {
        InvokeRepeating("SpawnEnemy",SpawnTime, SpawnTime);

        
        
    }

    
    void SpawnEnemy()//erzeugt den gegner auf zufälliger y position
    {
        
        Vector3 SpawPosition = transform.position;

        SpawPosition.y = Random.Range(-Border,Border);

        Instantiate(Enemy, SpawPosition, Enemy.transform.rotation);
    }


}
