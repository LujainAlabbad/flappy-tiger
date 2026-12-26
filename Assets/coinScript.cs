using UnityEngine;

// PHASE 2: put this on the Coin prefab (with a CircleCollider2D set to Is Trigger)
public class coinScript : MonoBehaviour
{
    public float moveSpeed = 4f;     // set by pipeSpawner so coins scroll with the pipes
    public float deadZone = -45f;    // use the same value as in pipeMove
    public float magnetSpeed = 12f;  // how fast the magnet pulls the coin
    public int value = 1;

    private LogicScript logic;
    private Transform tiger;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
        tigerScript t = FindFirstObjectByType<tigerScript>();
        if (t != null) tiger = t.transform;
    }

    void Update()
    {
        if (logic.gameEnded) return;

        // Scroll left like the pipes
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        // Magnet power-up: pull nearby coins to the tiger
        if (logic.magnetActive && tiger != null &&
            Vector2.Distance(transform.position, tiger.position) < logic.magnetRadius)
        {
            transform.position = Vector2.MoveTowards(transform.position, tiger.position,
                                                     magnetSpeed * Time.deltaTime);
        }

        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<tigerScript>() != null)
        {
            logic.addCoin(value);
            Destroy(gameObject);
        }
    }
}