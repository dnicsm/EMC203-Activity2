using UnityEngine;

public class PowerUp : MonoBehaviour
{

    public GameObject powerUpPrefab;

    private Movement playerMovement;

    private BulletSpawn bulletSpawn;
    public float radius = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        bulletSpawn = FindAnyObjectByType<BulletSpawn>();
        playerMovement = FindAnyObjectByType<Movement>();
    }

    void Update()
    {
            // Debug.Log("PLAYER" + playerMovement.transform.position);
            // Debug.Log("OBJECT" +transform.position);
            

        float distance = Vector3.Distance(playerMovement.transform.position, transform.position);
        // Debug.Log(distance);
        if (distance < radius)
        {
            bulletSpawn.clone += 1;
            Debug.Log("Power Up Collected! Clone count: " + bulletSpawn.clone);
            Destroy(gameObject);
        }
    }

}
