using UnityEngine;
using UnityEngine.SceneManagement;

public class Asteroid : MonoBehaviour
{
    public float fallSpeed = 3f;
    public float rotateSpeed = 50f;

    public AudioClip crashSound;

    private void TriggerCameraShake()
    {
        if (Camera.main == null) return;

        CameraShake cameraShake = Camera.main.GetComponent<CameraShake>();
        if (cameraShake != null)
        {
            cameraShake.Shake(0.2f, 0.5f);
        }
    }

    void Start()
    {
        Destroy(gameObject, 10f);
    }

    void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);
        transform.Rotate(0, 0, rotateSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            
            // Nếu có khiên thì không trừ điểm, chỉ hủy thiên thạch
            if (player != null && player.hasShield)
            {
                Destroy(gameObject);
                return;
            }
            
            if (crashSound != null)
            {
                AudioSource.PlayClipAtPoint(crashSound, Camera.main.transform.position);
            }

            TriggerCameraShake();

            GameManager gameManager = GameObject.FindFirstObjectByType<GameManager>();
            if (gameManager != null)
            {
                gameManager.DeductScore(50);
            }

            Destroy(gameObject);
        }
   
        if (other.CompareTag("Laser"))
        {
            if (crashSound != null)
            {
                AudioSource.PlayClipAtPoint(crashSound, Camera.main.transform.position);
            }

            TriggerCameraShake();
        
            Destroy(other.gameObject);
            Destroy(gameObject);
        }      
    }
}