using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialCircleSpawner : MobsterSpawnerScript
{
    //This needs to inherit from the mobster spawner
    // Start is called before the first frame update
    void Start()
    {
        baseSpawnChance = 1.0f;
        SpawnObject();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
