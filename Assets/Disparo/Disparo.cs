using UnityEngine;

public class Disparo : MonoBehaviour
{
    [SerializeField] private float speed =  5f;
    [SerializeField] private float disparoVida = 5f;
    [SerializeField] private float ratioDisparoE;

    private float temporizadorE = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, disparoVida);
    }

    // Update is called once per frame
    void Update()
    {

            transform.position += Vector3.up * Time.deltaTime * speed;
        
    }
}
