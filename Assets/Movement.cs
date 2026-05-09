using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Movement : MonoBehaviour
{
    public float speed = 5f; 
    private BulletSpawn bulletSpawn;

    public Text max;


    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bulletSpawn = FindAnyObjectByType<BulletSpawn>();
    }

    // Update is called once per frame
    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(horizontalInput, verticalInput, 0);
        
        transform.position += movement * Time.deltaTime * speed; 

        max.text = "Bullets: " + bulletSpawn.clone.ToString();
        if (bulletSpawn.clone == 8)
        {
            max.text = "Bullets: MAX";
        }

    }

}
