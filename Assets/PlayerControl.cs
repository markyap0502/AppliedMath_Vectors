using UnityEngine;
using System.Collections;

public class PlayerControl : MonoBehaviour
{
    public Transform playerTransform;
    public Rocket proj;

    public GameObject rocket;
    public float moveSpeed;
    public int maxRockets;
    public float spawnRadius;

    void Start()
    {
        playerTransform = this.transform;
        StartCoroutine(LaunchInterval());
    }

    void Update()
    {
        //basic player movement (restricted to one cardinal direction at a time
        if (Input.GetKey(KeyCode.W))
        {
            playerTransform.Translate(Vector2.up * moveSpeed * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.S))
        {
            playerTransform.Translate(Vector2.down * moveSpeed * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            playerTransform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.A))
        {
            playerTransform.Translate(Vector2.left * moveSpeed * Time.deltaTime);
        }
    }

    void LaunchRockets()
    {
        for (int i = 0; i < maxRockets; i++)
        {
            float angle = i * Mathf.PI * 2f / maxRockets;
            float xPos = Mathf.Cos(angle) * spawnRadius;
            float yPos = Mathf.Sin(angle) * spawnRadius;

            Vector3 spawnPosition = this.transform.position + new Vector3(xPos, yPos, 0);

            Instantiate(rocket, spawnPosition, Quaternion.identity);
            rocket.GetComponent<Rocket>().SetDirection(spawnPosition - this.transform.position);
        }
    }

    //launches rockets every 3 seconds via recursion
    IEnumerator LaunchInterval()
    {
        yield return new WaitForSeconds(3f);
        LaunchRockets();
        StartCoroutine(LaunchInterval());
    }
}
