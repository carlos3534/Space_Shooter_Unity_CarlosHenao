using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TwinBee : MonoBehaviour
{
    [Header("Disparos")]
    [SerializeField] GameObject disparoPrefab;
    [SerializeField] Transform posicionDisparo;
    [SerializeField] private float ratioDisparo;
    private float temporizador = 0.5f;

    [Header("InputActions")]
    [SerializeField] InputActionReference Move;
    [SerializeField] InputActionReference Shoot;
    [SerializeField] InputActionReference Bomb;

    public float vidaPlayer = 100;

    [SerializeField] private TextMeshProUGUI porcentajeVida;

    public PlayerSoundController playerSoundController;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        
    }

    private void OnEnable()
    {
        Move.action.Enable();
        Shoot.action.Enable();
        Bomb.action.Enable();

        Move.action.started += OnMove;
        Move.action.performed += OnMove;
        Move.action.canceled += OnMove;

        Shoot.action.started += OnShoot;

    }


    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //transform.position += (Vector3)(rawMovement * 10f) * Time.deltaTime;
        temporizador += 1 * Time.deltaTime;


        if (mustShoot && temporizador > ratioDisparo)
        {
            mustShoot = false;
            playerSoundController.playDisparo();
            Instantiate(disparoPrefab, posicionDisparo.position, Quaternion.identity);
            temporizador = 0;
        }

        float xClamped = Mathf.Clamp(transform.position.x, -8.5f, 8.5f);
        float yClamped = Mathf.Clamp(transform.position.y, -4.5f, 4.5f);
        transform.position = new Vector3(xClamped, yClamped, 0);
     
    }

    private void FixedUpdate()
    {
        transform.position += (Vector3)(rawMovement * 10f) * Time.deltaTime;
    }

    private void OnDisable()
    {
        Move.action.Enable();
        Shoot.action.Enable();
        Bomb.action.Enable();

        Move.action.started -= OnMove;
        Move.action.performed -= OnMove;
        Move.action.canceled -= OnMove;

        Shoot.action.started -= OnShoot;
    }

    Vector2 rawMovement;
    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMovement = ctx.ReadValue<Vector2>();
    }

    bool mustShoot = false;
    private void OnShoot(InputAction.CallbackContext obj)
    {
        mustShoot = true;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("DisparoEnemigo") || collision.gameObject.CompareTag("Enemigo"))
        {
            vidaPlayer -= 10;
            Destroy(collision.gameObject);


            if (vidaPlayer <= 0)
            {
                playerSoundController.playMuerte();
                Destroy(this.gameObject);

                if (GameManager.Instance != null)
                {
                    GameManager.Instance.GameOver();
                }
            }
            else
            {
                playerSoundController.playDaño();
            }

        }
    }
}
