using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PausarJuego : MonoBehaviour
{
    [SerializeField] private InputActionReference pausaAction;
    public GameObject menuPausa;
    public bool juegoPausado = false;

    private void OnEnable()
    {
        pausaAction.action.Enable();
        pausaAction.action.performed += OnPausa;
    }

    private void OnDisable()
    {
        pausaAction.action.performed -= OnPausa;
    }

    private void Start()
    {
        // Estado inicial: juego corriendo y menú oculto
        Reanudar();
    }

    private void OnPausa(InputAction.CallbackContext ctx)
    {
        if (juegoPausado)
            Reanudar();
        else
            Pausar();
    }

    public void Reanudar()
    {
        menuPausa.SetActive(false);
        Time.timeScale = 1;
        juegoPausado = false;
    }

    public void Pausar()
    {
        menuPausa.SetActive(true);
        Time.timeScale = 0;
        juegoPausado = true;
    }

    public void MainMenu()
    {
        Time.timeScale = 1; // importante: si no, el menú principal queda congelado
        SceneManager.LoadScene("MainMenu");
    }
}
