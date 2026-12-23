using UnityEngine;

public class RepeatingBG : MonoBehaviour
{
    public Vector3 startPosition;
    public float repeatWidth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = transform.position;

        repeatWidth = GetComponent<BoxCollider>().size.x / 2;
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x < startPosition.x - repeatWidth)  
        {
            transform.position = startPosition;
        }
    }
}
