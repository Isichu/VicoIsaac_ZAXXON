using System.Collections;
using UnityEngine;

public class EnemieSpawner : MonoBehaviour
{
    [SerializeField] GameObject enemy;
    [SerializeField] float interval = 1f;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine ("SpawnEnemy");
    }
        IEnumerator SpawnEnemy()
        {
            while (true)
            {
                Vector3 despl = new Vector3 (Random.Range(0,15),Random.Range (0,10), Random.Range(0,20));
                Vector3 instPost = transform.position + despl;
                Instantiate(enemy,instPost ,Quaternion.identity);
            
                yield return new WaitForSeconds(interval);

            }
        
        }
    

    
}
