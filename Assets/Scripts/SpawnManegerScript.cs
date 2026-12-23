using UnityEngine;

public class SpawnManegerScript : MonoBehaviour
{
    public GameObject obsticalPrefab;
    private Vector3 spawnPosition = new Vector3(25 , 0 , 0) ;
    private float startDelay = 2f;
    private float repeateRate;
    public PlayerController playerControllerScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        repeateRate = Random.Range(2f , 3f);
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();    
        InvokeRepeating("spawnObsticals", startDelay, repeateRate);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void spawnObsticals()
    {
        if (playerControllerScript.gameOver == false)
        {
            Instantiate(obsticalPrefab, spawnPosition, obsticalPrefab.transform.rotation);
        }
    }
}
