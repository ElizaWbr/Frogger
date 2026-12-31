using UnityEngine;

public class ObstaclesMovement : MonoBehaviour
{
    public GameObject presetWood;

    public float frequency;
    public int quantity_before_break;
    public float break_time;

    float cooldown;
    int quantity;

    public bool goLeft;

    void Start()
    {
        cooldown = 0;
        quantity = 0;
    }

    void FixedUpdate()
    {
        checkSpawnWood();
    }

    void checkSpawnWood()
    {
        if (quantity_before_break > quantity)
        {
            spawnWood();
        }
        else
        {
            cooldown = break_time;
            quantity = 0;
        }
    }

    void spawnWood()
    {
        if (cooldown <= 0)
        {
            float startPosition = goLeft ? 11 : -11;
            presetWood.gameObject.GetComponent<StepsBehavior>().goLeft = goLeft;
            GameObject currentWood = Instantiate(presetWood, new Vector3(startPosition, gameObject.transform.position.y, -1), Quaternion.identity);
            cooldown = frequency;
            quantity++;
            Destroy(currentWood, 30);
        }
        else
        {
            cooldown -= Time.deltaTime;
        }
    }
}
