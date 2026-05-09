using UnityEngine;

public class BulletSpawn : MonoBehaviour
{

    public BulletMovement bulletPrefab;
    public float angle = 45f;
    private Vector3 target;

    public float speed = 10f;

    public int clone = 4;

    public PowerUp powerUpPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    { 
            InvokeRepeating("BulletSpawnFunction", 0f, 2f);
            InvokeRepeating("SpawnPowerUp", 0f, 5f);
    }

    void BulletSpawnFunction()
    {
        if (clone == 8)
        {
        CancelInvoke("SpawnPowerUp");
        }

        for (int i = 0; i < clone; i++)
        {
            Debug.Log("Clone count: " + clone);
            
            angle = i * (360f / clone);
            Vector3 aim = new Vector3
            (Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad), 0) * Time.deltaTime * speed;


            target = aim - transform.position;

            BulletMovement bullet = Instantiate(bulletPrefab, this.transform.position, transform.rotation);
            bullet.direction = aim.normalized;
        }
    }

    void SpawnPowerUp()
    {
        Vector3 spawnPos = new Vector3(
         Random.Range(-5f, 5f),
         Random.Range(-5f, 5f),
         0f
        );
        Instantiate(powerUpPrefab, spawnPos, Quaternion.identity);
    }

}
