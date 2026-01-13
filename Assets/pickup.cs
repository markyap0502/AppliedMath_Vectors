using UnityEngine;

public class pickup : MonoBehaviour
{
    [SerializeField]
    public GameObject player;
    public int max;
    public 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector2.Distance(player.transform.position, this.transform.position);

        if (distance <= 0.5)
        {
            max += 1;
            Destroy(this.gameObject);
        }
    }
}
