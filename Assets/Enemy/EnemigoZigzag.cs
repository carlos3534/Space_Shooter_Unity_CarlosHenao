using UnityEngine;
using System.Collections;


public class EnemigoZigzag : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidadBajada = 3f;
    [SerializeField] private float amplitud = 3f;     
    [SerializeField] private float frecuencia = 2f;   

    [Header("Estadísticas")]
    [SerializeField] private float vida = 20f;
    [SerializeField] private float tiempoDeVida = 12f;

    [Header("Disparo")]
    [SerializeField] private GameObject disparoPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float intervaloDisparo = 1.5f;

    private float xInicial;
    private float tiempoVivo;

    void Start()
    {
        xInicial = transform.position.x;
        Destroy(gameObject, tiempoDeVida);
        StartCoroutine(Disparar());
    }

    void Update()
    {
        tiempoVivo += Time.deltaTime;

        float x = xInicial + Mathf.Sin(tiempoVivo * frecuencia) * amplitud;
        float y = transform.position.y - velocidadBajada * Time.deltaTime;
        transform.position = new Vector3(x, y, 0f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("DisparoPlayer"))
        {
            vida -= 10;
            Destroy(collision.gameObject);

            if (vida <= 0)
            {
                GetComponent<AsignadorDePuntos>()?.contadorPuntuacion();
                Destroy(gameObject);
            }
        }
    }

    IEnumerator Disparar()
    {
        while (true)
        {
            Instantiate(disparoPrefab, spawnPoint.position, Quaternion.identity);
            yield return new WaitForSeconds(intervaloDisparo);
        }
    }
}

