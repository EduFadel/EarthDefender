using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WavesController : MonoBehaviour
{
    public List<SpawnerController> ships;
    public int[] aliensPerWave = { 1, 2, 3, 4 };
    public float timeBetweenWaves = 5f;

    public int currentWave = 0;
    public int aliensAlive = 0;
    public bool isWaitingNextWave;

    void Start()
    {
        GameObject[] spawnerObjects = GameObject.FindGameObjectsWithTag("Spawner");

        foreach (GameObject obj in spawnerObjects)
        {
            SpawnerController spawner = obj.GetComponent<SpawnerController>();
            if (spawner != null)
            {
                ships.Add(spawner);
            }
            else
            {
                Debug.LogWarning("Objeto com tag 'Spawner' não tem o script SpawnerController");
            }
        }
        StartCoroutine(WaitNextWave());
    }

    // Update is called once per frame
    void Update()
    {
        if (aliensAlive == 0 && !isWaitingNextWave)
        {
            StartCoroutine(WaitNextWave());
        }
    }

    IEnumerator WaitNextWave()
    {
        isWaitingNextWave = true;
        yield return new WaitForSeconds(timeBetweenWaves);
        isWaitingNextWave = false;
        StartNextWave();
    }

    void StartNextWave()
    {
        if (currentWave >= aliensPerWave.Length)
        {
            Debug.Log("Você venceu a invasão!");
        }
        else
        {
            int aliensToSpawn = aliensPerWave[currentWave];


            foreach (var ship in ships)
            {
                ship.spawnAliens(aliensToSpawn, this);
                aliensAlive += aliensToSpawn;
            }

            currentWave++;
        }
    }

    public void onAlienKilled()
    {
        aliensAlive--;
    }
}