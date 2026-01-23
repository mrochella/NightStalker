using UnityEngine;
using UnityEngine.SceneManagement;

public class MonsterAI : MonoBehaviour
{
    public enum MonsterType { Zombie, Skeleton, Ghost }
    
    [Header("Monster Settings")]
    public MonsterType type;
    public float speed = 2.5f;
    public int health = 1; 
    public GameObject deathEffect;

    [Header("Skeleton Movement")]
    public float zigZagFrequency = 5f;
    public float zigZagWidth = 1.5f;

    private Transform targetDoor;
    private float spawnTime;

    void Start()
    {
        spawnTime = Time.time;
        FindNearestDoor();

        if (type == MonsterType.Zombie) health = 3;
        if (type == MonsterType.Skeleton) speed = 4f;
        if (type == MonsterType.Ghost) speed = 2f;
    }

    void Update()
    {
        if (targetDoor != null)
        {
            Vector3 targetPos = new Vector3(targetDoor.position.x, transform.position.y, targetDoor.position.z);
            Vector3 direction = (targetPos - transform.position).normalized;

            Vector3 movement = direction * speed * Time.deltaTime;

            if (type == MonsterType.Skeleton)
            {
                float horizontalOffset = Mathf.Sin((Time.time - spawnTime) * zigZagFrequency) * zigZagWidth;
                movement += transform.right * horizontalOffset * Time.deltaTime;
            }

            if (type == MonsterType.Ghost)
            {
                float alpha = 0.3f + Mathf.PingPong(Time.time, 0.6f);
                SetAlpha(alpha);
            }

            transform.position += movement;
            transform.LookAt(targetPos);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Pumpkin"))
        {
            TakeDamage(1);
            Destroy(other.gameObject);
        }

        if (other.CompareTag("House"))
        {
            GameManager.Instance.TriggerGameOver();
        }
    }

    void TakeDamage(int damage)
    {
        health -= damage;
        
        if (health > 0) StartCoroutine(FlashRed()); 

        if (health <= 0)
        {
            if (deathEffect != null) Instantiate(deathEffect, transform.position, Quaternion.identity);
            
            int points = (type == MonsterType.Zombie) ? 5 : 1;
            GameManager.Instance.AddScore(points);
            
            Destroy(gameObject);
        }
    }

    void SetAlpha(float alpha)
    {
        Renderer r = GetComponentInChildren<Renderer>();
        if (r != null)
        {
            Color c = r.material.color;
            c.a = alpha;
            r.material.color = c;
        }
    }

    System.Collections.IEnumerator FlashRed()
    {
        Renderer r = GetComponentInChildren<Renderer>();
        Color original = r.material.color;
        r.material.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        r.material.color = original;
    }

    void FindNearestDoor()
    {
        GameObject[] doors = GameObject.FindGameObjectsWithTag("House");
        float closestDistance = Mathf.Infinity;
        foreach (GameObject door in doors)
        {
            float dist = Vector3.Distance(transform.position, door.transform.position);
            if (dist < closestDistance) { closestDistance = dist; targetDoor = door.transform; }
        }
    }
}