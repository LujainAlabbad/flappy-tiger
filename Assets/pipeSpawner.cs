using UnityEngine;

public class pipeSpawner : MonoBehaviour
{
    public GameObject pipe;
    public float heightOffset = 2;

    [Header("Level 1 - Easy")]
    public float easyPipeSpeed = 4f;
    public float easySpawnRate = 2.5f;
    public float easyGap = 9f;        // world units between top and bottom pipe

    [Header("Level 2 - Hard")]
    public float hardPipeSpeed = 7f;
    public float hardSpawnRate = 1.6f;
    public float hardGap = 6f;

    [Header("Coins (Phase 2)")]
    public GameObject coinPrefab;
    [Range(0f, 1f)] public float coinChance = 0.7f;   // chance a coin appears after each pipe
    [Range(0f, 1f)] public float coinHeightRange = 0.7f; // how much of the screen height coins can use

    private float pipeSpeed;
    private float spawnRate;
    private float gap;
    private float timer = 0;
    private LogicScript logic;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();

        if (GameSettings.level == 2)
        {
            pipeSpeed = hardPipeSpeed;
            spawnRate = hardSpawnRate;
            gap = hardGap;
        }
        else
        {
            pipeSpeed = easyPipeSpeed;
            spawnRate = easySpawnRate;
            gap = easyGap;
        }

        spawnPipe();
    }

    void Update()
    {
        if (logic.gameEnded) return;   // stop spawning after win/lose

        if (timer < spawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            spawnPipe();
            timer = 0;
        }
    }

    void spawnPipe()
    {
        float camHalfHeight = Camera.main.orthographicSize;
        float range = Mathf.Min(heightOffset, camHalfHeight * 0.5f); // keep the gap on screen
        float y = Random.Range(transform.position.y - range, transform.position.y + range);

        GameObject newPipe = Instantiate(pipe, new Vector3(transform.position.x, y, 0), transform.rotation);

        pipeMove mover = newPipe.GetComponent<pipeMove>();
        mover.moveSpeed = pipeSpeed;
        mover.setGap(gap);

        spawnCoin();   // PHASE 2
    }

    // PHASE 2: random coin in the open space between this pipe and the next one
    void spawnCoin()
    {
        if (coinPrefab == null || Random.value > coinChance) return;

        // The next pipe appears after spawnRate seconds, so the space between
        // two pipes is pipeSpeed * spawnRate world units wide.
        float spaceBetweenPipes = pipeSpeed * spawnRate;
        float x = transform.position.x + spaceBetweenPipes * Random.Range(0.35f, 0.65f);

        float camY = Camera.main.transform.position.y;
        float camHalfHeight = Camera.main.orthographicSize * coinHeightRange;
        float y = Random.Range(camY - camHalfHeight, camY + camHalfHeight);

        GameObject coin = Instantiate(coinPrefab, new Vector3(x, y, 0), Quaternion.identity);
        coin.GetComponent<coinScript>().moveSpeed = pipeSpeed;   // scroll with the pipes
    }
}