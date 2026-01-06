using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    public GameObject playerObject;
    public Transform playerTransform;

    [SerializeField]
    public float moveSpeed;

    void Start()
    {
        playerObject = gameObject;
        playerTransform = gameObject.transform;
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
}
