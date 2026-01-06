using UnityEngine;
using UnityEngine.UIElements;

public class NoGo : MonoBehaviour
{
    [SerializeField]
    public Transform thisWall, playerPos, resetPos;
    public Vector3 startPos;

    public float distance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        thisWall = gameObject.transform;
        startPos = thisWall.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector2.Distance(playerPos.position, thisWall.position);

        if (distance <= 3)
        {
            if (distance <= 0.5)
            {
                playerPos.position = resetPos.position;
            }
        } 
    }
}
