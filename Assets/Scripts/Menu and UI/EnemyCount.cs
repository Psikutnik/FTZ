using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyCount : MonoBehaviour
{

    public Text enemiesLeftText;
    public float aliveEnemies;
    void Update()
    {
        enemiesLeftText.text = "Enemies left:" + aliveEnemies;
    }

    public void Decrese()
    {
        aliveEnemies -= 1;
    }
}
