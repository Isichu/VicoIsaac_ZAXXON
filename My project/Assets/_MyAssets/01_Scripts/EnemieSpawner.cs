using System.Collections;
using UnityEngine;

public class EnemieSpawner : MonoBehaviour
{
    [SerializeField] GameObject enemy;
    [SerializeField] float interval = 1f;
    //limites 
    float limitX = 20f;
    float limitDown = -10f;
    float limitUp = 10f;
    float firstEnemyDistance;

    //int enemies
    [SerializeField] float distanceBetweenEnemies;
    [SerializeField] int waves= 7;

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

                Spawn();
            }

            yield return new WaitForSeconds(interval);

        }

    }
    void Spawn(float distanceZ = 0)
    {
        float randomX = Random.Range(-limitX, limitX);
        float randomY = Random.Range(limitDown, limitUp);
        Vector3 despl = new Vector3(Random.Range(0, 15), Random.Range(0, 10), Random.Range(0, 20));
        Vector3 instPost = transform.position + despl;
        Instantiate(enemy, instPost, Quaternion.identity);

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
