using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public float minTime=1;
    public float maxTime = 5;
    public GameObject spawnObjects;
    // Start is called before the first frame update
    void Start()
    {
        Invoke("spawn", 3);
    }

    void spawn()
    {
        Instantiate(spawnObjects,this.transform);
        Invoke("spawn", Random.Range(minTime,maxTime));
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
