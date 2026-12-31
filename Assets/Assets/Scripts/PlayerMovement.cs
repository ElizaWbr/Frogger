using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    float breakTime;
    float cooldown;
    float speed;

    float playerScale;

    void Start()
    {
        breakTime = 0.5f;
        cooldown = 0;
        speed = 430;
        playerScale = 0.3f;
    }

    void Update()
    {
        checkMovement();
    }

    void checkMovement()
    {
        if (cooldown <= 0)
        {
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                gameObject.GetComponent<Rigidbody2D>().AddForce(Vector2.up * speed);
                cooldown = breakTime;
            }
            else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            {
                if (gameObject.transform.localScale.x > 0)
                {
                    gameObject.transform.localScale = new Vector3(-playerScale, playerScale, 0);
                }

                gameObject.GetComponent<Rigidbody2D>().AddForce(Vector2.right * speed);
                cooldown = breakTime;
            }
            else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            {
                gameObject.GetComponent<Rigidbody2D>().AddForce(Vector2.down * speed);
                cooldown = breakTime;
            }
            else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            {
                if (gameObject.transform.localScale.x < 0)
                {
                    gameObject.transform.localScale = new Vector3(playerScale, playerScale, 0);
                }
                gameObject.GetComponent<Rigidbody2D>().AddForce(Vector2.left * speed);
                cooldown = breakTime;
            }
        }
        else
        {
            cooldown -= Time.deltaTime;
        }
    }
}
