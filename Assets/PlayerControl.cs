using UnityEngine;
using System.Collections;

public class PlayerControl : MonoBehaviour
{
    public Transform playerTransform;


    public GameObject rocket;
    public float moveSpeed;
    public int maxRockets;

    void Start()
    {
        playerTransform = this.transform;
        StartCoroutine(LaunchInterval());
    }

    void Update()
    {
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
            Instantiate(rocket, this.transform.position, Quaternion.identity);
        }
    }

    IEnumerator LaunchInterval()
    {
        yield return new WaitForSeconds(3f);
        LaunchRockets();
        StartCoroutine(LaunchInterval());
    }
}
