using UnityEngine;

public class StepsBehavior : MonoBehaviour
{
    public bool resetScore;
    public bool avoidMovement;

    ScoreManager scoreManager;
    SpawnBehavior spawnBehavior;

    public bool goLeft;

    void Start()
    {
        scoreManager = GameObject.FindGameObjectWithTag("Score").GetComponent<ScoreManager>();
        spawnBehavior = GameObject.FindGameObjectWithTag("Spawn").GetComponent<SpawnBehavior>();
    }

    private void Update()
    {
        if (avoidMovement == false)
        {
            MoveSide();
        }
    }

    void MoveSide()
    {
        if (goLeft)
        {
            transform.position += new Vector3(-1 * Time.deltaTime, 0, 0);
        }
        else
        {
            transform.position += new Vector3(1 * Time.deltaTime, 0, 0);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (resetScore)
            {
                scoreManager.resetScore();
            }
            else
            {
                scoreManager.updateScore();
            }

            spawnBehavior.restartPlayerPosition();
        }
    }
}
