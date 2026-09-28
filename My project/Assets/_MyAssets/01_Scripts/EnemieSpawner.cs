using System.Collections;
using UnityEngine;

public class EnemieSpawner : MonoBehaviour
{
    [SerializeField] GameObject[] enemies;
    [SerializeField] float interval = 1f;
    //limites 
    float limitX = 20f;
    float limitDown = 10f;
    float limitUp = 10f;
    float firstEnemyDistance;
    
    //int enemies
    [SerializeField] float distanceBetweenEnemies;
    [SerializeField] float waves;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine("SpawnEnemy");
        IntEnemies();
        
    }
    IEnumerator SpawnEnemy()
    {
        while (true)
        {

            for (int n=0; n < waves;  n++) 
            {

                Spawn(0);
            }

            yield return new WaitForSeconds(interval);

        }

    }
    void Spawn(float distanceZ = 0)
    {
        float randomX = Random.Range(-limitX, limitX);
        float randomY = Random.Range(limitDown, limitUp);
        Vector3 despl = new Vector3 (randomX, randomY, distanceZ);
        Vector3 instPost = transform.position + despl;
        int r = Random.Range(0, enemies.Length);
        Instantiate(enemies[r], instPost, Quaternion.identity);

    }
    void IntEnemies()
    {
        float firstEnemy = transform.position.z - firstEnemyDistance;
        float n = firstEnemy / distanceBetweenEnemies;
        int ciclos = Mathf.FloorToInt(n);
        
        for (int i = 0; i < ciclos; i++) 
        { 
        
         Spawn(-firstEnemy);
         firstEnemy -= distanceBetweenEnemies;
        
        
        }
        
        
        
    }
    
}
