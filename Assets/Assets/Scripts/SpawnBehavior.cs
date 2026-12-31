using UnityEngine;

public class SpawnBehavior : MonoBehaviour
{
    public GameObject presetPlayer;

    GameObject currentPlayer;
    void Start()
    {
        currentPlayer = Instantiate(presetPlayer, new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -1), Quaternion.identity);
    }

    public void restartPlayerPosition()
    {
        Destroy(currentPlayer);
        currentPlayer = Instantiate(presetPlayer, new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -1), Quaternion.identity);
    }
}
