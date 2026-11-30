using UnityEngine;
using UnityEngine.UI;

public class WaveManager : MonoBehaviour
{
    public int waveLevel=3;
    public float waveRate=1.5f;
    public Transform[] spawnPoint;
    public int liveEnemy;
    public GameObject enemyPrefab;

    public Text waveLevelText;

    public GameObject testCap;
    void Start()
    {
        liveEnemy = 0;
        waveLevelText.text = waveLevel.ToString();
        waveStart();
    }
    void Update()
    {
        int enemy = GameObject.FindGameObjectsWithTag("Enemy").Length;
        if (enemy == 0)
        {
            waveLevel++;
            waveLevelText.text = waveLevel.ToString();
            waveStart();
        }
        
    }
    void waveStart()
    {
        int spawnEnemy = waveLevel * 2;
        for (int i = 0; i < spawnEnemy; i++)
        {
            Spawn();
        }
    }
    void Spawn()
    {
        int spawnRand = Random.Range(0, spawnPoint.Length);

        Vector3 point = spawnPoint[spawnRand].transform.position;

        point.x += Random.Range(-15f, 15f);
        point.z += Random.Range(-15f, 15f);

        //Instantiate(testCap, point, Quaternion.identity);


        Instantiate(enemyPrefab, point,Quaternion.identity);
    }

}
