using UnityEngine;

public class Enemigo : MonoBehaviour
{
    [SerializeField] private float enemigoVelocidad = -10f;
    [SerializeField] private float enemigoVida = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, enemigoVida);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * enemigoVelocidad;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        Destroy(gameObject);
    }
}
