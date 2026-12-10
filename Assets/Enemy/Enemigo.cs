using System.Collections;
using UnityEngine;
using UnityEngine.Video;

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
        if (collision.gameObject.CompareTag("DisparoPlayer") )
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

    IEnumerator SpawnDisparos()
    {
        /**for (int i = 0; i < 5; i++)
        {

        }**/

        while (true)
        {
            Instantiate(disparoPrefab, SpawnPoint.transform.position, Quaternion.identity);
            yield return new WaitForSeconds(2f);
        }
    }
}
