using UnityEngine;

public class pipeMove : MonoBehaviour
{
    public float moveSpeed = 5f;     // set by pipeSpawner
    public float deadZone = -45f;    // destroy the pipe once it's this far left

    [Header("Drag the top and bottom tower children here")]
    public Transform topPipe;
    public Transform bottomPipe;

    private LogicScript logic;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    void Update()
    {
        if (logic != null && logic.gameEnded) return;

        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
    }

    // Called by pipeSpawner: opens a gap of 'gap' world units in the middle
    public void setGap(float gap)
    {
        if (topPipe != null) placePipe(topPipe, gap / 2f, true);
        if (bottomPipe != null) placePipe(bottomPipe, gap / 2f, false);
    }

    void placePipe(Transform p, float halfGap, bool isTop)
    {
        SpriteRenderer sr = p.GetComponentInChildren<SpriteRenderer>();
        float halfHeight = (sr != null) ? sr.bounds.extents.y : 0f;
        float centreOffset = (sr != null) ? sr.bounds.center.y - p.position.y : 0f;

        float targetCentreY = isTop
            ? transform.position.y + halfGap + halfHeight
            : transform.position.y - halfGap - halfHeight;

        p.position = new Vector3(p.position.x, targetCentreY - centreOffset, p.position.z);
    }
}