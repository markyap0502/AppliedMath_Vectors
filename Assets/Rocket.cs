using UnityEngine;

public class Rocket : MonoBehaviour
{
    public float moveSpeed;
    public Vector3 direction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void SetDirection(Vector3 origin)
    {
        direction = origin.normalized;
    }

    void Start()
    {
        Destroy(this.gameObject, 5f);
    }

    // Update is called once per frame
    void Update()
    {
        this.gameObject.transform.position += direction * moveSpeed * Time.deltaTime;
    }
}
