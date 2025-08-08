using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject alienPrefab;
    public HealthData healthData;
    public float spawnRange = 5;
    public AudioClip[] audioClips;

    public void spawnAliens(int alienAmount, WavesController waveController)
    {
        for (int i = 0; i < alienAmount; i++)
        {
            Vector3 spawnPosition = Random.insideUnitSphere * spawnRange;
            spawnPosition.y = 1;
            soundFXController.instance.PlaySoundFXClip(audioClips[0], transform,1);
            GameObject alien = Instantiate(alienPrefab, transform.position + spawnPosition, quaternion.identity);
            AlienController alienController = alien.GetComponent<AlienController>();
            alienController.healthData = Instantiate(healthData);
            alienController.waveController = waveController;
        }
        
    }
}