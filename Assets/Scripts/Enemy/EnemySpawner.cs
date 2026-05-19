using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemySpawner : MonoBehaviour
{

    public enum SpawnState { SPAWNING, WAITING, COUNTING };

    [System.Serializable]
    public class Wave
    {
        public string name;
        public int minCount;
        public int maxCount;
        public float rate;
        public Transform[] enemies;
        public float dumDumChance;
    }


    public Wave[] waves;
    private int nextWave = 0;

    public Transform[] spawnPoints;

    public float timeBetweenWaves = 5f;
    private float waveCountdown;

    private float searchCountdown = 1f;

    private SpawnState state = SpawnState.COUNTING;

    //UI INFO
    public Text waveNameText;

    private void Start()
    {
        waveCountdown = timeBetweenWaves;
    }

    void Update()
    {

        if (state == SpawnState.WAITING)
        {

            if (!EnemyIsAlive())
            {
                WaveCompleted();
            }
            else
            {
                return;
            }
        }

        if (waveCountdown <= 0)
        {
            if (state != SpawnState.SPAWNING)
            {
                StartCoroutine(SpawnWave(waves[nextWave]));
            }
        }
        else
        {
            waveCountdown -= Time.deltaTime;
        }        
    }

    void WaveCompleted()
    {

        state = SpawnState.COUNTING;
        waveCountdown = timeBetweenWaves;

        if (nextWave + 1 > waves.Length - 1)
        {
            nextWave = 0;
        }
        else
        {
            nextWave++;
        }
    }

    bool EnemyIsAlive()
    {
        searchCountdown -= Time.deltaTime;
        if (searchCountdown <= 0f)
        {

            searchCountdown = 1f;
            if (GameObject.FindGameObjectWithTag("Enemy") == null)
            {                
                //enemiesLeftText.text = "Enemies left:" + waves[nextWave].count.ToString
                return false;
            }
        }
        return true;
    }

    IEnumerator SpawnWave(Wave _wave)
    {

        int count = Random.Range(_wave.minCount, _wave.maxCount);
        waveNameText.text = _wave.name;        
        FindObjectOfType<EnemyCount>().aliveEnemies = count;


        state = SpawnState.SPAWNING;

        Transform _enemy;
        for (int i = 0; i < count; i++)
        {
            float digit = Random.Range(0, 101);

            if(digit <= _wave.dumDumChance)
            {
                _enemy = _wave.enemies[0]; 
            }
            else
            {
                _enemy = _wave.enemies[1];
            }
            
            SpawnEnemy(_enemy);


            //Transform _enemy = _wave.enemies[Random.Range(0, _wave.enemies.Length)]; 
            //SpawnEnemy(_enemy);
            yield return new WaitForSeconds( 1f / _wave.rate);
        }

        state = SpawnState.WAITING;

        yield break;
    }

    void SpawnEnemy(Transform _enemy)
    {
        Transform _sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Instantiate(_enemy, _sp.position, _sp.rotation);
        Debug.Log("Spawning Enemy: " + _enemy.name);
    }

}
