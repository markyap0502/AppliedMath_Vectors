using UnityEngine;

public class Finish : MonoBehaviour
{
    [SerializeField]
    public Transform  thisWall, playerPos;
    public GameObject winPanel;

    public float distance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        thisWall = gameObject.transform;
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector2.Distance(playerPos.position, thisWall.position);

        if (distance <= 0.5)
        {
            winPanel.SetActive(true);
            Time.timeScale = 0;
        }
    }
}
