using Unity.VisualScripting;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{

    public GameObject pipe;
    public float spawnRate = 2.5f;
    private float timer = 0;
    public float heightOffset = 10;
    public float gapSize = 3f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            SpawnPipe();
            timer = 0;  
        }
            
    }
    void SpawnPipe()
    {
        float y = Random.Range(-heightOffset, heightOffset);

        GameObject topPipe = Instantiate(pipe, new Vector3(transform.position.x, y + gapSize, 0), Quaternion.identity);
        GameObject bottomPipe = Instantiate(pipe, new Vector3(transform.position.x, y - gapSize, 0), Quaternion.identity);

        // flip the top pipe if needed
        topPipe.transform.localScale = new Vector3(1, -1, 1);
    }
    

}
