using UnityEngine;

public class EnemigoHunter : MonoBehaviour
{
    [SerializeField] private float velocidad = 6f;
    [SerializeField] private float vida = 20f;
    [SerializeField] private float tiempoDeVida = 10f;

    private Transform objetivo;

    void Start()
    {
        GameObject jugador = GameObject.FindGameObjectWithTag("Jugador");
        if (jugador != null) objetivo = jugador.transform;

        Destroy(gameObject, tiempoDeVida);
    }

    void Update()
    {
        Vector3 direccion = (objetivo != null)
            ? (objetivo.position - transform.position).normalized
            : Vector3.down;

        transform.position += direccion * velocidad * Time.deltaTime;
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
}

