using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class HumanController : MonoBehaviour
{
    [Header("Vampire Effects")]
    public GameObject batSwarmPrefab; 
    public float flashIntensity = 1.0f;

    [Header("Models")]
    public GameObject humanMesh;
    public GameObject vampireMesh;

    [Header("Movement Speeds")]
    public float keyboardSpeed = 20f;
    public float touchSensitivity = 0.01f;

    [Header("Boundaries")]
    public float minX = -10f;
    public float maxX = 10f;

    [Header("Auto-Attack")]
    public GameObject pumpkinPrefab;
    public Transform firePoint;
    public float throwForce = 15f;
    public float attackRate = 0.8f;
    
    private float currentAttackRate;
    private float currentThrowForce;

    private float nextAttackTime = 0f;
    private Vector2 lastTouchPosition;
    private bool isTouching = false;
    private bool isVampire = false;

    void Start()
    {
        currentAttackRate = attackRate;
        currentThrowForce = throwForce;

        if(humanMesh) humanMesh.SetActive(true);
        if(vampireMesh) vampireMesh.SetActive(false);
    }

    void Update()
    {
        HandleAutoAttack();
    }

    void FixedUpdate()
    {
        HandleMovement();
    }

    public void TransformToVampire(float duration)
    {
        if (isVampire) return; 
        StartCoroutine(VampireModeRoutine(duration));
    }

    IEnumerator VampireModeRoutine(float duration)
    {
        ScreenFlash.Instance.TriggerFlash(Color.red);
        isVampire = true;

        if (batSwarmPrefab != null)
            Instantiate(batSwarmPrefab, transform.position + Vector3.up, Quaternion.identity);

        humanMesh.SetActive(false);
        vampireMesh.SetActive(true);

        if (EnvironmentManager.Instance != null)
            EnvironmentManager.Instance.SetNight(true);

        currentAttackRate = attackRate / 2f; 
        currentThrowForce = throwForce * 2f;

        yield return new WaitForSeconds(1.5f); 

        if (MonsterSpawner.Instance != null) MonsterSpawner.Instance.SetSwarmMode(true);

        yield return new WaitForSeconds(duration - 2.5f); 

        if (MonsterSpawner.Instance != null) MonsterSpawner.Instance.SetSwarmMode(false);

        yield return new WaitForSeconds(1f);

        if (batSwarmPrefab != null)
            Instantiate(batSwarmPrefab, transform.position + Vector3.up, Quaternion.identity);

        humanMesh.SetActive(true);
        vampireMesh.SetActive(false);

        currentAttackRate = attackRate;
        currentThrowForce = throwForce;

        if (EnvironmentManager.Instance != null)
            EnvironmentManager.Instance.SetNight(false);

        isVampire = false;

        if (GameManager.Instance != null)
            GameManager.Instance.EndVampireMode();
    }

    void HandleMovement()
    {
        float moveDelta = 0f;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
                moveDelta += keyboardSpeed * Time.fixedDeltaTime;
            if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
                moveDelta -= keyboardSpeed * Time.fixedDeltaTime;
        }
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            Vector2 currentTouchPos = Touchscreen.current.primaryTouch.position.ReadValue();
            if (isTouching)
            {
                Vector2 delta = currentTouchPos - lastTouchPosition;
                moveDelta -= delta.x * touchSensitivity;
            }
            lastTouchPosition = currentTouchPos;
            isTouching = true;
        }
        else { isTouching = false; }
        Vector3 currentPos = transform.position;
        float newX = Mathf.Clamp(currentPos.x + moveDelta, minX, maxX);
        transform.position = new Vector3(newX, currentPos.y, currentPos.z);
    }

    void HandleAutoAttack()
    {
        if (Time.time >= nextAttackTime)
        {
            if (pumpkinPrefab != null && firePoint != null)
            {
                GameObject pumpkin = Instantiate(pumpkinPrefab, firePoint.position, firePoint.rotation);
                Rigidbody rb = pumpkin.GetComponent<Rigidbody>();
                if (rb != null) rb.AddForce(firePoint.forward * currentThrowForce, ForceMode.Impulse);
            }
            nextAttackTime = Time.time + currentAttackRate;
        }
    }
}