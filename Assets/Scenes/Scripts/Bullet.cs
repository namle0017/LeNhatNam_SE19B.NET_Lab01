using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 30f;

    void Start()
    {

        Destroy(gameObject, 3f);
    }

   void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime, Space.World);
    }
}