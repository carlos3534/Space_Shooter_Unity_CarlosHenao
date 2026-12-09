using System.Collections;
using UnityEngine;

public class Enemigo : MonoBehaviour
{
    [SerializeField] private float enemigoVelocidad = -10f;
    [SerializeField] private float enemigoVida = 10f;

    [SerializeField] private GameObject disparoPrefab;
    [SerializeField] private GameObject SpawnPoint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, enemigoVida);

        StartCoroutine(SpawnDisparos());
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

    IEnumerator SpawnDisparos()
    {
        for (int i = 0; i < 5; i++)
        {
            Instantiate(disparoPrefab, SpawnPoint.transform.position, Quaternion.identity);
            yield return new WaitForSeconds(1f);
        }
    }
}
