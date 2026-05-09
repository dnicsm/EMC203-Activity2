using UnityEngine;

public class BulletMovement : MonoBehaviour
{
    public Vector3 direction = Vector3.zero;
    public float speed = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (direction == Vector3.zero)
        {
            return;
        }
        else
        {
            transform.position += direction * speed * Time.deltaTime;
        }
    }
}
