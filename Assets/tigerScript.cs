using System.Collections;
using UnityEngine;

public class tigerScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrength;
    public LogicScript logic;
    public bool tigerIsAlive = true;

    [Header("Level 2 (Hard)")]
    // How much faster the tiger falls and flaps on Hard. 1 = same as Easy.
    public float hardSpeedMultiplier = 1.5f;

    [Header("Phase 2 - Hits")]
    public float invulnerableTime = 1f;      // stops one crash from counting many times
    public SpriteRenderer spriteRenderer;
    private float invulnerableTimer = 0f;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();

        if (GameSettings.level == 2)
        {
            // Stronger gravity + stronger flap = the tiger moves faster,
            // but the jump height stays the same so it's still controllable.
            myRigidbody.gravityScale = myRigidbody.gravityScale * hardSpeedMultiplier;
            flapStrength = flapStrength * Mathf.Sqrt(hardSpeedMultiplier);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && tigerIsAlive && !logic.gameEnded)
        {
            myRigidbody.linearVelocity = Vector2.up * flapStrength;
        }

        if (invulnerableTimer > 0) invulnerableTimer -= Time.deltaTime;

        // PHASE 2: leaving the screen is no longer instant death.
        // Bottom edge = a hit + bounce back up. Top edge = just blocked.
        if (!tigerIsAlive || logic.gameEnded) return;

        float camY = Camera.main.transform.position.y;
        float limit = Camera.main.orthographicSize;
        Vector3 pos = transform.position;

        if (pos.y < camY - limit)
        {
            transform.position = new Vector3(pos.x, camY - limit, pos.z);
            myRigidbody.linearVelocity = Vector2.up * flapStrength;
            hit();
        }
        else if (pos.y > camY + limit)
        {
            transform.position = new Vector3(pos.x, camY + limit, pos.z);
            myRigidbody.linearVelocity = Vector2.zero;
        }
    }

    // PHASE 2: towers are now triggers, so crashing costs power instead of killing
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Pipe"))
        {
            hit();
        }
    }

    // Any solid collider left in the scene (e.g. a ground object) also counts as a hit
    private void OnCollisionEnter2D(Collision2D collision)
    {
        myRigidbody.linearVelocity = Vector2.up * flapStrength;   // bounce off
        hit();
    }

    void hit()
    {
        if (!tigerIsAlive || invulnerableTimer > 0) return;

        if (logic.takeHit())
        {
            invulnerableTimer = invulnerableTime;
            StartCoroutine(Blink());
        }

        if (logic.gameEnded)
        {
            tigerIsAlive = false;   // power reached 0
        }
    }

    IEnumerator Blink()
    {
        for (int i = 0; i < 5; i++)
        {
            spriteRenderer.enabled = false;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.enabled = true;
            yield return new WaitForSeconds(0.1f);
        }
        spriteRenderer.enabled = true;
    }
}