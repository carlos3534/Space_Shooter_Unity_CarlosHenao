using UnityEngine;

public class EnemigoTanque : MonoBehaviour
{
    [SerializeField] private float enemigoVelocidad = -10f;
    [SerializeField] private float enemigoVida = 10f;


    public EnemySoundController enemySoundController;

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
        if (collision.gameObject.CompareTag("DisparoPlayer"))
        {
            enemigoVida -= 10;
            Destroy(collision.gameObject);

            if (enemigoVida <= 0)
            {
                GetComponent<AsignadorDePuntos>().contadorPuntuacion();
                Destroy(this.gameObject);
            }
        }

        if (collision.gameObject.CompareTag("Jugador"))
        {
            enemigoVida -= 10;

            if (enemigoVida <= 0)
            {
                Destroy(this.gameObject);
            }
        }
    }
}
