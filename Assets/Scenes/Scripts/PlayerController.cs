using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;


    public GameObject bulletPrefab;
    public float fireRate = 0.2f;
    private float nextFireTime = 0f;
    
    public GameObject shieldObject; // Tham chiếu đến object khiên (Sprite)
    public bool hasShield = false; // Biến kiểm tra có khiên hay không


    public float minX = -8f;
    public float maxX = 8f;
    public float minY = -4f;
    public float maxY = 4f;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (shieldObject != null)
        {
            shieldObject.SetActive(false);
        }
        ActivateShield(3f);
    }
    
    public void ActivateShield(float duration)
    {
        hasShield = true;
        if (shieldObject != null)
        {
            shieldObject.SetActive(true);
        }
        Invoke("DeactivateShield", duration);
    }
    
    private void DeactivateShield()
    {
        hasShield = false;
        if (shieldObject != null)
        {
            shieldObject.SetActive(false);
        }
    }

    void Update()
    {

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        rb.linearVelocity = new Vector2(moveX, moveY).normalized * moveSpeed;


        Vector3 currentPos = transform.position;

        currentPos.x = Mathf.Clamp(currentPos.x, minX, maxX);

        currentPos.y = Mathf.Clamp(currentPos.y, minY, maxY);

        transform.position = currentPos;


        if (Input.GetKey(KeyCode.Space) && Time.time > nextFireTime)
        {
            Shoot();

            nextFireTime = Time.time + fireRate; 
        }
    }

    void Shoot()
    {
        Vector3 spawnPosition = transform.position + new Vector3(0f, 0.8f, 0f); 
        

        Instantiate(bulletPrefab, spawnPosition, Quaternion.Euler(0, 0, 90));
    }
}