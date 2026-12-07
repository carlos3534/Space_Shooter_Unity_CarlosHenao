using System.Collections;
using UnityEngine;

public class Instanciador : MonoBehaviour
{

    [SerializeField] GameObject enemyPrefab;

    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(InstantiateCoroutine());
    }

    IEnumerator InstantiateCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(3f);
            float randX = Random.Range(topLeft.position.x, bottomRight.position.x);
            float randY = Random.Range(topLeft.position.y, bottomRight.position.y);

            Vector3 instantiationPosition = new Vector3(randX, randY, 0f);

            Instantiate(enemyPrefab, instantiationPosition, Quaternion.identity);
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
