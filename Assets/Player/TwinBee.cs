using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class TwinBee : MonoBehaviour
{
    [Header("Disparos")]
    [SerializeField] GameObject disparoPrefab;
    [SerializeField] Transform posicionDisparo;


    [Header("InputActions")]
    [SerializeField] InputActionReference Move;
    [SerializeField] InputActionReference Shoot;
    [SerializeField] InputActionReference Bomb;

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

        if (mustShoot) 
        {
            mustShoot = false;
            Instantiate(disparoPrefab, posicionDisparo.position, Quaternion.identity);
        }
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
}
