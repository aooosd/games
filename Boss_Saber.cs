using UnityEngine;

public class Boss_Saber : MonoBehaviour
{
    public GameObject saberPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            Instantiate(saberPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }

    private void Dash()
    {

    }
}
