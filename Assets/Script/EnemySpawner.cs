using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    public static MonsterSpawner Instance;

    public GameObject[] monsters;
    public Transform[] spawnPoints;
    
    [Header("Difficulty Settings")]
    public float initialSpawnRate = 3.0f;
    public float minimumSpawnRate = 0.5f;
    public float difficultyIncreaseRate = 0.05f;

    [Header("Vampire Swarm Settings")]
    [Tooltip("How much faster enemies spawn during Vampire Mode (0.2 = Very fast!)")]
    public float swarmMultiplier = 0.25f; 
    private bool isVampireSwarm = false;

    private float currentSpawnRate;
    private float timer = 0f;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        currentSpawnRate = initialSpawnRate;
    }

    void Update()
    {
        timer += Time.deltaTime;

        float effectiveRate = isVampireSwarm ? (currentSpawnRate * swarmMultiplier) : currentSpawnRate;

        if (timer >= effectiveRate)
        {
            SpawnMonster();
            timer = 0;

            currentSpawnRate = Mathf.Max(minimumSpawnRate, currentSpawnRate - difficultyIncreaseRate);
        }
    }

    public void SetSwarmMode(bool active)
    {
        isVampireSwarm = active;
    }

    void SpawnMonster()
    {
        if (monsters.Length == 0 || spawnPoints.Length == 0) return;

        int mIndex = Random.Range(0, monsters.Length);
        int sIndex = Random.Range(0, spawnPoints.Length);
        
        GameObject monster = Instantiate(monsters[mIndex], spawnPoints[sIndex].position, Quaternion.identity);
        
        MonsterAI ai = monster.GetComponent<MonsterAI>();
        if (ai != null) {
            float extraSpeed = (initialSpawnRate - currentSpawnRate) * 0.5f;
            ai.speed += extraSpeed;
        }
    }
}