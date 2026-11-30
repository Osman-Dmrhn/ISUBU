using System.Drawing;
using UnityEngine;

public class spawnPointTest : MonoBehaviour
{
    public GameObject enemyPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.name.Equals("Terrain"))
        {
            Debug.Log("Temiz");
            Instantiate(enemyPrefab, transform.position, Quaternion.identity);
            Destroy(this);
        }
        else
            Destroy(this);
    }

    private void OnCollisionEnter(Collision collision)
    {
        
    }
}
