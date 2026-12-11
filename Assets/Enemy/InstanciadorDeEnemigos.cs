using System.Collections;
using TMPro;
using UnityEngine;

public class Instanciador : MonoBehaviour
{

    [SerializeField] GameObject[] enemyPrefab;

    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;

    [SerializeField] private TextMeshProUGUI textoNiveles;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(InstantiateCoroutine());
    }

    IEnumerator InstantiateCoroutine()
    {
        for (int niveles = 0; niveles < 7; niveles++)
        {
            for (int oleadas = 0; oleadas < 1; oleadas++)
            {
                textoNiveles.text = "Nivel " + (niveles + 1) + "-" + "Oleada " + (oleadas + 1);
                yield return new WaitForSeconds(3f);
                textoNiveles.text = "";

                for (int enemigos = 0; enemigos < 20; enemigos++)
                {

                    yield return new WaitForSeconds(0.5f);
                    float randX = Random.Range(topLeft.position.x, bottomRight.position.x);
                    float randY = Random.Range(topLeft.position.y, bottomRight.position.y);

                    Vector3 instantiationPosition = new Vector3(randX, randY, 0f);

                    int maxIndice = Mathf.Min(niveles + 1, enemyPrefab.Length);
                    GameObject prefabElegido = enemyPrefab[Random.Range(0, maxIndice)];

                    Instantiate(prefabElegido, instantiationPosition, Quaternion.identity);

                }
                yield return new WaitForSeconds(6f);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
